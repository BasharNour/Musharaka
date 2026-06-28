using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace Musharaka.Votes;

public interface IVoteAppService : IApplicationService
{
    Task VoteAsync(VoteInputDto input);

    Task<int> GetQuestionScoreAsync(Guid questionId);

    Task<Dictionary<Guid, int>> GetQuestionScoresAsync(IReadOnlyList<Guid> questionIds);

    Task<int> GetAnswerScoreAsync(Guid answerId);

    Task<Dictionary<Guid, int>> GetAnswerScoresAsync(IReadOnlyList<Guid> answerIds);

    Task<QuestionPageVoteScoresDto> GetQuestionPageScoresAsync(Guid questionId, IReadOnlyList<Guid> answerIds);
}
