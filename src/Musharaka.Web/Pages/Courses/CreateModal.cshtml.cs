using System.Threading.Tasks;
using Musharaka.Courses;
using Microsoft.AspNetCore.Mvc;

namespace Musharaka.Web.Pages.Courses
{
    public class CreateModalModel : MusharakaPageModel
    {
        [BindProperty]
        public CreateUpdateCourseDto Course { get; set; }

        private readonly ICourseAppService _courseAppService;

        public CreateModalModel(ICourseAppService courseAppService)
        {
            _courseAppService = courseAppService;
        }

        public void OnGet()
        {
            Course = new CreateUpdateCourseDto();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            await _courseAppService.CreateAsync(Course);
            return NoContent();
        }
    }
}
