using System.ComponentModel.DataAnnotations;

namespace Musharaka.Tags;

public class CreateUpdateTagDto
{
    [Required]
    [StringLength(64)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [StringLength(64)]
    public string Slug { get; set; } = string.Empty;

    [StringLength(256)]
    public string Description { get; set; } = string.Empty;
}
