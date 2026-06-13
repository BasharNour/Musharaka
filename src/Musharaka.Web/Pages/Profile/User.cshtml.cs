using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Musharaka.Profile;

namespace Musharaka.Web.Pages.Profile;

public class UserModel : MusharakaPageModel
{
    [BindProperty(SupportsGet = true)]
    public Guid Id { get; set; }

    public ProfileDto Profile { get; set; }

    private readonly IProfileAppService _profileAppService;

    public UserModel(IProfileAppService profileAppService)
    {
        _profileAppService = profileAppService;
    }

    public async Task OnGetAsync()
    {
        Profile = await _profileAppService.GetUserProfileAsync(Id);
    }
}
