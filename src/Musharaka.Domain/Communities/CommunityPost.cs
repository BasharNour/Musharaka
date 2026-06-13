using System;
using Volo.Abp.Domain.Entities.Auditing;

namespace Musharaka.Communities;

public class CommunityPost : AuditedAggregateRoot<Guid>
{
    public Guid CommunityId { get; set; }

    public Guid ChannelId { get; set; }

    public string Title { get; set; }

    public string Body { get; set; }

    public bool IsPinned { get; set; }

    protected CommunityPost()
    {
    }

    public CommunityPost(
        Guid id,
        Guid communityId,
        Guid channelId,
        string title,
        string body,
        bool isPinned = false)
        : base(id)
    {
        CommunityId = communityId;
        ChannelId = channelId;
        Title = title;
        Body = body;
        IsPinned = isPinned;
    }
}
