using System;
using System.Threading.Tasks;
using Volo.Abp.DependencyInjection;

namespace Musharaka.Communities;

public class NullCommunityChatRealtimeNotifier : ICommunityChatRealtimeNotifier, ISingletonDependency
{
    public Task NotifyMessageReceivedAsync(Guid channelId, CommunityChatMessageDto message) =>
        Task.CompletedTask;

    public Task NotifyMessageUpdatedAsync(Guid channelId, CommunityChatMessageDto message) =>
        Task.CompletedTask;

    public Task NotifyMessageDeletedAsync(Guid channelId, Guid messageId) =>
        Task.CompletedTask;

    public Task NotifyPinnedChangedAsync(Guid channelId, CommunityChatMessageDto message) =>
        Task.CompletedTask;

    public Task NotifyUserTypingAsync(Guid channelId, Guid userId, string userName) =>
        Task.CompletedTask;
}
