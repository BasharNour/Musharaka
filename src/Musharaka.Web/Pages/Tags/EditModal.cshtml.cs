using System;
using System.Threading.Tasks;
using Musharaka.Tags;
using Microsoft.AspNetCore.Mvc;

namespace Musharaka.Web.Pages.Tags;

public class EditModalModel : MusharakaPageModel
{
    [HiddenInput]
    [BindProperty(SupportsGet = true)]
    public Guid Id { get; set; }

    [BindProperty]
    public CreateUpdateTagDto Tag { get; set; }

    private readonly ITagAppService _tagAppService;

    public EditModalModel(ITagAppService tagAppService)
    {
        _tagAppService = tagAppService;
    }

    public async Task OnGetAsync()
    {
        var tagDto = await _tagAppService.GetAsync(Id);
        Tag = ObjectMapper.Map<TagDto, CreateUpdateTagDto>(tagDto);
    }

    public async Task<IActionResult> OnPostAsync()
    {
        await _tagAppService.UpdateAsync(Id, Tag);
        return NoContent();
    }
}
