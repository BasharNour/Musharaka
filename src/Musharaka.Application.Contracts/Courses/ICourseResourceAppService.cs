using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace Musharaka.Courses;

public interface ICourseResourceAppService : IApplicationService
{
    Task<List<CourseResourceDto>> GetListByCourseIdAsync(Guid courseId);

    Task<CourseResourceDto> GetAsync(Guid id);

    Task<CourseResourceDto> CreateAsync(CreateUpdateCourseResourceDto input);

    Task<CourseResourceDto> UpdateAsync(Guid id, CreateUpdateCourseResourceDto input);

    Task DeleteAsync(Guid id);
}
