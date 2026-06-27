using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Musharaka.Answers;
using Musharaka.Data;
using Musharaka.Questions;
using Musharaka.Reputation;
using Musharaka.Votes;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Guids;
using Volo.Abp.Identity;
using Volo.Abp.Timing;

namespace Musharaka.Reputation;

public class ReputationManager : ITransientDependency
{
    private readonly IRepository<UserReputation, Guid> _reputationRepository;
    private readonly IRepository<UserBadge, Guid> _badgeRepository;
    private readonly IQuestionRepository _questionRepository;
    private readonly IRepository<Answer, Guid> _answerRepository;
    private readonly IRepository<Vote, Guid> _voteRepository;
    private readonly IdentityUserManager _userManager;
    private readonly IGuidGenerator _guidGenerator;
    private readonly IClock _clock;

    public ReputationManager(
        IRepository<UserReputation, Guid> reputationRepository,
        IRepository<UserBadge, Guid> badgeRepository,
        IQuestionRepository questionRepository,
        IRepository<Answer, Guid> answerRepository,
        IRepository<Vote, Guid> voteRepository,
        IdentityUserManager userManager,
        IGuidGenerator guidGenerator,
        IClock clock)
    {
        _reputationRepository = reputationRepository;
        _badgeRepository = badgeRepository;
        _questionRepository = questionRepository;
        _answerRepository = answerRepository;
        _voteRepository = voteRepository;
        _userManager = userManager;
        _guidGenerator = guidGenerator;
        _clock = clock;
    }

    public async Task<ReputationDto> GetReputationAsync(Guid userId)
    {
        var reputation = await _reputationRepository.FindAsync(x => x.UserId == userId);
        var badges = await _badgeRepository.GetListAsync(x => x.UserId == userId);

        return new ReputationDto
        {
            UserId = userId,
            Score = reputation?.Score ?? 0,
            Badges = badges
                .OrderBy(x => x.AwardedAt)
                .Select(x => x.BadgeType)
                .ToList()
        };
    }

    public async Task AwardFirstQuestionAsync(Guid userId)
    {
        if (await IsAdminUserAsync(userId))
        {
            return;
        }

        if (await HasBadgeAsync(userId, BadgeType.FirstQuestion))
        {
            return;
        }

        await AddScoreAsync(userId, 2);
        await AwardBadgeAsync(userId, BadgeType.FirstQuestion);
    }

    public async Task AwardFirstAnswerAsync(Guid userId)
    {
        if (await IsAdminUserAsync(userId))
        {
            return;
        }

        if (await HasBadgeAsync(userId, BadgeType.FirstAnswer))
        {
            return;
        }

        await AddScoreAsync(userId, 5);
        await AwardBadgeAsync(userId, BadgeType.FirstAnswer);
    }

    public async Task AwardAcceptedAnswerAsync(Guid answerId)
    {
        var answer = await _answerRepository.GetAsync(answerId);
        if (!answer.CreatorId.HasValue || await IsAdminUserAsync(answer.CreatorId.Value))
        {
            return;
        }

        await AddScoreAsync(answer.CreatorId.Value, 15);
        await AwardBadgeAsync(answer.CreatorId.Value, BadgeType.AcceptedAnswer);
    }

    public async Task ApplyQuestionVoteAsync(Guid questionId, Guid voterId, int scoreDelta)
    {
        var question = await _questionRepository.GetAsync(questionId);

        if (question.CreatorId.HasValue &&
            question.CreatorId.Value != voterId &&
            !await IsAdminUserAsync(question.CreatorId.Value))
        {
            await AddScoreAsync(question.CreatorId.Value, scoreDelta);
        }

        var questionScore = await GetQuestionScoreAsync(questionId);
        if (questionScore >= 10 && question.CreatorId.HasValue && !await IsAdminUserAsync(question.CreatorId.Value))
        {
            await AwardBadgeAsync(question.CreatorId.Value, BadgeType.PopularQuestion);
        }
    }

    public async Task ApplyAnswerVoteAsync(Guid answerId, Guid voterId, int scoreDelta)
    {
        var answer = await _answerRepository.GetAsync(answerId);

        if (answer.CreatorId.HasValue &&
            answer.CreatorId.Value != voterId &&
            !await IsAdminUserAsync(answer.CreatorId.Value))
        {
            await AddScoreAsync(answer.CreatorId.Value, scoreDelta);
        }

        var answerScore = await GetAnswerScoreAsync(answerId);
        if (answerScore >= 5 && answer.CreatorId.HasValue && !await IsAdminUserAsync(answer.CreatorId.Value))
        {
            await AwardBadgeAsync(answer.CreatorId.Value, BadgeType.HelpfulAnswer);
        }
    }

    /// <summary>
    /// Awards badges to a student based on completed achievement rules. Idempotent and admin-safe.
    /// </summary>
    public async Task SyncRuleBadgesAsync(Guid userId, IEnumerable<BadgeType> earnedBadges)
    {
        if (await IsAdminUserAsync(userId))
        {
            return;
        }

        foreach (var badge in earnedBadges.Distinct())
        {
            await AwardBadgeAsync(userId, badge);
        }
    }

    private async Task<UserReputation> EnsureReputationAsync(Guid userId)
    {
        if (await IsAdminUserAsync(userId))
        {
            throw new InvalidOperationException("Admin users do not receive student reputation records.");
        }

        var reputation = await _reputationRepository.FindAsync(x => x.UserId == userId);
        if (reputation != null)
        {
            return reputation;
        }

        reputation = new UserReputation(_guidGenerator.Create())
        {
            UserId = userId,
            Score = 0
        };

        await _reputationRepository.InsertAsync(reputation);
        return reputation;
    }

    private async Task AddScoreAsync(Guid userId, int delta)
    {
        if (delta == 0 || await IsAdminUserAsync(userId))
        {
            return;
        }

        var reputation = await EnsureReputationAsync(userId);
        reputation.Score += delta;
        await _reputationRepository.UpdateAsync(reputation);
    }

    private async Task<bool> HasBadgeAsync(Guid userId, BadgeType badgeType)
    {
        return await _badgeRepository.AnyAsync(x =>
            x.UserId == userId &&
            x.BadgeType == badgeType);
    }

    private async Task AwardBadgeAsync(Guid userId, BadgeType badgeType)
    {
        if (await IsAdminUserAsync(userId))
        {
            return;
        }

        if (await HasBadgeAsync(userId, badgeType))
        {
            return;
        }

        await _badgeRepository.InsertAsync(new UserBadge(_guidGenerator.Create())
        {
            UserId = userId,
            BadgeType = badgeType,
            AwardedAt = _clock.Now
        });
    }

    private async Task<bool> IsAdminUserAsync(Guid userId)
    {
        var user = await _userManager.FindByIdAsync(userId.ToString());
        if (user == null)
        {
            return false;
        }

        return await _userManager.IsInRoleAsync(user, StudentRoleDataSeeder.AdminRoleName);
    }

    private async Task<int> GetQuestionScoreAsync(Guid questionId)
    {
        var votes = await _voteRepository.GetListAsync(x => x.QuestionId == questionId);
        return votes.Sum(x => (int)x.Value);
    }

    private async Task<int> GetAnswerScoreAsync(Guid answerId)
    {
        var votes = await _voteRepository.GetListAsync(x => x.AnswerId == answerId);
        return votes.Sum(x => (int)x.Value);
    }
}
