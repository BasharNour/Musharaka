using System.Threading.Tasks;
using Musharaka.Reputation;

namespace Musharaka.Web.Pages.Reputation;

public class IndexModel : MusharakaPageModel
{
    public ReputationDto Reputation { get; set; }

    private readonly IReputationAppService _reputationAppService;

    public IndexModel(IReputationAppService reputationAppService)
    {
        _reputationAppService = reputationAppService;
    }

    public async Task OnGetAsync()
    {
        Reputation = await _reputationAppService.GetMyReputationAsync();
    }
}
