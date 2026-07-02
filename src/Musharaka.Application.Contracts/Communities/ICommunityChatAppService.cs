using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Content;

namespace Musharaka.Communities;

public class CommunityChatReplyPreviewDto
{
    public Guid Id { get; set; }

    public string AuthorName { get; set; } = string.Empty;

    public string BodySnippet { get; set; } = string.Empty;
}

public class CommunityChatAttachmentDto
{
    public Guid Id { get; set; }

    public string FileName { get; set; } = string.Empty;

    public string ContentType { get; set; } = string.Empty;

    public long FileSize { get; set; }

    public CommunityChatAttachmentKind Kind { get; set; }

    public string DownloadUrl { get; set; } = string.Empty;

    public string? PreviewUrl { get; set; }
}

public class CommunityChatMessageDto : AuditedEntityDto<Guid>
{
    public Guid CommunityId { get; set; }

    public Guid ChannelId { get; set; }

    public Guid? ReplyToMessageId { get; set; }

    public CommunityChatReplyPreviewDto? ReplyPreview { get; set; }

    public string Body { get; set; } = string.Empty;

    public bool IsPinned { get; set; }

    public DateTime? PinnedAt { get; set; }

    public bool IsDeleted { get; set; }

    public bool IsEdited { get; set; }

    public Guid? AuthorId { get; set; }

    public string AuthorName { get; set; } = string.Empty;

    public string AuthorInitial { get; set; } = string.Empty;

    public bool CanEdit { get; set; }

    public bool CanDelete { get; set; }

    public bool CanPin { get; set; }

    public List<CommunityChatAttachmentDto> Attachments { get; set; } = new();
}

public class GetCommunityChatMessagesInput
{
    public Guid ChannelId { get; set; }

    public Guid? BeforeMessageId { get; set; }

    [Range(1, CommunityChatConsts.MaxPageSize)]
    public int MaxResultCount { get; set; } = CommunityChatConsts.DefaultPageSize;
}

public class CommunityChatMessageListDto
{
    public List<CommunityChatMessageDto> Items { get; set; } = new();

    public List<CommunityChatMessageDto> PinnedMessages { get; set; } = new();

    public bool HasMore { get; set; }
}

public class CreateCommunityChatMessageDto
{
    public Guid CommunityId { get; set; }

    public Guid ChannelId { get; set; }

    [StringLength(CommunityChatConsts.MaxMessageBodyLength)]
    public string? Body { get; set; }

    public Guid? ReplyToMessageId { get; set; }

    public List<Guid> AttachmentIds { get; set; } = new();
}

public class UpdateCommunityChatMessageDto
{
    [Required]
    [StringLength(CommunityChatConsts.MaxMessageBodyLength)]
    public string Body { get; set; } = string.Empty;
}

public class UploadCommunityChatAttachmentInput
{
    public Guid CommunityId { get; set; }

    public Guid ChannelId { get; set; }

    public IRemoteStreamContent File { get; set; } = null!;
}

public interface ICommunityChatAppService : IApplicationService
{
    Task<CommunityChatMessageListDto> GetMessagesAsync(GetCommunityChatMessagesInput input);

    Task<CommunityChatMessageDto> SendMessageAsync(CreateCommunityChatMessageDto input);

    Task<CommunityChatMessageDto> EditMessageAsync(Guid id, UpdateCommunityChatMessageDto input);

    Task DeleteMessageAsync(Guid id);

    Task<CommunityChatMessageDto> PinMessageAsync(Guid id);

    Task<CommunityChatMessageDto> UnpinMessageAsync(Guid id);

    Task<CommunityChatAttachmentDto> UploadAttachmentAsync(UploadCommunityChatAttachmentInput input);

    Task<IRemoteStreamContent> DownloadAttachmentAsync(Guid attachmentId);

    Task EnsureCanAccessChannelAsync(Guid channelId);
}

public interface ICommunityChatRealtimeNotifier
{
    Task NotifyMessageReceivedAsync(Guid channelId, CommunityChatMessageDto message);

    Task NotifyMessageUpdatedAsync(Guid channelId, CommunityChatMessageDto message);

    Task NotifyMessageDeletedAsync(Guid channelId, Guid messageId);

    Task NotifyPinnedChangedAsync(Guid channelId, CommunityChatMessageDto message);

    Task NotifyUserTypingAsync(Guid channelId, Guid userId, string userName);
}
