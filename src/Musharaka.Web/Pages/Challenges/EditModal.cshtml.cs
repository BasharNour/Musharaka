using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Musharaka.Challenges;

namespace Musharaka.Web.Pages.Challenges;

public class EditModalModel : MusharakaPageModel
{
    [HiddenInput]
    [BindProperty(SupportsGet = true)]
    public Guid Id { get; set; }

    [BindProperty]
    public CreateUpdateChallengeDto Challenge { get; set; }

    private readonly IChallengeAppService _challengeAppService;

    public EditModalModel(IChallengeAppService challengeAppService)
    {
        _challengeAppService = challengeAppService;
    }

    public async Task OnGetAsync()
    {
        var challenge = await _challengeAppService.GetAsync(Id);
        Challenge = new CreateUpdateChallengeDto
        {
            Title = challenge.Title,
            Description = challenge.Description,
            TargetScore = challenge.TargetScore,
            StartDate = challenge.StartDate,
            EndDate = challenge.EndDate,
            IsActive = challenge.IsActive
        };
    }

    public async Task<IActionResult> OnPostAsync()
    {
        await _challengeAppService.UpdateAsync(Id, Challenge);
        return NoContent();
    }
}
