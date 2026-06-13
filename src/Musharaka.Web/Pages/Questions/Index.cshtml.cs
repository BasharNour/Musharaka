using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Musharaka.Courses;
using Musharaka.Questions;
using Musharaka.Tags;

namespace Musharaka.Web.Pages.Questions;

public class IndexModel : PageModel
{
    public List<SelectListItem> Courses { get; set; } = new();

    public List<SelectListItem> Tags { get; set; } = new();

    public List<SelectListItem> Statuses { get; set; } = new();

    private readonly ICourseAppService _courseAppService;
    private readonly ITagAppService _tagAppService;

    public IndexModel(
        ICourseAppService courseAppService,
        ITagAppService tagAppService)
    {
        _courseAppService = courseAppService;
        _tagAppService = tagAppService;
    }

    public async Task OnGetAsync()
    {
        var coursesResult = await _courseAppService.GetListAsync(
            new CourseListFilterDto { MaxResultCount = 1000, Sorting = "Code" });

        Courses = new List<SelectListItem> { new SelectListItem(string.Empty, string.Empty) }
            .Concat(coursesResult.Items.Select(c =>
                new SelectListItem($"{c.Code} — {c.Name}", c.Id.ToString())))
            .ToList();

        var tagsResult = await _tagAppService.GetListAsync(
            new TagListFilterDto { MaxResultCount = 1000, Sorting = "Name" });

        Tags = new List<SelectListItem> { new SelectListItem(string.Empty, string.Empty) }
            .Concat(tagsResult.Items.Select(t =>
                new SelectListItem(t.Name, t.Id.ToString())))
            .ToList();

        Statuses = new List<SelectListItem> { new SelectListItem(string.Empty, string.Empty) }
            .Concat(Enum.GetValues<QuestionStatus>()
                .Select(s => new SelectListItem(s.ToString(), ((int)s).ToString())))
            .ToList();
    }
}
