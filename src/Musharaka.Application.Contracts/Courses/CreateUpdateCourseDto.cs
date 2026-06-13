using System.ComponentModel.DataAnnotations;

namespace Musharaka.Courses;

public class CreateUpdateCourseDto
{
    [Required]
    [StringLength(32)]
    public string Code { get; set; } = string.Empty;

    [Required]
    [StringLength(128)]
    public string Name { get; set; } = string.Empty;

    [StringLength(512)]
    public string Description { get; set; } = string.Empty;
}
