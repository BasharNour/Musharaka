using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace Musharaka.Comments;

public interface ICommentAppService : IApplicationService
{
    Task<CommentDto> GetAsync(Guid id);

    Task<List<CommentDto>> GetListByQuestionIdAsync(Guid questionId);

    Task<List<CommentDto>> GetListByAnswerIdAsync(Guid answerId);

    Task<Dictionary<Guid, List<CommentDto>>> GetListByAnswerIdsAsync(IReadOnlyList<Guid> answerIds);

    Task<CommentDto> CreateForQuestionAsync(Guid questionId, CreateUpdateCommentDto input);

    Task<CommentDto> CreateForAnswerAsync(Guid answerId, CreateUpdateCommentDto input);

    Task<CommentDto> UpdateAsync(Guid id, CreateUpdateCommentDto input);

    Task DeleteAsync(Guid id);
}
