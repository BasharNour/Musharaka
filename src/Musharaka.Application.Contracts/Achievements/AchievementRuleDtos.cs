using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Volo.Abp.Application.Dtos;

namespace Musharaka.Achievements;

public class AchievementRuleDto : AuditedEntityDto<Guid>
{
    public string Code { get; set; } = string.Empty;

    public string Title { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public string RequirementText { get; set; } = string.Empty;

    public MetricType MetricType { get; set; }

    public int TargetValue { get; set; }

    public int? RewardBadgeType { get; set; }

    public string RewardBadgeName { get; set; } = string.Empty;

    public string Icon { get; set; } = string.Empty;

    public int DisplayOrder { get; set; }

    public bool IsActive { get; set; }

    public bool IsSystem { get; set; }
}

public class CreateUpdateAchievementRuleDto
{
    [Required]
    [StringLength(AchievementConsts.MaxCodeLength)]
    public string Code { get; set; } = string.Empty;

    [Required]
    [StringLength(AchievementConsts.MaxTitleLength)]
    public string Title { get; set; } = string.Empty;

    [StringLength(AchievementConsts.MaxDescriptionLength)]
    public string Description { get; set; } = string.Empty;

    [StringLength(AchievementConsts.MaxRequirementTextLength)]
    public string RequirementText { get; set; } = string.Empty;

    public MetricType MetricType { get; set; }

    [Range(1, 100000)]
    public int TargetValue { get; set; }

    public int? RewardBadgeType { get; set; }

    [StringLength(AchievementConsts.MaxIconLength)]
    public string Icon { get; set; } = string.Empty;

    public int DisplayOrder { get; set; }

    public bool IsActive { get; set; } = true;
}

public class BadgeOptionDto
{
    public int Value { get; set; }

    public string Name { get; set; } = string.Empty;
}
