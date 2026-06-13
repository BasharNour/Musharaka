using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Musharaka.Answers;

namespace Musharaka.Web.Pages.Questions;

public class CreateAnswerModalModel : MusharakaPageModel
{
    [BindProperty(SupportsGet = true)]
    public Guid QuestionId { get; set; }

    [BindProperty]
    public CreateUpdateAnswerDto Answer { get; set; }

    private readonly IAnswerAppService _answerAppService;

    public CreateAnswerModalModel(IAnswerAppService answerAppService)
    {
        _answerAppService = answerAppService;
    }

    public void OnGet()
    {
        Answer = new CreateUpdateAnswerDto
        {
            QuestionId = QuestionId
        };
    }

    public async Task<IActionResult> OnPostAsync()
    {
        await _answerAppService.CreateAsync(Answer);
        return NoContent();
    }
}
