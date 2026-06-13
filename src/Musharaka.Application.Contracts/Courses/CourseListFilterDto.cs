using Volo.Abp.Application.Dtos;

namespace Musharaka.Courses;

public class CourseListFilterDto : PagedAndSortedResultRequestDto
{
    public string? Filter { get; set; }
}
