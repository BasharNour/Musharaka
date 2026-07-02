using System;
using System.Collections.Generic;
using Volo.Abp.Domain.Entities.Auditing;

namespace Musharaka.Communities;

public class CommunityChatMessage : FullAuditedAggregateRoot<Guid>
{
    public Guid CommunityId { get; set; }

    public Guid ChannelId { get; set; }

    public Guid? ReplyToMessageId { get; set; }

    public string Body { get; set; } = string.Empty;

    public bool IsPinned { get; set; }

    public DateTime? PinnedAt { get; set; }

    public Guid? PinnedByUserId { get; set; }

    public bool IsDeleted { get; set; }

    public DateTime? DeletedAt { get; set; }

    public Guid? DeletedByUserId { get; set; }

    public ICollection<CommunityChatAttachment> Attachments { get; set; } = new List<CommunityChatAttachment>();

    protected CommunityChatMessage()
    {
    }

    public CommunityChatMessage(
        Guid id,
        Guid communityId,
        Guid channelId,
        string body,
        Guid? replyToMessageId = null)
        : base(id)
    {
        CommunityId = communityId;
        ChannelId = channelId;
        Body = body ?? string.Empty;
        ReplyToMessageId = replyToMessageId;
    }
}
