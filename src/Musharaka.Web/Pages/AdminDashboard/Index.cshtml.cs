using System.Threading.Tasks;
using Musharaka.Dashboard;

namespace Musharaka.Web.Pages.AdminDashboard;

public class IndexModel : MusharakaPageModel
{
    public DashboardDto Dashboard { get; set; }

    private readonly IDashboardAppService _dashboardAppService;

    public IndexModel(IDashboardAppService dashboardAppService)
    {
        _dashboardAppService = dashboardAppService;
    }

    public async Task OnGetAsync()
    {
        Dashboard = await _dashboardAppService.GetAsync();
    }
}
