using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Musharaka.Questions;
using Volo.Abp.Domain.Repositories.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore;

namespace Musharaka.EntityFrameworkCore;

public class EfCoreQuestionRepository
    : EfCoreRepository<MusharakaDbContext, Question, Guid>,
      IQuestionRepository
{
    public EfCoreQuestionRepository(IDbContextProvider<MusharakaDbContext> dbContextProvider)
        : base(dbContextProvider)
    {
    }

    public async Task<Question> GetWithTagsAsync(Guid id)
    {
        var dbContext = await GetDbContextAsync();
        return await dbContext.Questions
            .Include(q => q.Tags)
            .FirstOrDefaultAsync(q => q.Id == id);
    }

    public async Task<List<Question>> GetPagedListWithTagsAsync(
        int skipCount,
        int maxResultCount,
        string sorting,
        string? filter = null,
        Guid? courseId = null,
        Guid? tagId = null,
        QuestionStatus? status = null)
    {
        var dbContext = await GetDbContextAsync();
        return await ApplyFilter(dbContext.Questions, filter, courseId, tagId, status)
            .Include(q => q.Tags)
            .OrderBy(sorting)
            .Skip(skipCount)
            .Take(maxResultCount)
            .ToListAsync();
    }

    public async Task<long> GetCountAsync(
        string? filter = null,
        Guid? courseId = null,
        Guid? tagId = null,
        QuestionStatus? status = null)
    {
        var dbContext = await GetDbContextAsync();
        return await ApplyFilter(dbContext.Questions, filter, courseId, tagId, status)
            .LongCountAsync();
    }

    private static IQueryable<Question> ApplyFilter(
        IQueryable<Question> query,
        string? filter,
        Guid? courseId,
        Guid? tagId,
        QuestionStatus? status)
    {
        if (!string.IsNullOrWhiteSpace(filter))
        {
            query = query.Where(q => q.Title.Contains(filter!) || q.Body.Contains(filter!));
        }

        if (courseId.HasValue)
        {
            query = query.Where(q => q.CourseId == courseId.Value);
        }

        if (tagId.HasValue)
        {
            query = query.Where(q => q.Tags.Any(t => t.TagId == tagId.Value));
        }

        if (status.HasValue)
        {
            query = query.Where(q => q.Status == status.Value);
        }

        return query;
    }
}
