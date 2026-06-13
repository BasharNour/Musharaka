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

    public RewardMetricsCalculator(
        IRepository<Question, Guid> questionRepository,
        IRepository<Answer, Guid> answerRepository,
        IRepository<Comment, Guid> commentRepository,
        IRepository<UserReputation, Guid> reputationRepository,
        IRepository<StudyCommunityMember> communityMemberRepository,
        IRepository<ChallengeParticipant> participantRepository,
        IRepository<StudyChallenge, Guid> challengeRepository)
    {
        _questionRepository = questionRepository;
        _answerRepository = answerRepository;
        _commentRepository = commentRepository;
        _reputationRepository = reputationRepository;
        _communityMemberRepository = communityMemberRepository;
        _participantRepository = participantRepository;
        _challengeRepository = challengeRepository;
    }

    public async Task<Dictionary<MetricType, int>> GetMetricsAsync(Guid userId)
    {
        var reputation = await _reputationRepository.FindAsync(r => r.UserId == userId);
        var questions = (int)await _questionRepository.CountAsync(q => q.CreatorId == userId);
        var answers = (int)await _answerRepository.CountAsync(a => a.CreatorId == userId);
        var accepted = (int)await _answerRepository.CountAsync(a => a.CreatorId == userId && a.IsAccepted);
        var comments = (int)await _commentRepository.CountAsync(c => c.CreatorId == userId);
        var communities = (int)await _communityMemberRepository.CountAsync(m => m.UserId == userId);

        var participations = await _participantRepository.GetListAsync(p => p.UserId == userId);
        var challengesJoined = participations.Count;

        var challengesCompleted = 0;
        if (participations.Count > 0)
        {
            var challengeIds = participations.Select(p => p.ChallengeId).Distinct().ToList();
            var challenges = await _challengeRepository.GetListAsync(c => challengeIds.Contains(c.Id));
            var targetById = challenges.ToDictionary(c => c.Id, c => c.TargetScore);
            challengesCompleted = participations.Count(p =>
                targetById.TryGetValue(p.ChallengeId, out var target) && p.Score >= target);
        }

        return new Dictionary<MetricType, int>
        {
            [MetricType.QuestionsCount] = questions,
            [MetricType.AnswersCount] = answers,
            [MetricType.AcceptedAnswersCount] = accepted,
            [MetricType.CommentsCount] = comments,
            [MetricType.ReputationScore] = reputation?.Score ?? 0,
            [MetricType.CommunitiesJoinedCount] = communities,
            [MetricType.ChallengesJoinedCount] = challengesJoined,
            [MetricType.ChallengesCompletedCount] = challengesCompleted
        };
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
}
