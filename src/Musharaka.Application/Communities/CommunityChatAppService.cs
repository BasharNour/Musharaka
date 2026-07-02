using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Musharaka.Permissions;
using Volo.Abp;
using Volo.Abp.Authorization;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.BlobStoring;
using Volo.Abp.Content;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Users;

namespace Musharaka.Communities;

[Authorize(MusharakaPermissions.Communities.Default)]
public class CommunityChatAppService : MusharakaAppService, ICommunityChatAppService
{
    private static readonly HashSet<string> AllowedExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".jpg", ".jpeg", ".png", ".gif", ".webp", ".pdf", ".doc", ".docx", ".ppt", ".pptx", ".zip", ".txt", ".csv"
    };

    private readonly IRepository<CommunityChatMessage, Guid> _messageRepository;
    private readonly IRepository<CommunityChatAttachment, Guid> _attachmentRepository;
    private readonly IRepository<CommunityChannel, Guid> _channelRepository;
    private readonly IRepository<StudyCommunity, Guid> _communityRepository;
    private readonly IRepository<StudyCommunityMember> _memberRepository;
    private readonly IBlobContainer<CommunityChatAttachmentContainer> _blobContainer;
    private readonly IPermissionChecker _permissionChecker;
    private readonly ICommunityChatRealtimeNotifier _realtimeNotifier;

    public CommunityChatAppService(
        IRepository<CommunityChatMessage, Guid> messageRepository,
        IRepository<CommunityChatAttachment, Guid> attachmentRepository,
        IRepository<CommunityChannel, Guid> channelRepository,
        IRepository<StudyCommunity, Guid> communityRepository,
        IRepository<StudyCommunityMember> memberRepository,
        IBlobContainer<CommunityChatAttachmentContainer> blobContainer,
        IPermissionChecker permissionChecker,
        ICommunityChatRealtimeNotifier realtimeNotifier)
    {
        _messageRepository = messageRepository;
        _attachmentRepository = attachmentRepository;
        _channelRepository = channelRepository;
        _communityRepository = communityRepository;
        _memberRepository = memberRepository;
        _blobContainer = blobContainer;
        _permissionChecker = permissionChecker;
        _realtimeNotifier = realtimeNotifier;
    }

    public async Task EnsureCanAccessChannelAsync(Guid channelId)
    {
        var channel = await _channelRepository.GetAsync(channelId);
        await EnsureMemberOrManagerAsync(channel.CommunityId);
    }

    public async Task<CommunityChatMessageListDto> GetMessagesAsync(GetCommunityChatMessagesInput input)
    {
        var channel = await _channelRepository.GetAsync(input.ChannelId);
        await EnsureMemberOrManagerAsync(channel.CommunityId);

        var maxCount = Math.Clamp(input.MaxResultCount, 1, CommunityChatConsts.MaxPageSize);
        var queryable = await _messageRepository.GetQueryableAsync();
        var baseQuery = queryable.Where(m =>
            m.ChannelId == input.ChannelId &&
            !m.IsDeleted);

        var pinnedMessages = await AsyncExecuter.ToListAsync(
            baseQuery
                .Where(m => m.IsPinned)
                .OrderByDescending(m => m.PinnedAt ?? m.CreationTime));

        IQueryable<CommunityChatMessage> historyQuery = baseQuery.Where(m => !m.IsPinned);

        if (input.BeforeMessageId.HasValue)
        {
            var beforeMessage = await _messageRepository.FindAsync(input.BeforeMessageId.Value);
            if (beforeMessage != null && beforeMessage.ChannelId == input.ChannelId)
            {
                historyQuery = historyQuery.Where(m => m.CreationTime < beforeMessage.CreationTime);
            }
        }

        historyQuery = historyQuery
            .OrderByDescending(m => m.CreationTime)
            .Take(maxCount + 1);

        var history = await AsyncExecuter.ToListAsync(historyQuery);
        var hasMore = history.Count > maxCount;
        if (hasMore)
        {
            history = history.Take(maxCount).ToList();
        }

        history.Reverse();

        var pinnedDtos = await MapMessagesToDtosAsync(pinnedMessages, channel.CommunityId);
        var itemDtos = await MapMessagesToDtosAsync(history, channel.CommunityId);

        return new CommunityChatMessageListDto
        {
            PinnedMessages = pinnedDtos,
            Items = itemDtos,
            HasMore = hasMore
        };
    }

    [Authorize(MusharakaPermissions.Communities.Join)]
    public async Task<CommunityChatMessageDto> SendMessageAsync(CreateCommunityChatMessageDto input)
    {
        await EnsureMemberOrManagerAsync(input.CommunityId);

        var channel = await _channelRepository.GetAsync(input.ChannelId);
        if (channel.CommunityId != input.CommunityId)
        {
            throw new UserFriendlyException(L["ChannelNotInCommunity"]);
        }

        await EnsureCanPostInChannelAsync(input.CommunityId, channel);

        var body = input.Body?.Trim() ?? string.Empty;
        var attachmentIds = input.AttachmentIds?.Distinct().ToList() ?? new List<Guid>();

        if (string.IsNullOrWhiteSpace(body) && attachmentIds.Count == 0)
        {
            throw new UserFriendlyException(L["ChatMessageEmpty"]);
        }

        if (body.Length > CommunityChatConsts.MaxMessageBodyLength)
        {
            throw new UserFriendlyException(L["ChatMessageTooLong"]);
        }

        if (input.ReplyToMessageId.HasValue)
        {
            var replyTarget = await _messageRepository.GetAsync(input.ReplyToMessageId.Value);
            if (replyTarget.ChannelId != input.ChannelId || replyTarget.IsDeleted)
            {
                throw new UserFriendlyException(L["ChatReplyTargetInvalid"]);
            }
        }

        var message = new CommunityChatMessage(
            GuidGenerator.Create(),
            input.CommunityId,
            input.ChannelId,
            body,
            input.ReplyToMessageId);

        await _messageRepository.InsertAsync(message, autoSave: true);

        if (attachmentIds.Count > 0)
        {
            var attachments = await _attachmentRepository.GetListAsync(a =>
                attachmentIds.Contains(a.Id) &&
                a.CommunityId == input.CommunityId &&
                a.ChannelId == input.ChannelId &&
                a.MessageId == null &&
                a.CreatorId == CurrentUser.Id);

            foreach (var attachment in attachments)
            {
                attachment.MessageId = message.Id;
                await _attachmentRepository.UpdateAsync(attachment, autoSave: true);
            }
        }

        var dto = (await MapMessagesToDtosAsync(new List<CommunityChatMessage> { message }, input.CommunityId)).Single();
        await _realtimeNotifier.NotifyMessageReceivedAsync(input.ChannelId, dto);
        return dto;
    }

    [Authorize(MusharakaPermissions.Communities.Join)]
    public async Task<CommunityChatMessageDto> EditMessageAsync(Guid id, UpdateCommunityChatMessageDto input)
    {
        var message = await _messageRepository.GetAsync(id);
        await EnsureMemberOrManagerAsync(message.CommunityId);
        await EnsureMessageOwnerOrManagerAsync(message);

        var channel = await _channelRepository.GetAsync(message.ChannelId);
        await EnsureCanPostInChannelAsync(message.CommunityId, channel);

        message.Body = input.Body.Trim();
        await _messageRepository.UpdateAsync(message, autoSave: true);

        var dto = (await MapMessagesToDtosAsync(new List<CommunityChatMessage> { message }, message.CommunityId)).Single();
        await _realtimeNotifier.NotifyMessageUpdatedAsync(message.ChannelId, dto);
        return dto;
    }

    [Authorize(MusharakaPermissions.Communities.Join)]
    public async Task DeleteMessageAsync(Guid id)
    {
        var message = await _messageRepository.GetAsync(id);
        await EnsureMemberOrManagerAsync(message.CommunityId);
        await EnsureMessageOwnerOrManagerAsync(message);

        message.IsDeleted = true;
        message.DeletedAt = Clock.Now;
        message.DeletedByUserId = CurrentUser.Id;
        message.IsPinned = false;
        message.PinnedAt = null;
        message.PinnedByUserId = null;

        await _messageRepository.UpdateAsync(message, autoSave: true);
        await _realtimeNotifier.NotifyMessageDeletedAsync(message.ChannelId, message.Id);
    }

    public async Task<CommunityChatMessageDto> PinMessageAsync(Guid id)
    {
        var message = await _messageRepository.GetAsync(id);
        await EnsureMemberOrManagerAsync(message.CommunityId);
        await EnsureCanManageCommunityAsync(message.CommunityId);

        if (message.IsDeleted)
        {
            throw new UserFriendlyException(L["ChatMessageNotFound"]);
        }

        message.IsPinned = true;
        message.PinnedAt = Clock.Now;
        message.PinnedByUserId = CurrentUser.Id;

        await _messageRepository.UpdateAsync(message, autoSave: true);

        var dto = (await MapMessagesToDtosAsync(new List<CommunityChatMessage> { message }, message.CommunityId)).Single();
        await _realtimeNotifier.NotifyPinnedChangedAsync(message.ChannelId, dto);
        return dto;
    }

    public async Task<CommunityChatMessageDto> UnpinMessageAsync(Guid id)
    {
        var message = await _messageRepository.GetAsync(id);
        await EnsureMemberOrManagerAsync(message.CommunityId);
        await EnsureCanManageCommunityAsync(message.CommunityId);

        message.IsPinned = false;
        message.PinnedAt = null;
        message.PinnedByUserId = null;

        await _messageRepository.UpdateAsync(message, autoSave: true);

        var dto = (await MapMessagesToDtosAsync(new List<CommunityChatMessage> { message }, message.CommunityId)).Single();
        await _realtimeNotifier.NotifyPinnedChangedAsync(message.ChannelId, dto);
        return dto;
    }

    [Authorize(MusharakaPermissions.Communities.Join)]
    public async Task<CommunityChatAttachmentDto> UploadAttachmentAsync(UploadCommunityChatAttachmentInput input)
    {
        await EnsureMemberOrManagerAsync(input.CommunityId);

        var channel = await _channelRepository.GetAsync(input.ChannelId);
        if (channel.CommunityId != input.CommunityId)
        {
            throw new UserFriendlyException(L["ChannelNotInCommunity"]);
        }

        await EnsureCanPostInChannelAsync(input.CommunityId, channel);

        var file = input.File;
        if (file?.ContentLength == null || file.ContentLength == 0)
        {
            throw new UserFriendlyException(L["ChatAttachmentEmpty"]);
        }

        if (file.ContentLength > CommunityChatConsts.MaxAttachmentSizeBytes)
        {
            throw new UserFriendlyException(L["ChatAttachmentTooLarge"]);
        }

        var fileName = Path.GetFileName(file.FileName ?? "file");
        var extension = Path.GetExtension(fileName);
        if (string.IsNullOrWhiteSpace(extension) || !AllowedExtensions.Contains(extension))
        {
            throw new UserFriendlyException(L["ChatAttachmentTypeNotAllowed"]);
        }

        var blobName = $"{input.CommunityId}/{input.ChannelId}/{GuidGenerator.Create()}{extension}";
        await using var stream = file.GetStream();
        await _blobContainer.SaveAsync(blobName, stream, overrideExisting: true);

        var kind = ResolveAttachmentKind(extension, file.ContentType);
        var attachment = new CommunityChatAttachment(
            GuidGenerator.Create(),
            input.CommunityId,
            input.ChannelId,
            blobName,
            fileName,
            file.ContentType ?? "application/octet-stream",
            file.ContentLength.Value,
            kind);

        await _attachmentRepository.InsertAsync(attachment, autoSave: true);

        return MapAttachmentToDto(attachment);
    }

    [Authorize(MusharakaPermissions.Communities.Join)]
    public async Task<IRemoteStreamContent> DownloadAttachmentAsync(Guid attachmentId)
    {
        var attachment = await _attachmentRepository.GetAsync(attachmentId);
        await EnsureMemberOrManagerAsync(attachment.CommunityId);

        if (attachment.MessageId.HasValue)
        {
            var message = await _messageRepository.FindAsync(attachment.MessageId.Value);
            if (message == null || message.IsDeleted)
            {
                throw new UserFriendlyException(L["ChatMessageNotFound"]);
            }
        }
        else if (attachment.CreatorId != CurrentUser.Id)
        {
            throw new AbpAuthorizationException();
        }

        var stream = await _blobContainer.GetOrNullAsync(attachment.BlobName);
        if (stream == null)
        {
            throw new UserFriendlyException(L["ChatAttachmentNotFound"]);
        }

        return new RemoteStreamContent(stream, attachment.FileName, attachment.ContentType);
    }

    private async Task<List<CommunityChatMessageDto>> MapMessagesToDtosAsync(
        List<CommunityChatMessage> messages,
        Guid communityId)
    {
        if (messages.Count == 0)
        {
            return new List<CommunityChatMessageDto>();
        }

        var messageIds = messages.Select(m => m.Id).ToList();
        var attachments = await _attachmentRepository.GetListAsync(a =>
            a.MessageId.HasValue && messageIds.Contains(a.MessageId.Value));

        var attachmentsByMessage = attachments
            .GroupBy(a => a.MessageId!.Value)
            .ToDictionary(g => g.Key, g => g.ToList());

        var replyIds = messages
            .Where(m => m.ReplyToMessageId.HasValue)
            .Select(m => m.ReplyToMessageId!.Value)
            .Distinct()
            .ToList();

        var replyMessages = replyIds.Count > 0
            ? await _messageRepository.GetListAsync(m => replyIds.Contains(m.Id))
            : new List<CommunityChatMessage>();

        var replyMap = replyMessages.ToDictionary(m => m.Id);
        var replyUserMap = await BuildUserNameMapAsync(replyMessages.Select(m => m.CreatorId));

        var canManage = await CanManageCommunityAsync(communityId);
        var userMap = await BuildUserNameMapAsync(messages.Select(m => m.CreatorId));
        Guid? userId = CurrentUser.IsAuthenticated ? CurrentUser.GetId() : null;

        return messages.Select(message =>
        {
            var isOwner = message.CreatorId.HasValue && userId.HasValue && message.CreatorId == userId;
            CommunityChatReplyPreviewDto? replyPreview = null;

            if (message.ReplyToMessageId.HasValue &&
                replyMap.TryGetValue(message.ReplyToMessageId.Value, out var replyMessage))
            {
                replyPreview = new CommunityChatReplyPreviewDto
                {
                    Id = replyMessage.Id,
                    AuthorName = replyMessage.CreatorId.HasValue
                        ? replyUserMap.GetValueOrDefault(replyMessage.CreatorId.Value, "Unknown")
                        : "Unknown",
                    BodySnippet = Truncate(replyMessage.Body, 120)
                };
            }

            var authorName = message.CreatorId.HasValue
                ? userMap.GetValueOrDefault(message.CreatorId.Value, "Unknown")
                : "Unknown";

            return new CommunityChatMessageDto
            {
                Id = message.Id,
                CommunityId = message.CommunityId,
                ChannelId = message.ChannelId,
                ReplyToMessageId = message.ReplyToMessageId,
                ReplyPreview = replyPreview,
                Body = message.Body,
                IsPinned = message.IsPinned,
                PinnedAt = message.PinnedAt,
                IsDeleted = message.IsDeleted,
                IsEdited = message.LastModificationTime.HasValue &&
                           message.LastModificationTime > message.CreationTime.AddSeconds(1),
                AuthorId = message.CreatorId,
                AuthorName = authorName,
                AuthorInitial = GetInitial(authorName),
                CanEdit = !message.IsDeleted && (isOwner || canManage),
                CanDelete = !message.IsDeleted && (isOwner || canManage),
                CanPin = !message.IsDeleted && canManage,
                CreationTime = message.CreationTime,
                CreatorId = message.CreatorId,
                LastModificationTime = message.LastModificationTime,
                LastModifierId = message.LastModifierId,
                Attachments = attachmentsByMessage.GetValueOrDefault(message.Id, new List<CommunityChatAttachment>())
                    .Select(MapAttachmentToDto)
                    .ToList()
            };
        }).ToList();
    }

    private CommunityChatAttachmentDto MapAttachmentToDto(CommunityChatAttachment attachment)
    {
        var downloadUrl = $"/api/app/community-chat/attachments/{attachment.Id}/download";
        return new CommunityChatAttachmentDto
        {
            Id = attachment.Id,
            FileName = attachment.FileName,
            ContentType = attachment.ContentType,
            FileSize = attachment.FileSize,
            Kind = attachment.Kind,
            DownloadUrl = downloadUrl,
            PreviewUrl = attachment.Kind == CommunityChatAttachmentKind.Image ? downloadUrl : null
        };
    }

    private static CommunityChatAttachmentKind ResolveAttachmentKind(string extension, string? contentType)
    {
        extension = extension.ToLowerInvariant();
        if (extension is ".jpg" or ".jpeg" or ".png" or ".gif" or ".webp")
        {
            return CommunityChatAttachmentKind.Image;
        }

        if (extension == ".pdf")
        {
            return CommunityChatAttachmentKind.Pdf;
        }

        if (extension is ".doc" or ".docx")
        {
            return CommunityChatAttachmentKind.Word;
        }

        if (extension is ".ppt" or ".pptx")
        {
            return CommunityChatAttachmentKind.PowerPoint;
        }

        if (extension == ".zip")
        {
            return CommunityChatAttachmentKind.Zip;
        }

        return CommunityChatAttachmentKind.Other;
    }

    private static string Truncate(string value, int maxLength)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return string.Empty;
        }

        var trimmed = value.Trim();
        return trimmed.Length <= maxLength ? trimmed : trimmed[..maxLength] + "…";
    }

    private static string GetInitial(string name)
    {
        return string.IsNullOrWhiteSpace(name) ? "?" : name[..1].ToUpperInvariant();
    }

    private async Task EnsureMemberAsync(Guid communityId)
    {
        if (!CurrentUser.IsAuthenticated)
        {
            throw new AbpAuthorizationException();
        }

        var userId = CurrentUser.GetId();
        if (!await _memberRepository.AnyAsync(m => m.CommunityId == communityId && m.UserId == userId))
        {
            throw new AbpAuthorizationException();
        }
    }

    private async Task EnsureMemberOrManagerAsync(Guid communityId)
    {
        if (await CanManageCommunityAsync(communityId))
        {
            return;
        }

        await EnsureMemberAsync(communityId);
    }

    private async Task EnsureCanManageCommunityAsync(Guid communityId)
    {
        if (!await CanManageCommunityAsync(communityId))
        {
            throw new AbpAuthorizationException();
        }
    }

    private async Task<bool> CanManageCommunityAsync(Guid communityId)
    {
        if (await _permissionChecker.IsGrantedAsync(MusharakaPermissions.Communities.Manage))
        {
            return true;
        }

        if (await IsPlatformAdminAsync())
        {
            return true;
        }

        if (!CurrentUser.IsAuthenticated)
        {
            return false;
        }

        var userId = CurrentUser.GetId();
        var community = await _communityRepository.FindAsync(communityId);
        if (community?.CreatorId == userId)
        {
            return true;
        }

        var membership = await _memberRepository.FindAsync(m =>
            m.CommunityId == communityId && m.UserId == userId);

        return membership?.IsOwner == true;
    }

    private async Task EnsureCanPostInChannelAsync(Guid communityId, CommunityChannel channel)
    {
        if (!channel.IsReadOnly)
        {
            return;
        }

        if (await CanManageCommunityAsync(communityId))
        {
            return;
        }

        throw new UserFriendlyException(L["ChannelIsReadOnly"]);
    }

    private async Task EnsureMessageOwnerOrManagerAsync(CommunityChatMessage message)
    {
        if (message.CreatorId.HasValue && message.CreatorId == CurrentUser.GetId())
        {
            return;
        }

        if (await CanManageCommunityAsync(message.CommunityId))
        {
            return;
        }

        throw new AbpAuthorizationException();
    }
}
