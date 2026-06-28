using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Linq;

namespace Musharaka.Votes;

public class VoteScoreCalculator : ITransientDependency
{
    private readonly IRepository<Vote, Guid> _voteRepository;
    private readonly IAsyncQueryableExecuter _asyncExecuter;

    public VoteScoreCalculator(
        IRepository<Vote, Guid> voteRepository,
        IAsyncQueryableExecuter asyncExecuter)
    {
        _voteRepository = voteRepository;
        _asyncExecuter = asyncExecuter;
    }

    public async Task<int> GetQuestionScoreAsync(Guid questionId)
    {
        var scores = await GetQuestionScoresAsync(new[] { questionId });
        return scores.GetValueOrDefault(questionId);
    }

    public async Task<Dictionary<Guid, int>> GetQuestionScoresAsync(IReadOnlyList<Guid> questionIds)
    {
        var result = new Dictionary<Guid, int>();
        if (questionIds == null || questionIds.Count == 0)
        {
            return result;
        }

        var distinctIds = questionIds.Distinct().ToList();
        foreach (var id in distinctIds)
        {
            result[id] = 0;
        }

        var queryable = await _voteRepository.GetQueryableAsync();
        var scoreRows = await _asyncExecuter.ToListAsync(
            queryable
                .Where(v => v.QuestionId.HasValue && distinctIds.Contains(v.QuestionId.Value))
                .GroupBy(v => v.QuestionId!.Value)
                .Select(g => new { QuestionId = g.Key, Score = g.Sum(v => (int)v.Value) }));

        foreach (var row in scoreRows)
        {
            result[row.QuestionId] = row.Score;
        }

        return result;
    }

    public async Task<int> GetAnswerScoreAsync(Guid answerId)
    {
        var scores = await GetAnswerScoresAsync(new[] { answerId });
        return scores.GetValueOrDefault(answerId);
    }

    public async Task<Dictionary<Guid, int>> GetAnswerScoresAsync(IReadOnlyList<Guid> answerIds)
    {
        var result = new Dictionary<Guid, int>();
        if (answerIds == null || answerIds.Count == 0)
        {
            return result;
        }

        var distinctIds = answerIds.Distinct().ToList();
        foreach (var id in distinctIds)
        {
            result[id] = 0;
        }

        var queryable = await _voteRepository.GetQueryableAsync();
        var scoreRows = await _asyncExecuter.ToListAsync(
            queryable
                .Where(v => v.AnswerId.HasValue && distinctIds.Contains(v.AnswerId.Value))
                .GroupBy(v => v.AnswerId!.Value)
                .Select(g => new { AnswerId = g.Key, Score = g.Sum(v => (int)v.Value) }));

        foreach (var row in scoreRows)
        {
            result[row.AnswerId] = row.Score;
        }

        return result;
    }

    public async Task<QuestionPageVoteScoresDto> GetQuestionPageScoresAsync(
        Guid questionId,
        IReadOnlyList<Guid> answerIds)
    {
        var questionScores = await GetQuestionScoresAsync(new[] { questionId });
        var answerScores = await GetAnswerScoresAsync(answerIds ?? Array.Empty<Guid>());

        return new QuestionPageVoteScoresDto
        {
            QuestionScore = questionScores.GetValueOrDefault(questionId),
            AnswerScores = answerScores
        };
    }
}
