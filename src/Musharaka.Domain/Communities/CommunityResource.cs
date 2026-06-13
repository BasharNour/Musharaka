using System;
using Volo.Abp.Domain.Entities.Auditing;

namespace Musharaka.Communities;

public class CommunityResource : AuditedAggregateRoot<Guid>
{
    public Guid CommunityId { get; set; }

    public string Title { get; set; }

    public string Url { get; set; }

    public string Description { get; set; }

    public CommunityResourceType Type { get; set; }

    protected CommunityResource()
    {
    }

    public CommunityResource(
        Guid id,
        Guid communityId,
        string title,
        string url,
        string description,
        CommunityResourceType type)
        : base(id)
    {
        CommunityId = communityId;
        Title = title;
        Url = url;
        Description = description;
        Type = type;
    }
}
