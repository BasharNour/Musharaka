using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using Musharaka.Communities;
using Musharaka.Permissions;
using Volo.Abp.AspNetCore.SignalR;

namespace Musharaka.Web.Hubs;

[Authorize(MusharakaPermissions.Communities.Default)]
public class CommunityChatHub : AbpHub
{
    private readonly ICommunityChatAppService _communityChatAppService;

    public CommunityChatHub(ICommunityChatAppService communityChatAppService)
    {
        _communityChatAppService = communityChatAppService;
    }

    public async Task JoinChannel(Guid channelId)
    {
        await _communityChatAppService.EnsureCanAccessChannelAsync(channelId);
        await Groups.AddToGroupAsync(Context.ConnectionId, CommunityChatHubGroups.GetChannelGroup(channelId));
    }

    public async Task LeaveChannel(Guid channelId)
    {
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, CommunityChatHubGroups.GetChannelGroup(channelId));
    }

    public async Task SendTyping(Guid channelId)
    {
        await _communityChatAppService.EnsureCanAccessChannelAsync(channelId);
        var userName = CurrentUser.UserName ?? CurrentUser.Name ?? "User";
        await Clients.OthersInGroup(CommunityChatHubGroups.GetChannelGroup(channelId))
            .SendAsync("UserTyping", new { channelId, userId = CurrentUser.Id, userName });
    }
}
