using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Musharaka.Challenges;

namespace Musharaka.Web.Pages.Challenges;

public class CreateModalModel : MusharakaPageModel
{
    [BindProperty]
    public CreateUpdateChallengeDto Challenge { get; set; }

    private readonly IChallengeAppService _challengeAppService;

    public CreateModalModel(IChallengeAppService challengeAppService)
    {
        _challengeAppService = challengeAppService;
    }

    public void OnGet()
    {
        Challenge = new CreateUpdateChallengeDto
        {
            StartDate = Clock.Now.Date,
            EndDate = Clock.Now.Date.AddDays(14),
            TargetScore = 50,
            IsActive = true
        };
    }

    public async Task<IActionResult> OnPostAsync()
    {
        await _challengeAppService.CreateAsync(Challenge);
        return NoContent();
    }
}
