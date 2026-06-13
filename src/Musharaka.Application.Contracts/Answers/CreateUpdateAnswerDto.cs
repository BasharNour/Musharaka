using System;
using System.ComponentModel.DataAnnotations;

namespace Musharaka.Answers;

public class CreateUpdateAnswerDto
{
    [Required]
    public Guid QuestionId { get; set; }

    [Required]
    [StringLength(8000)]
    [DataType(DataType.MultilineText)]
    public string Body { get; set; } = string.Empty;

    public bool IsAccepted { get; set; }
}
