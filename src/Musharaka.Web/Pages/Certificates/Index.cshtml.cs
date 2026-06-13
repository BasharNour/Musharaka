using System.Threading.Tasks;
using Musharaka.Certificates;

namespace Musharaka.Web.Pages.Certificates;

public class IndexModel : MusharakaPageModel
{
    public CertificateDto Certificate { get; set; }

    private readonly ICertificateAppService _certificateAppService;

    public IndexModel(ICertificateAppService certificateAppService)
    {
        _certificateAppService = certificateAppService;
    }

    public async Task OnGetAsync()
    {
        Certificate = await _certificateAppService.GetMyCertificateAsync();
    }
}
