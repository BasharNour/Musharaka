using System;
using Volo.Abp.Domain.Entities.Auditing;

namespace Musharaka.Tags;

public class Tag : AuditedAggregateRoot<Guid>
{
    public string Name { get; set; }

    public string Slug { get; set; }

    public string Description { get; set; }
}
