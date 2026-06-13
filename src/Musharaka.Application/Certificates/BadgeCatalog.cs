using System.Collections.Generic;
using Musharaka.Reputation;

namespace Musharaka.Certificates;

public record BadgeInfo(string Name, string Description, string Icon, string Color, string RelatedAchievement);

public static class BadgeCatalog
{
    public static readonly IReadOnlyDictionary<BadgeType, BadgeInfo> Map = new Dictionary<BadgeType, BadgeInfo>
    {
        [BadgeType.FirstQuestion] = new("First Question", "Asked your very first question.", "fa-circle-question", "#6366f1", "First Question"),
        [BadgeType.FirstAnswer] = new("First Answer", "Wrote your first answer to help a classmate.", "fa-reply", "#0ea5e9", "First Answer"),
        [BadgeType.HelpfulAnswer] = new("Helpful Answer", "Received enough upvotes on an answer.", "fa-thumbs-up", "#22c55e", "Helpful Answer"),
        [BadgeType.AcceptedAnswer] = new("Accepted Answer", "Had an answer accepted as the solution.", "fa-circle-check", "#10b981", "Accepted Helper"),
        [BadgeType.PopularQuestion] = new("Popular Question", "Asked a question that resonated with the community.", "fa-fire", "#f97316", "Popular Question"),
        [BadgeType.HelpfulContributor] = new("Helpful Contributor", "Reached 50 reputation by helping others.", "fa-hands-helping", "#8b5cf6", "Helpful Contributor"),
        [BadgeType.TrustedHelper] = new("Trusted Helper", "Earned 3 accepted answers.", "fa-user-shield", "#0d9488", "Trusted Helper"),
        [BadgeType.CommunityMember] = new("Community Member", "Joined a study community.", "fa-users", "#3b82f6", "Community Member"),
        [BadgeType.CommunityBuilder] = new("Community Builder", "Joined multiple study communities.", "fa-people-group", "#2563eb", "Community Builder"),
        [BadgeType.ActiveDiscussant] = new("Active Discussant", "Wrote 5 or more comments.", "fa-comments", "#a855f7", "Active Discussant"),
        [BadgeType.TopContributor] = new("Top Contributor", "Reached 100 reputation.", "fa-crown", "#eab308", "Top Contributor"),
        [BadgeType.ChallengeParticipant] = new("Challenge Participant", "Joined a community challenge.", "fa-flag-checkered", "#ef4444", "Challenge Participant")
    };

    public static BadgeInfo Get(BadgeType type)
    {
        return Map.TryGetValue(type, out var info)
            ? info
            : new BadgeInfo(type.ToString(), string.Empty, "fa-award", "#6b7280", string.Empty);
    }
}
