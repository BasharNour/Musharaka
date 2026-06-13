using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Musharaka.Permissions;
using Volo.Abp;
using Volo.Abp.Domain.Repositories;

namespace Musharaka.Achievements;

[Authorize(MusharakaPermissions.CertificateRules.Manage)]
public class CertificateRuleAppService : MusharakaAppService, ICertificateRuleAppService
{
    private readonly IRepository<CertificateRule, Guid> _ruleRepository;

    public CertificateRuleAppService(IRepository<CertificateRule, Guid> ruleRepository)
    {
        _ruleRepository = ruleRepository;
    }

    public async Task<List<CertificateRuleDto>> GetListAsync()
    {
        var rules = await _ruleRepository.GetListAsync();
        return rules
            .OrderBy(r => r.DisplayOrder)
            .ThenBy(r => r.Title)
            .Select(MapToDto)
            .ToList();
    }

    public async Task<CertificateRuleDto> GetAsync(Guid id)
    {
        return MapToDto(await _ruleRepository.GetAsync(id));
    }

    [Authorize(MusharakaPermissions.CertificateRules.Create)]
    public async Task<CertificateRuleDto> CreateAsync(CreateUpdateCertificateRuleDto input)
    {
        ValidateSecondary(input);
        await EnsureCodeIsUniqueAsync(input.Code);

        var rule = new CertificateRule(GuidGenerator.Create())
        {
            Code = input.Code.Trim(),
            Title = input.Title.Trim(),
            Description = input.Description?.Trim() ?? string.Empty,
            RequirementText = input.RequirementText?.Trim() ?? string.Empty,
            PrimaryMetricType = input.PrimaryMetricType,
            PrimaryTargetValue = input.PrimaryTargetValue,
            SecondaryMetricType = input.SecondaryMetricType,
            SecondaryTargetValue = input.SecondaryMetricType.HasValue ? input.SecondaryTargetValue : null,
            Level = input.Level?.Trim() ?? string.Empty,
            Icon = string.IsNullOrWhiteSpace(input.Icon) ? "fa-certificate" : input.Icon.Trim(),
            DisplayOrder = input.DisplayOrder,
            IsActive = input.IsActive,
            IsSystem = false
        };

        await _ruleRepository.InsertAsync(rule, autoSave: true);
        return MapToDto(rule);
    }

    [Authorize(MusharakaPermissions.CertificateRules.Edit)]
    public async Task<CertificateRuleDto> UpdateAsync(Guid id, CreateUpdateCertificateRuleDto input)
    {
        ValidateSecondary(input);

        var rule = await _ruleRepository.GetAsync(id);
        await EnsureCodeIsUniqueAsync(input.Code, id);

        if (!rule.IsSystem)
        {
            rule.Code = input.Code.Trim();
        }

        rule.Title = input.Title.Trim();
        rule.Description = input.Description?.Trim() ?? string.Empty;
        rule.RequirementText = input.RequirementText?.Trim() ?? string.Empty;
        rule.PrimaryMetricType = input.PrimaryMetricType;
        rule.PrimaryTargetValue = input.PrimaryTargetValue;
        rule.SecondaryMetricType = input.SecondaryMetricType;
        rule.SecondaryTargetValue = input.SecondaryMetricType.HasValue ? input.SecondaryTargetValue : null;
        rule.Level = input.Level?.Trim() ?? string.Empty;
        rule.Icon = string.IsNullOrWhiteSpace(input.Icon) ? "fa-certificate" : input.Icon.Trim();
        rule.DisplayOrder = input.DisplayOrder;
        rule.IsActive = input.IsActive;

        await _ruleRepository.UpdateAsync(rule, autoSave: true);
        return MapToDto(rule);
    }

    [Authorize(MusharakaPermissions.CertificateRules.Edit)]
    public async Task SetActiveAsync(Guid id, bool isActive)
    {
        var rule = await _ruleRepository.GetAsync(id);
        rule.IsActive = isActive;
        await _ruleRepository.UpdateAsync(rule, autoSave: true);
    }

    [Authorize(MusharakaPermissions.CertificateRules.Delete)]
    public async Task DeleteAsync(Guid id)
    {
        var rule = await _ruleRepository.GetAsync(id);
        if (rule.IsSystem)
        {
            throw new UserFriendlyException(L["SystemRuleCannotBeDeleted"]);
        }

        await _ruleRepository.DeleteAsync(rule, autoSave: true);
    }

    private static void ValidateSecondary(CreateUpdateCertificateRuleDto input)
    {
        if (input.SecondaryMetricType.HasValue &&
            (!input.SecondaryTargetValue.HasValue || input.SecondaryTargetValue.Value < 1))
        {
            throw new UserFriendlyException("A secondary target value is required when a secondary metric is selected.");
        }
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

    private static CertificateRuleDto MapToDto(CertificateRule rule)
    {
        return new CertificateRuleDto
        {
            Id = rule.Id,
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
            IsActive = rule.IsActive,
            IsSystem = rule.IsSystem,
            CreationTime = rule.CreationTime,
            CreatorId = rule.CreatorId,
            LastModificationTime = rule.LastModificationTime,
            LastModifierId = rule.LastModifierId
        };
    }
}
