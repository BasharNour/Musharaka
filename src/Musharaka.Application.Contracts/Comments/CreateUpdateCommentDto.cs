using System.ComponentModel.DataAnnotations;

namespace Musharaka.Comments;

public class CreateUpdateCommentDto
{
    [Required]
    [StringLength(1000)]
    [DataType(DataType.MultilineText)]
    public string Body { get; set; } = string.Empty;
}
