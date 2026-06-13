using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Musharaka.Communities;
using Musharaka.Courses;

namespace Musharaka.Web.Pages.Communities;

public class IndexModel : MusharakaPageModel
{
    [BindProperty(SupportsGet = true)]
    public string Filter { get; set; }

    [BindProperty(SupportsGet = true)]
    public Guid? CourseId { get; set; }

    [BindProperty(SupportsGet = true)]
    public string Visibility { get; set; }

    [BindProperty(SupportsGet = true)]
    public bool JoinedOnly { get; set; }

    public List<CommunityDto> Communities { get; set; } = new();

    public List<SelectListItem> Courses { get; set; } = new();

    private readonly ICommunityAppService _communityAppService;
    private readonly ICourseAppService _courseAppService;

    public IndexModel(
        ICommunityAppService communityAppService,
        ICourseAppService courseAppService)
    {
        _communityAppService = communityAppService;
        _courseAppService = courseAppService;
    }

    public async Task OnGetAsync()
    {
        bool? isPublic = Visibility switch
        {
            "public" => true,
            "private" => false,
            _ => null
        };

        var result = await _communityAppService.GetListAsync(new CommunityListFilterDto
        {
            Filter = Filter,
            CourseId = CourseId,
            IsPublic = isPublic,
            JoinedOnly = JoinedOnly ? true : null,
            MaxResultCount = 100
        });
        Communities = result.Items.ToList();

        var courses = await _courseAppService.GetListAsync(new CourseListFilterDto
        {
            MaxResultCount = 100
        });

        Courses = new List<SelectListItem> { new(L["AllCourses"].Value, "") };
        Courses.AddRange(courses.Items.Select(c => new SelectListItem(c.Name, c.Id.ToString())
        {
            Selected = CourseId == c.Id
        }));
    }
}
