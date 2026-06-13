using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Musharaka.Achievements;

namespace Musharaka.Web.Pages.Achievements;

public class AchievementEditModalModel : MusharakaPageModel
{
    [HiddenInput]
    [BindProperty(SupportsGet = true)]
    public Guid Id { get; set; }

    [BindProperty]
    public CreateUpdateAchievementRuleDto Rule { get; set; }

    private readonly IAchievementRuleAppService _achievementRuleAppService;

    public AchievementEditModalModel(IAchievementRuleAppService achievementRuleAppService)
    {
        _achievementRuleAppService = achievementRuleAppService;
    }

    public async Task OnGetAsync()
    {
        var rule = await _achievementRuleAppService.GetAsync(Id);
        Rule = new CreateUpdateAchievementRuleDto
        {
            Code = rule.Code,
            Title = rule.Title,
            Description = rule.Description,
            RequirementText = rule.RequirementText,
            MetricType = rule.MetricType,
            TargetValue = rule.TargetValue,
            RewardBadgeType = rule.RewardBadgeType,
            Icon = rule.Icon,
            DisplayOrder = rule.DisplayOrder,
            IsActive = rule.IsActive
        };
    }

    public async Task<IActionResult> OnPostAsync()
    {
        await _achievementRuleAppService.UpdateAsync(Id, Rule);
        return NoContent();
    }
}
