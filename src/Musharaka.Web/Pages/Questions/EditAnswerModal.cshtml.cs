using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Musharaka.Answers;

namespace Musharaka.Web.Pages.Questions;

public class EditAnswerModalModel : MusharakaPageModel
{
    [HiddenInput]
    [BindProperty(SupportsGet = true)]
    public Guid Id { get; set; }

    [BindProperty]
    public CreateUpdateAnswerDto Answer { get; set; }

    private readonly IAnswerAppService _answerAppService;

    public EditAnswerModalModel(IAnswerAppService answerAppService)
    {
        _answerAppService = answerAppService;
    }

    public async Task OnGetAsync()
    {
        var answer = await _answerAppService.GetAsync(Id);
        Answer = new CreateUpdateAnswerDto
        {
            QuestionId = answer.QuestionId,
            Body = answer.Body,
            IsAccepted = answer.IsAccepted
        };
    }

    public async Task<IActionResult> OnPostAsync()
    {
        await _answerAppService.UpdateAsync(Id, Answer);
        return NoContent();
    }
}
