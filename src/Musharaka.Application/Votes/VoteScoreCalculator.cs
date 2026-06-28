using System;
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
        var queryable = await _voteRepository.GetQueryableAsync();
        var scoreQuery = queryable
            .Where(v => v.QuestionId == questionId)
            .Select(v => (int)v.Value);

        return await _asyncExecuter.SumAsync(scoreQuery);
    }

    public async Task<int> GetAnswerScoreAsync(Guid answerId)
    {
        var queryable = await _voteRepository.GetQueryableAsync();
        var scoreQuery = queryable
            .Where(v => v.AnswerId == answerId)
            .Select(v => (int)v.Value);

        return await _asyncExecuter.SumAsync(scoreQuery);
    }
}
