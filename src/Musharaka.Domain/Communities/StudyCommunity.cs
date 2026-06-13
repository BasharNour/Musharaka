using System;
using System.Collections.Generic;
using Volo.Abp.Domain.Entities.Auditing;

namespace Musharaka.Communities;

public class StudyCommunity : AuditedAggregateRoot<Guid>
{
    public string Name { get; set; }

    public string Description { get; set; }

    public Guid? CourseId { get; set; }

    public bool IsPublic { get; set; } = true;

    public string JoinCode { get; set; }

    public string Rules { get; set; }

    public ICollection<StudyCommunityMember> Members { get; set; } = new List<StudyCommunityMember>();

    protected StudyCommunity()
    {
    }

    public StudyCommunity(
        Guid id,
        string name,
        string description,
        Guid? courseId,
        bool isPublic = true,
        string joinCode = null,
        string rules = null)
        : base(id)
    {
        Name = name;
        Description = description;
        CourseId = courseId;
        IsPublic = isPublic;
        JoinCode = joinCode;
        Rules = rules;
    }
}
