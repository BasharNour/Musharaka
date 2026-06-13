using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Musharaka.Achievements;

namespace Musharaka.Web.Pages.Achievements;

public class AchievementCreateModalModel : MusharakaPageModel
{
    [BindProperty]
    public CreateUpdateAchievementRuleDto Rule { get; set; }

    private readonly IAchievementRuleAppService _achievementRuleAppService;

    public AchievementCreateModalModel(IAchievementRuleAppService achievementRuleAppService)
    {
        _achievementRuleAppService = achievementRuleAppService;
    }

    public void OnGet()
    {
        Rule = new CreateUpdateAchievementRuleDto
        {
            MetricType = MetricType.QuestionsCount,
            TargetValue = 1,
            DisplayOrder = 0,
            Icon = "fa-award",
            IsActive = true
        };
    }

    public async Task<IActionResult> OnPostAsync()
    {
        await _achievementRuleAppService.CreateAsync(Rule);
        return NoContent();
    }
}
