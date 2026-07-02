using System;
using Volo.Abp.Domain.Entities.Auditing;

namespace Musharaka.Communities;

public class CommunityChatAttachment : CreationAuditedEntity<Guid>
{
    public Guid CommunityId { get; set; }

    public Guid ChannelId { get; set; }

    public Guid? MessageId { get; set; }

    public string BlobName { get; set; } = string.Empty;

    public string FileName { get; set; } = string.Empty;

    public string ContentType { get; set; } = string.Empty;

    public long FileSize { get; set; }

    public CommunityChatAttachmentKind Kind { get; set; }

    protected CommunityChatAttachment()
    {
    }

    public CommunityChatAttachment(
        Guid id,
        Guid communityId,
        Guid channelId,
        string blobName,
        string fileName,
        string contentType,
        long fileSize,
        CommunityChatAttachmentKind kind,
        Guid? messageId = null)
        : base(id)
    {
        CommunityId = communityId;
        ChannelId = channelId;
        BlobName = blobName;
        FileName = fileName;
        ContentType = contentType;
        FileSize = fileSize;
        Kind = kind;
        MessageId = messageId;
    }
}
