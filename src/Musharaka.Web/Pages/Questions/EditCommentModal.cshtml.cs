using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Musharaka.Comments;

namespace Musharaka.Web.Pages.Questions;

public class EditCommentModalModel : MusharakaPageModel
{
    [HiddenInput]
    [BindProperty(SupportsGet = true)]
    public Guid Id { get; set; }

    [BindProperty]
    public CreateUpdateCommentDto Comment { get; set; }

    private readonly ICommentAppService _commentAppService;

    public EditCommentModalModel(ICommentAppService commentAppService)
    {
        _commentAppService = commentAppService;
    }

    public async Task OnGetAsync()
    {
        var comment = await _commentAppService.GetAsync(Id);
        Comment = new CreateUpdateCommentDto
        {
            Body = comment.Body
        };
    }

    public async Task<IActionResult> OnPostAsync()
    {
        await _commentAppService.UpdateAsync(Id, Comment);
        return NoContent();
    }
}
