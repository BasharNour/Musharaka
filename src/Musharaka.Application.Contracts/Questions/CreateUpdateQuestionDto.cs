using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Musharaka.Questions;

public class CreateUpdateQuestionDto
{
    [Required]
    [StringLength(256)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [StringLength(8000)]
    [DataType(DataType.MultilineText)]
    public string Body { get; set; } = string.Empty;

    [Required]
    public Guid CourseId { get; set; }

    public QuestionStatus Status { get; set; } = QuestionStatus.Open;

    [Display(Name = "Tags")]
    [MinLength(1, ErrorMessage = "The Tags field is required.")]
    public List<Guid> TagIds { get; set; } = new();
}
