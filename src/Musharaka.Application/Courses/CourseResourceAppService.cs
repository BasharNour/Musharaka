using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Musharaka.Permissions;
using Volo.Abp;
using Volo.Abp.Authorization;
using Volo.Abp.Domain.Repositories;

namespace Musharaka.Courses;

[Authorize(MusharakaPermissions.Courses.Resources.Default)]
public class CourseResourceAppService : MusharakaAppService, ICourseResourceAppService
{
    private readonly IRepository<CourseResource, Guid> _resourceRepository;
    private readonly IRepository<Course, Guid> _courseRepository;

    public CourseResourceAppService(
        IRepository<CourseResource, Guid> resourceRepository,
        IRepository<Course, Guid> courseRepository)
    {
        _resourceRepository = resourceRepository;
        _courseRepository = courseRepository;
    }

    [AllowAnonymous]
    public async Task<List<CourseResourceDto>> GetListByCourseIdAsync(Guid courseId)
    {
        var course = await _courseRepository.GetAsync(courseId);
        var resources = await _resourceRepository.GetListAsync(r => r.CourseId == courseId);

        return resources
            .OrderByDescending(r => r.CreationTime)
            .Select(r => MapToDto(r, course.Name))
            .ToList();
    }

    [AllowAnonymous]
    public async Task<CourseResourceDto> GetAsync(Guid id)
    {
        var resource = await _resourceRepository.GetAsync(id);
        var course = await _courseRepository.GetAsync(resource.CourseId);

        return MapToDto(resource, course.Name);
    }

    [Authorize(MusharakaPermissions.Courses.Resources.Create)]
    public async Task<CourseResourceDto> CreateAsync(CreateUpdateCourseResourceDto input)
    {
        await ValidateAsync(input);
        var course = await _courseRepository.GetAsync(input.CourseId);

        var resource = new CourseResource(
            GuidGenerator.Create(),
            input.CourseId,
            input.Title.Trim(),
            input.Description?.Trim() ?? string.Empty,
            CourseResourceType.Url,
            input.Url.Trim());

        await _resourceRepository.InsertAsync(resource, autoSave: true);

        return MapToDto(resource, course.Name);
    }

    [Authorize(MusharakaPermissions.Courses.Resources.Edit)]
    public async Task<CourseResourceDto> UpdateAsync(Guid id, CreateUpdateCourseResourceDto input)
    {
        await ValidateAsync(input);
        var resource = await _resourceRepository.GetAsync(id);
        var course = await _courseRepository.GetAsync(input.CourseId);

        resource.CourseId = input.CourseId;
        resource.Title = input.Title.Trim();
        resource.Description = input.Description?.Trim() ?? string.Empty;
        resource.Type = CourseResourceType.Url;
        resource.Url = input.Url.Trim();

        await _resourceRepository.UpdateAsync(resource, autoSave: true);

        return MapToDto(resource, course.Name);
    }

    [Authorize(MusharakaPermissions.Courses.Resources.Delete)]
    public async Task DeleteAsync(Guid id)
    {
        await _resourceRepository.DeleteAsync(id);
    }

    private async Task ValidateAsync(CreateUpdateCourseResourceDto input)
    {
        if (input.Type != CourseResourceType.Url)
        {
            throw new UserFriendlyException(L["CourseResourceFileNotSupported"]);
        }

        await _courseRepository.GetAsync(input.CourseId);

        var url = input.Url?.Trim() ?? string.Empty;
        if (!Uri.TryCreate(url, UriKind.Absolute, out var uri) ||
            (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps))
        {
            throw new UserFriendlyException(L["CourseResourceUrlMustBeHttp"]);
        }
    }

    private static CourseResourceDto MapToDto(CourseResource resource, string courseName)
    {
        return new CourseResourceDto
        {
            Id = resource.Id,
            CourseId = resource.CourseId,
            CourseName = courseName,
            Title = resource.Title,
            Description = resource.Description,
            Type = resource.Type,
            Url = resource.Url,
            CreationTime = resource.CreationTime,
            CreatorId = resource.CreatorId,
            LastModificationTime = resource.LastModificationTime,
            LastModifierId = resource.LastModifierId
        };
    }
}
