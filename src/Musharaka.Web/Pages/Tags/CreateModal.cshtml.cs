using System.Threading.Tasks;
using Musharaka.Tags;
using Microsoft.AspNetCore.Mvc;

namespace Musharaka.Web.Pages.Tags;

public class CreateModalModel : MusharakaPageModel
{
    [BindProperty]
    public CreateUpdateTagDto Tag { get; set; }

    private readonly ITagAppService _tagAppService;

    public CreateModalModel(ITagAppService tagAppService)
    {
        _tagAppService = tagAppService;
    }

    public void OnGet()
    {
        Tag = new CreateUpdateTagDto();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        await _tagAppService.CreateAsync(Tag);
        return NoContent();
    }
}
