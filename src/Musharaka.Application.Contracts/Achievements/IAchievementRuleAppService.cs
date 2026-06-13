using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace Musharaka.Achievements;

public interface IAchievementRuleAppService : IApplicationService
{
    Task<List<AchievementRuleDto>> GetListAsync();

    Task<AchievementRuleDto> GetAsync(Guid id);

    Task<AchievementRuleDto> CreateAsync(CreateUpdateAchievementRuleDto input);

    Task<AchievementRuleDto> UpdateAsync(Guid id, CreateUpdateAchievementRuleDto input);

    Task SetActiveAsync(Guid id, bool isActive);

    Task DeleteAsync(Guid id);

    Task<List<BadgeOptionDto>> GetBadgeOptionsAsync();
}
