using System.Threading.Tasks;
using Musharaka.Profile;

namespace Musharaka.Web.Pages.Profile;

public class IndexModel : MusharakaPageModel
{
    public ProfileDto Profile { get; set; }

    private readonly IProfileAppService _profileAppService;

    public IndexModel(IProfileAppService profileAppService)
    {
        _profileAppService = profileAppService;
    }

    public async Task OnGetAsync()
    {
        Profile = await _profileAppService.GetMyProfileAsync();
    }
}
