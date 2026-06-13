using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Musharaka.Achievements;

namespace Musharaka.Web.Pages.Achievements;

public class CertificateRuleEditModalModel : MusharakaPageModel
{
    [HiddenInput]
    [BindProperty(SupportsGet = true)]
    public Guid Id { get; set; }

    [BindProperty]
    public CreateUpdateCertificateRuleDto Rule { get; set; }

    private readonly ICertificateRuleAppService _certificateRuleAppService;

    public CertificateRuleEditModalModel(ICertificateRuleAppService certificateRuleAppService)
    {
        _certificateRuleAppService = certificateRuleAppService;
    }

    public async Task OnGetAsync()
    {
        var rule = await _certificateRuleAppService.GetAsync(Id);
        Rule = new CreateUpdateCertificateRuleDto
        {
            Code = rule.Code,
            Title = rule.Title,
            Description = rule.Description,
            RequirementText = rule.RequirementText,
            PrimaryMetricType = rule.PrimaryMetricType,
            PrimaryTargetValue = rule.PrimaryTargetValue,
            SecondaryMetricType = rule.SecondaryMetricType,
            SecondaryTargetValue = rule.SecondaryTargetValue,
            Level = rule.Level,
            Icon = rule.Icon,
            DisplayOrder = rule.DisplayOrder,
            IsActive = rule.IsActive
        };
    }

    public async Task<IActionResult> OnPostAsync()
    {
        await _certificateRuleAppService.UpdateAsync(Id, Rule);
        return NoContent();
    }
}
