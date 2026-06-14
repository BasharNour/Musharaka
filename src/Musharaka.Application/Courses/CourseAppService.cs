using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Musharaka.Communities;
using Musharaka.Permissions;
using Musharaka.Questions;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Domain.Repositories;

namespace Musharaka.Courses;

[Authorize(MusharakaPermissions.Courses.Default)]
public class CourseAppService : MusharakaAppService, ICourseAppService
{
    private readonly IRepository<Course, Guid> _repository;
    private readonly IRepository<Question, Guid> _questionRepository;
    private readonly IRepository<StudyCommunity, Guid> _communityRepository;
    private readonly IRepository<CourseResource, Guid> _courseResourceRepository;

    public CourseAppService(
        IRepository<Course, Guid> repository,
        IRepository<Question, Guid> questionRepository,
        IRepository<StudyCommunity, Guid> communityRepository,
        IRepository<CourseResource, Guid> courseResourceRepository)
    {
        _repository = repository;
        _questionRepository = questionRepository;
        _communityRepository = communityRepository;
        _courseResourceRepository = courseResourceRepository;
    }

    public async Task<CourseDto> GetAsync(Guid id)
    {
        var course = await _repository.GetAsync(id);
        return ObjectMapper.Map<Course, CourseDto>(course);
    }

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
        var questionCount = await _questionRepository.CountAsync(q => q.CourseId == id);
        var communityCount = await _communityRepository.CountAsync(c => c.CourseId == id);
        var resourceCount = await _courseResourceRepository.CountAsync(r => r.CourseId == id);

        if (questionCount > 0 || communityCount > 0 || resourceCount > 0)
        {
            throw new UserFriendlyException(L["CourseCannotBeDeletedBecauseRelatedData"]);
        }

        await _repository.DeleteAsync(id);
    }
}
