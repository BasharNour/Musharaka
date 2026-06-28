using System;
using Musharaka.Certificates;
using Musharaka.Reputation;

namespace Musharaka.Achievements;

internal static class RewardRuleDtoMapper
{
    public static AchievementRuleDto MapAchievementRule(AchievementRule rule)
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

    public static CertificateRuleDto MapCertificateRule(CertificateRule rule)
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
