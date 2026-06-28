using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Musharaka.Home;

namespace Musharaka.Web.Pages;

public class IndexModel : MusharakaPageModel
{
    public HomeDashboardDto Dashboard { get; set; }

    private readonly IHomeDashboardAppService _homeDashboardAppService;
    private readonly ILogger<IndexModel> _logger;

    public IndexModel(
        IHomeDashboardAppService homeDashboardAppService,
        ILogger<IndexModel> logger)
    {
        _homeDashboardAppService = homeDashboardAppService;
        _logger = logger;
    }

    public async Task OnGetAsync()
    {
        try
        {
            Dashboard = await _homeDashboardAppService.GetAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to load home dashboard data.");
            Dashboard = new HomeDashboardDto();
        }
    }
}
