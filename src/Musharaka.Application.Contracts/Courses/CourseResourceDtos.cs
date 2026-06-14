using System;
using System.ComponentModel.DataAnnotations;
using Volo.Abp.Application.Dtos;

namespace Musharaka.Courses;

public class CourseResourceDto : AuditedEntityDto<Guid>
{
    public Guid CourseId { get; set; }

    public string CourseName { get; set; }

    public string Title { get; set; }

    public string Description { get; set; }

    public CourseResourceType Type { get; set; }

    public string Url { get; set; }
}

public class CreateUpdateCourseResourceDto
{
    [Required]
    public Guid CourseId { get; set; }

    [Required]
    [StringLength(128)]
    public string Title { get; set; } = string.Empty;

    [StringLength(512)]
    public string Description { get; set; } = string.Empty;

    public CourseResourceType Type { get; set; } = CourseResourceType.Url;

    [Required]
    [StringLength(512)]
    public string Url { get; set; } = string.Empty;
}
