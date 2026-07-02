using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.SignalR;
using Musharaka.Communities;
using Musharaka.Web.Hubs;
using Volo.Abp.DependencyInjection;

namespace Musharaka.Web.Communities;

[Dependency(ReplaceServices = true)]
[ExposeServices(typeof(ICommunityChatRealtimeNotifier))]
public class CommunityChatSignalRNotifier : ICommunityChatRealtimeNotifier, ITransientDependency
{
    private readonly IHubContext<CommunityChatHub> _hubContext;

    public CommunityChatSignalRNotifier(IHubContext<CommunityChatHub> hubContext)
    {
        _hubContext = hubContext;
    }

    public Task NotifyMessageReceivedAsync(Guid channelId, CommunityChatMessageDto message) =>
        _hubContext.Clients
            .Group(CommunityChatHubGroups.GetChannelGroup(channelId))
            .SendAsync("MessageReceived", message);

    public Task NotifyMessageUpdatedAsync(Guid channelId, CommunityChatMessageDto message) =>
        _hubContext.Clients
            .Group(CommunityChatHubGroups.GetChannelGroup(channelId))
            .SendAsync("MessageUpdated", message);

    public Task NotifyMessageDeletedAsync(Guid channelId, Guid messageId) =>
        _hubContext.Clients
            .Group(CommunityChatHubGroups.GetChannelGroup(channelId))
            .SendAsync("MessageDeleted", new { channelId, messageId });

    public Task NotifyPinnedChangedAsync(Guid channelId, CommunityChatMessageDto message) =>
        _hubContext.Clients
            .Group(CommunityChatHubGroups.GetChannelGroup(channelId))
            .SendAsync("PinnedChanged", message);

    public Task NotifyUserTypingAsync(Guid channelId, Guid userId, string userName) =>
        _hubContext.Clients
            .Group(CommunityChatHubGroups.GetChannelGroup(channelId))
            .SendAsync("UserTyping", new { channelId, userId, userName });
}
