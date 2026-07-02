using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Musharaka.Answers;
using Musharaka.Comments;
using Musharaka.Communities;
using Musharaka.Permissions;
using Musharaka.Questions;
using Musharaka.Votes;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Domain.Repositories;

namespace Musharaka.Courses;

[Authorize(MusharakaPermissions.Courses.Default)]
public class CourseAppService : MusharakaAppService, ICourseAppService
{
    private readonly IRepository<Course, Guid> _repository;
    private readonly IRepository<Question, Guid> _questionRepository;
    private readonly IRepository<Answer, Guid> _answerRepository;
    private readonly IRepository<Comment, Guid> _commentRepository;
    private readonly IRepository<Vote, Guid> _voteRepository;
    private readonly IRepository<StudyCommunity, Guid> _communityRepository;
    private readonly IRepository<CourseResource, Guid> _courseResourceRepository;

    public CourseAppService(
        IRepository<Course, Guid> repository,
        IRepository<Question, Guid> questionRepository,
        IRepository<Answer, Guid> answerRepository,
        IRepository<Comment, Guid> commentRepository,
        IRepository<Vote, Guid> voteRepository,
        IRepository<StudyCommunity, Guid> communityRepository,
        IRepository<CourseResource, Guid> courseResourceRepository)
    {
        _repository = repository;
        _questionRepository = questionRepository;
        _answerRepository = answerRepository;
        _commentRepository = commentRepository;
        _voteRepository = voteRepository;
        _communityRepository = communityRepository;
        _courseResourceRepository = courseResourceRepository;
    }

    [AllowAnonymous]
    public async Task<CourseDto> GetAsync(Guid id)
    {
        var course = await _repository.GetAsync(id);
        return ObjectMapper.Map<Course, CourseDto>(course);
    }

    [AllowAnonymous]
    public async Task<PagedResultDto<CourseDto>> GetListAsync(CourseListFilterDto input)
    {
        var queryable = await _repository.GetQueryableAsync();

        if (!input.Filter.IsNullOrWhiteSpace())
        {
            queryable = queryable.Where(c =>
                c.Name.Contains(input.Filter!) ||
                c.Code.Contains(input.Filter!));
        }

        var totalCount = await AsyncExecuter.CountAsync(queryable);

        var query = queryable
            .OrderBy(input.Sorting.IsNullOrWhiteSpace() ? "Code" : input.Sorting)
            .Skip(input.SkipCount)
            .Take(input.MaxResultCount);

        var courses = await AsyncExecuter.ToListAsync(query);

        return new PagedResultDto<CourseDto>(
            totalCount,
            ObjectMapper.Map<List<Course>, List<CourseDto>>(courses)
        );
    }

    [Authorize(MusharakaPermissions.Courses.Create)]
    public async Task<CourseDto> CreateAsync(CreateUpdateCourseDto input)
    {
        var course = ObjectMapper.Map<CreateUpdateCourseDto, Course>(input);
        await _repository.InsertAsync(course);
        return ObjectMapper.Map<Course, CourseDto>(course);
    }

    [Authorize(MusharakaPermissions.Courses.Edit)]
    public async Task<CourseDto> UpdateAsync(Guid id, CreateUpdateCourseDto input)
    {
        var course = await _repository.GetAsync(id);
        ObjectMapper.Map(input, course);
        await _repository.UpdateAsync(course);
        return ObjectMapper.Map<Course, CourseDto>(course);
    }

    [Authorize(MusharakaPermissions.Courses.Delete)]
    public async Task DeleteAsync(Guid id)
    {
        await _repository.GetAsync(id);

        var questions = await _questionRepository.GetListAsync(q => q.CourseId == id);
        var questionIds = questions.Select(q => q.Id).ToList();

        if (questionIds.Count > 0)
        {
            await _commentRepository.DeleteAsync(c =>
                c.QuestionId.HasValue && questionIds.Contains(c.QuestionId.Value));

            var answers = await _answerRepository.GetListAsync(a => questionIds.Contains(a.QuestionId));
            var answerIds = answers.Select(a => a.Id).ToList();

            if (answerIds.Count > 0)
            {
                await _commentRepository.DeleteAsync(c =>
                    c.AnswerId.HasValue && answerIds.Contains(c.AnswerId.Value));
                await _voteRepository.DeleteAsync(v =>
                    v.AnswerId.HasValue && answerIds.Contains(v.AnswerId.Value));
            }

            await _voteRepository.DeleteAsync(v =>
                v.QuestionId.HasValue && questionIds.Contains(v.QuestionId.Value));
            await _questionRepository.DeleteAsync(q => questionIds.Contains(q.Id));
        }

        await _courseResourceRepository.DeleteAsync(r => r.CourseId == id);

        var linkedCommunities = await _communityRepository.GetListAsync(c => c.CourseId == id);
        foreach (var community in linkedCommunities)
        {
            community.CourseId = null;
            await _communityRepository.UpdateAsync(community);
        }

        await _repository.DeleteAsync(id);
    }
}
