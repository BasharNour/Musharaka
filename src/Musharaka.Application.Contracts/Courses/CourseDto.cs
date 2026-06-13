using System;
using Volo.Abp.Application.Dtos;

namespace Musharaka.Courses;

public class CourseDto : AuditedEntityDto<Guid>
{
    public string Code { get; set; }

    public string Name { get; set; }

    public string Description { get; set; }
}
