using System;
using System.ComponentModel.DataAnnotations;
using Volo.Abp.Application.Dtos;

namespace Musharaka.Achievements;

public class CertificateRuleDto : AuditedEntityDto<Guid>
{
    public string Code { get; set; } = string.Empty;

    public string Title { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public string RequirementText { get; set; } = string.Empty;

    public MetricType PrimaryMetricType { get; set; }

    public int PrimaryTargetValue { get; set; }

    public MetricType? SecondaryMetricType { get; set; }

    public int? SecondaryTargetValue { get; set; }

    public string Level { get; set; } = string.Empty;

    public string Icon { get; set; } = string.Empty;

    public int DisplayOrder { get; set; }

    public bool IsActive { get; set; }

    public bool IsSystem { get; set; }
}

public class CreateUpdateCertificateRuleDto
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

    public MetricType PrimaryMetricType { get; set; }

    [Range(1, 100000)]
    public int PrimaryTargetValue { get; set; }

    public MetricType? SecondaryMetricType { get; set; }

    [Range(1, 100000)]
    public int? SecondaryTargetValue { get; set; }

    [StringLength(AchievementConsts.MaxLevelLength)]
    public string Level { get; set; } = string.Empty;

    [StringLength(AchievementConsts.MaxIconLength)]
    public string Icon { get; set; } = string.Empty;

    public int DisplayOrder { get; set; }

    public bool IsActive { get; set; } = true;
}
