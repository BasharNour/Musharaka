using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Musharaka.Answers;
using Musharaka.Challenges;
using Musharaka.Comments;
using Musharaka.Communities;
using Musharaka.Questions;
using Musharaka.Reputation;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Linq;

namespace Musharaka.Achievements;

/// <summary>
/// Computes the student activity metrics used to evaluate achievement and certificate rules.
/// </summary>
public class RewardMetricsCalculator : ITransientDependency
{
    private readonly IRepository<Question, Guid> _questionRepository;
    private readonly IRepository<Answer, Guid> _answerRepository;
    private readonly IRepository<Comment, Guid> _commentRepository;
    private readonly IRepository<UserReputation, Guid> _reputationRepository;
    private readonly IRepository<StudyCommunityMember> _communityMemberRepository;
    private readonly IRepository<ChallengeParticipant> _participantRepository;
    private readonly IRepository<StudyChallenge, Guid> _challengeRepository;
    private readonly IAsyncQueryableExecuter _asyncExecuter;

    public RewardMetricsCalculator(
        IRepository<Question, Guid> questionRepository,
        IRepository<Answer, Guid> answerRepository,
        IRepository<Comment, Guid> commentRepository,
        IRepository<UserReputation, Guid> reputationRepository,
        IRepository<StudyCommunityMember> communityMemberRepository,
        IRepository<ChallengeParticipant> participantRepository,
        IRepository<StudyChallenge, Guid> challengeRepository,
        IAsyncQueryableExecuter asyncExecuter)
    {
        _questionRepository = questionRepository;
        _answerRepository = answerRepository;
        _commentRepository = commentRepository;
        _reputationRepository = reputationRepository;
        _communityMemberRepository = communityMemberRepository;
        _participantRepository = participantRepository;
        _challengeRepository = challengeRepository;
        _asyncExecuter = asyncExecuter;
    }

    public async Task<Dictionary<MetricType, int>> GetMetricsAsync(Guid userId)
    {
        var batch = await GetMetricsForUsersAsync(new[] { userId });
        return batch.GetValueOrDefault(userId) ?? CreateEmptyMetrics();
    }

    public async Task<Dictionary<Guid, Dictionary<MetricType, int>>> GetMetricsForUsersAsync(
        IReadOnlyList<Guid> userIds)
    {
        var result = new Dictionary<Guid, Dictionary<MetricType, int>>();
        if (userIds == null || userIds.Count == 0)
        {
            return result;
        }

        var distinctIds = userIds.Distinct().ToList();
        foreach (var userId in distinctIds)
        {
            result[userId] = CreateEmptyMetrics();
        }

        var questionCounts = await CountQuestionsByCreatorAsync(distinctIds);
        var answerCounts = await CountAnswersByCreatorAsync(distinctIds);
        var acceptedCounts = await CountAcceptedAnswersAsync(distinctIds);
        var commentCounts = await CountCommentsByCreatorAsync(distinctIds);
        var communityCounts = await CountCommunityMembershipsAsync(distinctIds);
        var reputationScores = await LoadReputationScoresAsync(distinctIds);
        var challengeMetrics = await LoadChallengeMetricsAsync(distinctIds);

        foreach (var userId in distinctIds)
        {
            var metrics = result[userId];
            metrics[MetricType.QuestionsCount] = questionCounts.GetValueOrDefault(userId);
            metrics[MetricType.AnswersCount] = answerCounts.GetValueOrDefault(userId);
            metrics[MetricType.AcceptedAnswersCount] = acceptedCounts.GetValueOrDefault(userId);
            metrics[MetricType.CommentsCount] = commentCounts.GetValueOrDefault(userId);
            metrics[MetricType.CommunitiesJoinedCount] = communityCounts.GetValueOrDefault(userId);
            metrics[MetricType.ReputationScore] = reputationScores.GetValueOrDefault(userId);
            metrics[MetricType.ChallengesJoinedCount] = challengeMetrics.Joined.GetValueOrDefault(userId);
            metrics[MetricType.ChallengesCompletedCount] = challengeMetrics.Completed.GetValueOrDefault(userId);
        }

        return result;
    }

    public static string MetricLabel(MetricType metric)
    {
        return metric switch
        {
            MetricType.QuestionsCount => "Questions",
            MetricType.AnswersCount => "Answers",
            MetricType.AcceptedAnswersCount => "Accepted answers",
            MetricType.CommentsCount => "Comments",
            MetricType.ReputationScore => "Reputation",
            MetricType.CommunitiesJoinedCount => "Communities joined",
            MetricType.ChallengesJoinedCount => "Challenges joined",
            MetricType.ChallengesCompletedCount => "Completed challenges",
            _ => metric.ToString()
        };
    }

    private static Dictionary<MetricType, int> CreateEmptyMetrics()
    {
        return new Dictionary<MetricType, int>
        {
            [MetricType.QuestionsCount] = 0,
            [MetricType.AnswersCount] = 0,
            [MetricType.AcceptedAnswersCount] = 0,
            [MetricType.CommentsCount] = 0,
            [MetricType.ReputationScore] = 0,
            [MetricType.CommunitiesJoinedCount] = 0,
            [MetricType.ChallengesJoinedCount] = 0,
            [MetricType.ChallengesCompletedCount] = 0
        };
    }

    private async Task<Dictionary<Guid, int>> CountQuestionsByCreatorAsync(IReadOnlyList<Guid> userIds)
    {
        var queryable = await _questionRepository.GetQueryableAsync();
        var rows = await _asyncExecuter.ToListAsync(
            queryable
                .Where(q => q.CreatorId.HasValue && userIds.Contains(q.CreatorId.Value))
                .GroupBy(q => q.CreatorId!.Value)
                .Select(g => new { UserId = g.Key, Count = g.Count() }));

        return rows.ToDictionary(x => x.UserId, x => x.Count);
    }

    private async Task<Dictionary<Guid, int>> CountAnswersByCreatorAsync(IReadOnlyList<Guid> userIds)
    {
        var queryable = await _answerRepository.GetQueryableAsync();
        var rows = await _asyncExecuter.ToListAsync(
            queryable
                .Where(a => a.CreatorId.HasValue && userIds.Contains(a.CreatorId.Value))
                .GroupBy(a => a.CreatorId!.Value)
                .Select(g => new { UserId = g.Key, Count = g.Count() }));

        return rows.ToDictionary(x => x.UserId, x => x.Count);
    }

    private async Task<Dictionary<Guid, int>> CountAcceptedAnswersAsync(IReadOnlyList<Guid> userIds)
    {
        var queryable = await _answerRepository.GetQueryableAsync();
        var rows = await _asyncExecuter.ToListAsync(
            queryable
                .Where(a => a.CreatorId.HasValue && userIds.Contains(a.CreatorId.Value) && a.IsAccepted)
                .GroupBy(a => a.CreatorId!.Value)
                .Select(g => new { UserId = g.Key, Count = g.Count() }));

        return rows.ToDictionary(x => x.UserId, x => x.Count);
    }

    private async Task<Dictionary<Guid, int>> CountCommentsByCreatorAsync(IReadOnlyList<Guid> userIds)
    {
        var queryable = await _commentRepository.GetQueryableAsync();
        var rows = await _asyncExecuter.ToListAsync(
            queryable
                .Where(c => c.CreatorId.HasValue && userIds.Contains(c.CreatorId.Value))
                .GroupBy(c => c.CreatorId!.Value)
                .Select(g => new { UserId = g.Key, Count = g.Count() }));

        return rows.ToDictionary(x => x.UserId, x => x.Count);
    }

    private async Task<Dictionary<Guid, int>> CountCommunityMembershipsAsync(IReadOnlyList<Guid> userIds)
    {
        var queryable = await _communityMemberRepository.GetQueryableAsync();
        var rows = await _asyncExecuter.ToListAsync(
            queryable
                .Where(m => userIds.Contains(m.UserId))
                .GroupBy(m => m.UserId)
                .Select(g => new { UserId = g.Key, Count = g.Count() }));

        return rows.ToDictionary(x => x.UserId, x => x.Count);
    }

    private async Task<Dictionary<Guid, int>> LoadReputationScoresAsync(IReadOnlyList<Guid> userIds)
    {
        var reputations = await _reputationRepository.GetListAsync(r => userIds.Contains(r.UserId));
        return reputations.ToDictionary(r => r.UserId, r => r.Score);
    }

    private async Task<(Dictionary<Guid, int> Joined, Dictionary<Guid, int> Completed)> LoadChallengeMetricsAsync(
        IReadOnlyList<Guid> userIds)
    {
        var joined = userIds.ToDictionary(id => id, _ => 0);
        var completed = userIds.ToDictionary(id => id, _ => 0);

        var participations = await _participantRepository.GetListAsync(p => userIds.Contains(p.UserId));
        if (participations.Count == 0)
        {
            return (joined, completed);
        }

        foreach (var group in participations.GroupBy(p => p.UserId))
        {
            joined[group.Key] = group.Count();
        }

        var challengeIds = participations.Select(p => p.ChallengeId).Distinct().ToList();
        var challenges = await _challengeRepository.GetListAsync(c => challengeIds.Contains(c.Id));
        var targetById = challenges.ToDictionary(c => c.Id, c => c.TargetScore);

        foreach (var group in participations.GroupBy(p => p.UserId))
        {
            completed[group.Key] = group.Count(p =>
                targetById.TryGetValue(p.ChallengeId, out var target) && p.Score >= target);
        }

        return (joined, completed);
    }
}
