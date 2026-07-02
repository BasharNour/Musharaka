using System;

namespace Musharaka.Web.Hubs;

public static class CommunityChatHubGroups
{
    public static string GetChannelGroup(Guid channelId) => $"channel:{channelId:D}";
}
