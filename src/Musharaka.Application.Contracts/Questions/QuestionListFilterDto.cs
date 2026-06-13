using System;
using Volo.Abp.Application.Dtos;

namespace Musharaka.Questions;

public class QuestionListFilterDto : PagedAndSortedResultRequestDto
{
    public string? Filter { get; set; }

    public Guid? CourseId { get; set; }

    public Guid? TagId { get; set; }

    public QuestionStatus? Status { get; set; }
}
