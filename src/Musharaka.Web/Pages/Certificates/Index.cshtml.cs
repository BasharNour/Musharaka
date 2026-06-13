using System.Threading.Tasks;
using Musharaka.Certificates;

namespace Musharaka.Web.Pages.Certificates;

public class IndexModel : MusharakaPageModel
{
    public AchievementsPageDto Page { get; set; }

    public AchievementsAdminDto Admin { get; set; }

    public bool IsAdminView => Page?.IsAdminUser == true;

    private readonly ICertificateAppService _certificateAppService;

    public IndexModel(ICertificateAppService certificateAppService)
    {
        _certificateAppService = certificateAppService;
    }

    public async Task OnGetAsync()
    {
        Page = await _certificateAppService.GetMyAchievementsAsync();

        if (Page.IsAdminUser)
        {
            Admin = await _certificateAppService.GetAdminDashboardAsync();
        }
    }
}
