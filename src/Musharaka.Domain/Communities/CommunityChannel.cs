using System;
using Volo.Abp.Domain.Entities.Auditing;

namespace Musharaka.Communities;

public class CommunityChannel : AuditedAggregateRoot<Guid>
{
    public Guid CommunityId { get; set; }

    public string Name { get; set; }

    public string Description { get; set; }

    public CommunityChannelType Type { get; set; }

    public int DisplayOrder { get; set; }

    public bool IsReadOnly { get; set; }

    protected CommunityChannel()
    {
    }

    public CommunityChannel(
        Guid id,
        Guid communityId,
        string name,
        string description,
        CommunityChannelType type,
        int displayOrder,
        bool isReadOnly = false)
        : base(id)
    {
        CommunityId = communityId;
        Name = name;
        Description = description;
        Type = type;
        DisplayOrder = displayOrder;
        IsReadOnly = isReadOnly;
    }
}
