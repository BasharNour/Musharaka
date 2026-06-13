using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Musharaka.Certificates;
using Musharaka.Permissions;
using Musharaka.Reputation;
using Volo.Abp;
using Volo.Abp.Domain.Repositories;

namespace Musharaka.Achievements;

[Authorize(MusharakaPermissions.Achievements.Manage)]
public class AchievementRuleAppService : MusharakaAppService, IAchievementRuleAppService
{
    private readonly IRepository<AchievementRule, Guid> _ruleRepository;

    public AchievementRuleAppService(IRepository<AchievementRule, Guid> ruleRepository)
    {
        _ruleRepository = ruleRepository;
    }

    public async Task<List<AchievementRuleDto>> GetListAsync()
    {
        var rules = await _ruleRepository.GetListAsync();
        return rules
            .OrderBy(r => r.DisplayOrder)
            .ThenBy(r => r.Title)
            .Select(MapToDto)
            .ToList();
    }

    public async Task<AchievementRuleDto> GetAsync(Guid id)
    {
        return MapToDto(await _ruleRepository.GetAsync(id));
    }

    [Authorize(MusharakaPermissions.Achievements.Create)]
    public async Task<AchievementRuleDto> CreateAsync(CreateUpdateAchievementRuleDto input)
    {
        await EnsureCodeIsUniqueAsync(input.Code);

        var rule = new AchievementRule(GuidGenerator.Create())
        {
            Code = input.Code.Trim(),
            Title = input.Title.Trim(),
            Description = input.Description?.Trim() ?? string.Empty,
            RequirementText = input.RequirementText?.Trim() ?? string.Empty,
            MetricType = input.MetricType,
            TargetValue = input.TargetValue,
            RewardBadgeType = input.RewardBadgeType,
            Icon = string.IsNullOrWhiteSpace(input.Icon) ? "fa-award" : input.Icon.Trim(),
            DisplayOrder = input.DisplayOrder,
            IsActive = input.IsActive,
            IsSystem = false
        };

        await _ruleRepository.InsertAsync(rule, autoSave: true);
        return MapToDto(rule);
    }

    [Authorize(MusharakaPermissions.Achievements.Edit)]
    public async Task<AchievementRuleDto> UpdateAsync(Guid id, CreateUpdateAchievementRuleDto input)
    {
        var rule = await _ruleRepository.GetAsync(id);
        await EnsureCodeIsUniqueAsync(input.Code, id);

        if (!rule.IsSystem)
        {
            rule.Code = input.Code.Trim();
        }

        rule.Title = input.Title.Trim();
        rule.Description = input.Description?.Trim() ?? string.Empty;
        rule.RequirementText = input.RequirementText?.Trim() ?? string.Empty;
        rule.MetricType = input.MetricType;
        rule.TargetValue = input.TargetValue;
        rule.RewardBadgeType = input.RewardBadgeType;
        rule.Icon = string.IsNullOrWhiteSpace(input.Icon) ? "fa-award" : input.Icon.Trim();
        rule.DisplayOrder = input.DisplayOrder;
        rule.IsActive = input.IsActive;

        await _ruleRepository.UpdateAsync(rule, autoSave: true);
        return MapToDto(rule);
    }

    [Authorize(MusharakaPermissions.Achievements.Edit)]
    public async Task SetActiveAsync(Guid id, bool isActive)
    {
        var rule = await _ruleRepository.GetAsync(id);
        rule.IsActive = isActive;
        await _ruleRepository.UpdateAsync(rule, autoSave: true);
    }

    [Authorize(MusharakaPermissions.Achievements.Delete)]
    public async Task DeleteAsync(Guid id)
    {
        var rule = await _ruleRepository.GetAsync(id);
        if (rule.IsSystem)
        {
            throw new UserFriendlyException(L["SystemRuleCannotBeDeleted"]);
        }

        await _ruleRepository.DeleteAsync(rule, autoSave: true);
    }

    public Task<List<BadgeOptionDto>> GetBadgeOptionsAsync()
    {
        var options = BadgeCatalog.Map
            .Select(kvp => new BadgeOptionDto
            {
                Value = (int)kvp.Key,
                Name = kvp.Value.Name
            })
            .OrderBy(o => o.Name)
            .ToList();

        return Task.FromResult(options);
    }

    private async Task EnsureCodeIsUniqueAsync(string code, Guid? excludeId = null)
    {
        var normalized = code.Trim();
        var exists = await _ruleRepository.AnyAsync(r =>
            r.Code == normalized && (excludeId == null || r.Id != excludeId.Value));

        if (exists)
        {
            throw new UserFriendlyException(L["RuleCodeAlreadyExists", normalized]);
        }
    }

    private static AchievementRuleDto MapToDto(AchievementRule rule)
    {
        return new AchievementRuleDto
        {
            Id = rule.Id,
            Code = rule.Code,
            Title = rule.Title,
            Description = rule.Description,
            RequirementText = rule.RequirementText,
            MetricType = rule.MetricType,
            TargetValue = rule.TargetValue,
            RewardBadgeType = rule.RewardBadgeType,
            RewardBadgeName = rule.RewardBadgeType.HasValue
                ? BadgeCatalog.Get((BadgeType)rule.RewardBadgeType.Value).Name
                : string.Empty,
            Icon = rule.Icon,
            DisplayOrder = rule.DisplayOrder,
            IsActive = rule.IsActive,
            IsSystem = rule.IsSystem,
            CreationTime = rule.CreationTime,
            CreatorId = rule.CreatorId,
            LastModificationTime = rule.LastModificationTime,
            LastModifierId = rule.LastModifierId
        };
    }
}
