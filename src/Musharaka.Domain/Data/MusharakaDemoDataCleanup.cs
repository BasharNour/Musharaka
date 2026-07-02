using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Musharaka.Answers;
using Musharaka.Challenges;
using Musharaka.Communities;
using Musharaka.Comments;
using Musharaka.Questions;
using Musharaka.Reputation;
using Musharaka.Votes;
using Volo.Abp;
using Volo.Abp.BlobStoring;
using Volo.Abp.Data;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Identity;

namespace Musharaka.Data;

public class MusharakaDemoDataCleanup : ITransientDependency
{
    private readonly IDataFilter _dataFilter;
    private readonly IBlobContainer<CommunityChatAttachmentContainer> _chatBlobContainer;
    private readonly IIdentityUserRepository _userRepository;
    private readonly IRepository<Question, Guid> _questionRepository;
    private readonly IRepository<Answer, Guid> _answerRepository;
    private readonly IRepository<Comment, Guid> _commentRepository;
    private readonly IRepository<Vote, Guid> _voteRepository;
    private readonly IRepository<UserReputation, Guid> _reputationRepository;
    private readonly IRepository<UserBadge, Guid> _badgeRepository;
    private readonly IRepository<StudyCommunity, Guid> _communityRepository;
    private readonly IRepository<StudyCommunityMember> _communityMemberRepository;
    private readonly IRepository<CommunityChannel, Guid> _channelRepository;
    private readonly IRepository<CommunityPost, Guid> _postRepository;
    private readonly IRepository<CommunityResource, Guid> _resourceRepository;
    private readonly IRepository<CommunityChatMessage, Guid> _chatMessageRepository;
    private readonly IRepository<CommunityChatAttachment, Guid> _chatAttachmentRepository;
    private readonly IRepository<StudyChallenge, Guid> _challengeRepository;
    private readonly IRepository<ChallengeParticipant> _challengeParticipantRepository;

    public MusharakaDemoDataCleanup(
        IDataFilter dataFilter,
        IBlobContainer<CommunityChatAttachmentContainer> chatBlobContainer,
        IIdentityUserRepository userRepository,
        IRepository<Question, Guid> questionRepository,
        IRepository<Answer, Guid> answerRepository,
        IRepository<Comment, Guid> commentRepository,
        IRepository<Vote, Guid> voteRepository,
        IRepository<UserReputation, Guid> reputationRepository,
        IRepository<UserBadge, Guid> badgeRepository,
        IRepository<StudyCommunity, Guid> communityRepository,
        IRepository<StudyCommunityMember> communityMemberRepository,
        IRepository<CommunityChannel, Guid> channelRepository,
        IRepository<CommunityPost, Guid> postRepository,
        IRepository<CommunityResource, Guid> resourceRepository,
        IRepository<CommunityChatMessage, Guid> chatMessageRepository,
        IRepository<CommunityChatAttachment, Guid> chatAttachmentRepository,
        IRepository<StudyChallenge, Guid> challengeRepository,
        IRepository<ChallengeParticipant> challengeParticipantRepository)
    {
        _dataFilter = dataFilter;
        _chatBlobContainer = chatBlobContainer;
        _userRepository = userRepository;
        _questionRepository = questionRepository;
        _answerRepository = answerRepository;
        _commentRepository = commentRepository;
        _voteRepository = voteRepository;
        _reputationRepository = reputationRepository;
        _badgeRepository = badgeRepository;
        _communityRepository = communityRepository;
        _communityMemberRepository = communityMemberRepository;
        _channelRepository = channelRepository;
        _postRepository = postRepository;
        _resourceRepository = resourceRepository;
        _chatMessageRepository = chatMessageRepository;
        _chatAttachmentRepository = chatAttachmentRepository;
        _challengeRepository = challengeRepository;
        _challengeParticipantRepository = challengeParticipantRepository;
    }

    public async Task CleanupAsync()
    {
        var demoUserIds = (await GetDemoUserIdsAsync()).ToHashSet();
        var canonicalTitles = new HashSet<string>(MusharakaDemoDataCatalog.QuestionTitles, StringComparer.OrdinalIgnoreCase);

        await CleanupMessyQuestionsAsync(demoUserIds, canonicalTitles);
        await CleanupLegacyCommunitiesAsync(demoUserIds);
        await CleanupLegacyChallengesAsync();
        await ResetDemoUserReputationAsync(demoUserIds);
    }

    private async Task<List<Guid>> GetDemoUserIdsAsync()
    {
        var users = await _userRepository.GetListAsync();
        return users
            .Where(u => MusharakaDemoDataCatalog.IsDemoEmail(u.Email))
            .Select(u => u.Id)
            .ToList();
    }

    private async Task CleanupMessyQuestionsAsync(HashSet<Guid> demoUserIds, HashSet<string> canonicalTitles)
    {
        var questions = await _questionRepository.GetListAsync();
        var toDelete = questions.Where(q =>
            MusharakaDemoDataCatalog.IsMessyTestTitle(q.Title) ||
            (q.CreatorId.HasValue && demoUserIds.Contains(q.CreatorId.Value) && !canonicalTitles.Contains(q.Title)))
            .Select(q => q.Id)
            .ToList();

        foreach (var questionId in toDelete)
        {
            await DeleteQuestionGraphAsync(questionId);
        }
    }

    private async Task DeleteQuestionGraphAsync(Guid questionId)
    {
        await _commentRepository.DeleteAsync(c => c.QuestionId == questionId);

        var answers = await _answerRepository.GetListAsync(a => a.QuestionId == questionId);
        var answerIds = answers.Select(a => a.Id).ToList();
        if (answerIds.Count > 0)
        {
            await _commentRepository.DeleteAsync(c => c.AnswerId.HasValue && answerIds.Contains(c.AnswerId.Value));
            await _voteRepository.DeleteAsync(v => v.AnswerId.HasValue && answerIds.Contains(v.AnswerId.Value));
            await _answerRepository.DeleteAsync(a => answerIds.Contains(a.Id));
        }

        await _voteRepository.DeleteAsync(v => v.QuestionId == questionId);
        await _questionRepository.DeleteAsync(questionId);
    }

    private async Task CleanupLegacyCommunitiesAsync(HashSet<Guid> demoUserIds)
    {
        var communities = await _communityRepository.GetListAsync();
        var owners = await _communityMemberRepository.GetListAsync(m => m.IsOwner);
        var ownerByCommunity = owners.ToDictionary(m => m.CommunityId, m => m.UserId);
        var canonicalNames = new HashSet<string>(MusharakaDemoDataCatalog.CommunityNames, StringComparer.OrdinalIgnoreCase);
        var legacyNames = new HashSet<string>(MusharakaDemoDataCatalog.LegacyCommunityNames, StringComparer.OrdinalIgnoreCase);

        var toDelete = communities.Where(c =>
            legacyNames.Contains(c.Name) ||
            (!canonicalNames.Contains(c.Name) &&
             ownerByCommunity.TryGetValue(c.Id, out var ownerId) &&
             demoUserIds.Contains(ownerId)))
            .Select(c => c.Id)
            .ToList();

        foreach (var communityId in toDelete)
        {
            await DeleteLegacyCommunityGraphAsync(communityId);
        }
    }

    private async Task DeleteLegacyCommunityGraphAsync(Guid communityId)
    {
        var blobNames = await (await _chatAttachmentRepository.GetQueryableAsync())
            .AsNoTracking()
            .Where(a => a.CommunityId == communityId)
            .Select(a => a.BlobName)
            .ToListAsync();

        foreach (var blobName in blobNames)
        {
            if (string.IsNullOrWhiteSpace(blobName))
            {
                continue;
            }

            await _chatBlobContainer.DeleteAsync(blobName);
        }

        using (_dataFilter.Disable<ISoftDelete>())
        {
            await (await _chatMessageRepository.GetQueryableAsync())
                .Where(m => m.CommunityId == communityId)
                .ExecuteDeleteAsync();
        }

        await (await _chatAttachmentRepository.GetQueryableAsync())
            .Where(a => a.CommunityId == communityId)
            .ExecuteDeleteAsync();

        await _postRepository.DeleteAsync(p => p.CommunityId == communityId);
        await _resourceRepository.DeleteAsync(r => r.CommunityId == communityId);
        await _channelRepository.DeleteAsync(c => c.CommunityId == communityId);
        await _communityMemberRepository.DeleteAsync(m => m.CommunityId == communityId);
        await _communityRepository.DeleteAsync(communityId);
    }

    private async Task CleanupLegacyChallengesAsync()
    {
        var challenges = await _challengeRepository.GetListAsync();
        var legacyTitles = new HashSet<string>(MusharakaDemoDataCatalog.LegacyChallengeTitles, StringComparer.OrdinalIgnoreCase);

        var toDelete = challenges
            .Where(c => legacyTitles.Contains(c.Title))
            .Select(c => c.Id)
            .ToList();

        foreach (var challengeId in toDelete)
        {
            await _challengeParticipantRepository.DeleteAsync(p => p.ChallengeId == challengeId);
            await _challengeRepository.DeleteAsync(challengeId);
        }
    }

    private async Task ResetDemoUserReputationAsync(HashSet<Guid> demoUserIds)
    {
        if (demoUserIds.Count == 0)
        {
            return;
        }

        await _badgeRepository.DeleteAsync(b => demoUserIds.Contains(b.UserId));
        await _reputationRepository.DeleteAsync(r => demoUserIds.Contains(r.UserId));
    }
}
