using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Musharaka.Challenges;

namespace Musharaka.Web.Pages.Challenges;

public class IndexModel : MusharakaPageModel
{
    public List<ChallengeDto> Challenges { get; set; } = new();

    public Dictionary<Guid, List<ChallengeLeaderboardEntryDto>> Leaderboards { get; set; } = new();

    [TempData]
    public string StatusMessage { get; set; }

    private readonly IChallengeAppService _challengeAppService;

    public IndexModel(IChallengeAppService challengeAppService)
    {
        _challengeAppService = challengeAppService;
    }

    public async Task OnGetAsync()
    {
        Challenges = await _challengeAppService.GetListAsync();

        foreach (var challenge in Challenges)
        {
            Leaderboards[challenge.Id] = await _challengeAppService.GetLeaderboardAsync(challenge.Id);
        }
    }

    public async Task<IActionResult> OnPostJoinAsync(Guid id)
    {
        await _challengeAppService.JoinAsync(id);
        StatusMessage = L["ChallengeJoinedSuccessfully"];
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostLeaveAsync(Guid id)
    {
        await _challengeAppService.LeaveAsync(id);
        StatusMessage = L["LeftChallengeSuccessfully"];
        return RedirectToPage();
    }
}
