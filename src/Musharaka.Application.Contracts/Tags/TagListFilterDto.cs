using Volo.Abp.Application.Dtos;

namespace Musharaka.Tags;

public class TagListFilterDto : PagedAndSortedResultRequestDto
{
    public string? Filter { get; set; }
}
