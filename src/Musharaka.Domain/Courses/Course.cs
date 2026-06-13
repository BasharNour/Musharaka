using System;
using Volo.Abp.Domain.Entities.Auditing;

namespace Musharaka.Courses;

public class Course : AuditedAggregateRoot<Guid>
{
    public string Code { get; set; }

    public string Name { get; set; }

    public string Description { get; set; }
}
