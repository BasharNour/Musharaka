using System;
using Volo.Abp.Domain.Entities.Auditing;

namespace Musharaka.Achievements;

public class AchievementRule : AuditedAggregateRoot<Guid>
{
    public string Code { get; set; } = string.Empty;

    public string Title { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public string RequirementText { get; set; } = string.Empty;

    public MetricType MetricType { get; set; }

    public int TargetValue { get; set; }

    /// <summary>
    /// Maps to <see cref="Musharaka.Reputation.BadgeType"/> as an int. Null means no badge reward.
    /// </summary>
    public int? RewardBadgeType { get; set; }

    public string Icon { get; set; } = string.Empty;

    public int DisplayOrder { get; set; }

    public bool IsActive { get; set; } = true;

    public bool IsSystem { get; set; }

    protected AchievementRule()
    {
    }

    public AchievementRule(Guid id) : base(id)
    {
    }
}
