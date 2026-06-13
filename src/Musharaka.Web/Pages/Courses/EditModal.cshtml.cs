using System;
using System.Threading.Tasks;
using Musharaka.Courses;
using Microsoft.AspNetCore.Mvc;

namespace Musharaka.Web.Pages.Courses;

public class EditModalModel : MusharakaPageModel
{
    [HiddenInput]
    [BindProperty(SupportsGet = true)]
    public Guid Id { get; set; }

    [BindProperty]
    public CreateUpdateCourseDto Course { get; set; }

    private readonly ICourseAppService _courseAppService;

    public EditModalModel(ICourseAppService courseAppService)
    {
        _courseAppService = courseAppService;
    }

    public async Task OnGetAsync()
    {
        var courseDto = await _courseAppService.GetAsync(Id);
        Course = ObjectMapper.Map<CourseDto, CreateUpdateCourseDto>(courseDto);
    }

    public async Task<IActionResult> OnPostAsync()
    {
        await _courseAppService.UpdateAsync(Id, Course);
        return NoContent();
    }
}
