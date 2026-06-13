using System;
using System.Collections.Generic;
using Volo.Abp.Application.Dtos;

namespace Musharaka.Questions;

public class QuestionDto : AuditedEntityDto<Guid>
{
    public string Title { get; set; }

    public string Body { get; set; }

    public Guid CourseId { get; set; }

    public string CourseName { get; set; }

    public QuestionStatus Status { get; set; }

    public int ViewCount { get; set; }

    public List<Guid> TagIds { get; set; } = new();

    public List<string> TagNames { get; set; } = new();

    public string AuthorName { get; set; }

    public bool CanEdit { get; set; }

    public bool CanDelete { get; set; }
}
