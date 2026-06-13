using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Musharaka.Achievements;

namespace Musharaka.Web.Pages.Achievements;

public class CertificateRuleCreateModalModel : MusharakaPageModel
{
    [BindProperty]
    public CreateUpdateCertificateRuleDto Rule { get; set; }

    private readonly ICertificateRuleAppService _certificateRuleAppService;

    public CertificateRuleCreateModalModel(ICertificateRuleAppService certificateRuleAppService)
    {
        _certificateRuleAppService = certificateRuleAppService;
    }

    public void OnGet()
    {
        Rule = new CreateUpdateCertificateRuleDto
        {
            PrimaryMetricType = MetricType.ReputationScore,
            PrimaryTargetValue = 50,
            DisplayOrder = 0,
            Icon = "fa-certificate",
            IsActive = true
        };
    }

    public async Task<IActionResult> OnPostAsync()
    {
        await _certificateRuleAppService.CreateAsync(Rule);
        return NoContent();
    }
}
