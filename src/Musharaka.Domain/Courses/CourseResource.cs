using System;
using Volo.Abp.Domain.Entities.Auditing;

namespace Musharaka.Courses;

public class CourseResource : AuditedAggregateRoot<Guid>
{
    public Guid CourseId { get; set; }

    public string Title { get; set; }

    public string Description { get; set; }

    public CourseResourceType Type { get; set; }

    public string Url { get; set; }

    protected CourseResource()
    {
    }

    public CourseResource(
        Guid id,
        Guid courseId,
        string title,
        string description,
        CourseResourceType type,
        string url)
        : base(id)
    {
        CourseId = courseId;
        Title = title;
        Description = description;
        Type = type;
        Url = url;
    }
}
