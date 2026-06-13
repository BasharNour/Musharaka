using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;

namespace Musharaka.Questions;

public interface IQuestionRepository : IRepository<Question, Guid>
{
    Task<Question> GetWithTagsAsync(Guid id);

    Task<List<Question>> GetPagedListWithTagsAsync(
        int skipCount,
        int maxResultCount,
        string sorting,
        string? filter = null,
        Guid? courseId = null,
        Guid? tagId = null,
        QuestionStatus? status = null);

    Task<long> GetCountAsync(
        string? filter = null,
        Guid? courseId = null,
        Guid? tagId = null,
        QuestionStatus? status = null);
}
