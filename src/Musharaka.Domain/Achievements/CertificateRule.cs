using System;
using Volo.Abp.Domain.Entities.Auditing;

namespace Musharaka.Achievements;

public class CertificateRule : AuditedAggregateRoot<Guid>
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

    public bool IsActive { get; set; } = true;

    public bool IsSystem { get; set; }

    protected CertificateRule()
    {
    }

    public CertificateRule(Guid id) : base(id)
    {
    }
}
