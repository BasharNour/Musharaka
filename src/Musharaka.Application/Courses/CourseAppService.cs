using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Musharaka.Permissions;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;

namespace Musharaka.Courses;

[Authorize(MusharakaPermissions.Courses.Default)]
public class CourseAppService : ApplicationService, ICourseAppService
{
    private readonly IRepository<Course, Guid> _repository;

    public CourseAppService(IRepository<Course, Guid> repository)
    {
        _repository = repository;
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
        await _repository.DeleteAsync(id);
    }
}
