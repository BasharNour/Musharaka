using System.Threading.Tasks;
using Musharaka.Home;

namespace Musharaka.Web.Pages;

public class IndexModel : MusharakaPageModel
{
    public HomeDashboardDto Dashboard { get; set; }

    private readonly IHomeDashboardAppService _homeDashboardAppService;

    public IndexModel(IHomeDashboardAppService homeDashboardAppService)
    {
        _homeDashboardAppService = homeDashboardAppService;
    }

    public async Task OnGetAsync()
    {
        Dashboard = await _homeDashboardAppService.GetAsync();
    }
}
