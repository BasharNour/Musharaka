using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Musharaka.Permissions;
using Volo.Abp.Application.Services;

namespace Musharaka.AiAssistant;

[Authorize(MusharakaPermissions.AiAssistant.Default)]
public class AiAssistantAppService : ApplicationService, IAiAssistantAppService
{
    private static readonly List<string> DefaultPrompts = new()
    {
        "How do I ask a good question?",
        "How does reputation work?",
        "Tips for writing helpful answers",
        "How do I join a study community?",
        "What are community channels?",
        "What are challenges?"
    };

    public Task<List<string>> GetSuggestedPromptsAsync()
    {
        return Task.FromResult(DefaultPrompts);
    }

    public Task<AiAssistantResponseDto> AskAsync(AiAssistantRequestDto input)
    {
        var prompt = input.Prompt?.Trim() ?? string.Empty;
        var reply = BuildReply(prompt);

        return Task.FromResult(new AiAssistantResponseDto
        {
            Reply = reply,
            SuggestedPrompts = DefaultPrompts.Where(p => !p.Equals(prompt, StringComparison.OrdinalIgnoreCase)).Take(3).ToList(),
            IsRuleBased = true
        });
    }

    private static string BuildReply(string prompt)
    {
        var normalized = NormalizePrompt(prompt);

        if (string.IsNullOrWhiteSpace(normalized))
        {
            return BuildFallbackReply();
        }

        if (MatchesAny(normalized, "hi", "hello", "hey", "good morning", "good afternoon", "good evening"))
        {
            return "Hello! I'm Musharaka's built-in guide. Ask me about questions, tags, courses, reputation, communities, challenges, certificates, or anything else on the platform.";
        }

        if (MatchesAny(normalized, "thanks", "thank you", "thx", "appreciate"))
        {
            return "You're welcome! If you have another question about Musharaka, just ask — or try one of the suggested prompts.";
        }

        if (MatchesAny(normalized, "okay", "ok", "got it", "understood", "cool", "great"))
        {
            return "Glad that helped! Feel free to ask another question whenever you need guidance on Musharaka.";
        }

        if (MatchesAny(normalized, "bye", "goodbye", "see you"))
        {
            return "Goodbye! Come back anytime you need help navigating Musharaka.";
        }

        if (MatchesAny(normalized, "tag", "tags", "topic", "topics", "label", "labels"))
        {
            return "Tags help classmates find your question by topic (for example: algorithms, databases, or midterm).\n\n" +
                   "When you create or edit a question, use the Tags field to select one or more tags. Hold Ctrl (or Cmd on Mac) to select multiple tags.\n\n" +
                   "Browse the Tags page to explore topics, or filter questions on the Questions page by tag. " +
                   "Admins can create new tags from the Tags page.";
        }

        if (MatchesAny(normalized, "course", "courses", "class", "classes", "subject", "subjects"))
        {
            return "Courses organize questions and resources by subject.\n\n" +
                   "Open Courses to browse the catalog, view course resources, and find academic discussions linked to each course. " +
                   "When you ask a question, select the course it belongs to so others can find it in the right context.";
        }

        if (MatchesAny(normalized, "comment", "comments", "discussion", "discussions", "thread", "threads", "reply", "replies"))
        {
            return "Comments let you discuss questions and answers in more detail.\n\n" +
                   "On a question's detail page, you can add comments under the question or under individual answers. " +
                   "Keep comments focused and respectful — they help clarify ideas without needing a full new answer.";
        }

        if (MatchesAny(normalized, "vote", "votes", "upvote", "upvotes", "downvote", "downvotes", "voting"))
        {
            return "Voting highlights helpful content for everyone.\n\n" +
                   "Use upvotes on questions and answers you find useful. You cannot vote on your own content. " +
                   "Votes help the best explanations rise to the top and contribute to reputation over time.";
        }

        if (MatchesAny(normalized, "badge", "badges"))
        {
            return "Badges recognize milestones on Musharaka — like your first question, first answer, joining a community, or completing a challenge.\n\n" +
                   "Badges and reputation points are related but separate: some badges mark activity and do not add points. " +
                   "Visit the Reputation page to see badges you have earned and what you can work toward next.";
        }

        if (MatchesAny(normalized, "reputation", "rep score", "points", "score", "ranking", "rank"))
        {
            return "Reputation reflects helpful participation on Musharaka.\n\n" +
                   "You earn points when you ask your first question (+2 once), write your first answer (+5 once), receive upvotes on your content, or have an answer accepted (+15). " +
                   "Badges are milestones and may not always add reputation points. Open the Reputation page to track your score and badges.";
        }

        if (MatchesAny(normalized, "channel", "channels", "announcement", "announcements") ||
            (MatchesAny(normalized, "post", "posts") && MatchesAny(normalized, "community", "communities", "channel")))
        {
            return "Community channels organize conversations inside a study community.\n\n" +
                   "After joining a community, pick a channel from the sidebar — such as general, announcements, questions, or resources. " +
                   "Read posts and share updates in the appropriate channel. Announcement channels are often read-only for regular members.";
        }

        if (MatchesAny(normalized, "community", "communities", "join community", "study group", "study groups") ||
            (MatchesAny(normalized, "join", "private", "public") && MatchesAny(normalized, "community", "communities")))
        {
            return "Study communities are groups where students collaborate around a course or topic.\n\n" +
                   "Go to Communities, open one that interests you, and click Join. Public communities let you join directly. " +
                   "Private communities use join requests — submit a request and wait for the owner or admin to approve it.\n\n" +
                   "Inside a community you can use channels, read posts, and see related course content when a course is linked.";
        }

        if (MatchesAny(normalized, "question", "questions", "ask", "asking", "new question", "post question"))
        {
            return "A good question helps others help you quickly.\n\n" +
                   "Include a clear title, enough context in the body, the relevant course, and useful tags. " +
                   "Search existing questions first to avoid duplicates, then use New Question on the Questions page.";
        }

        if (MatchesAny(normalized, "answer", "answers", "helpful answer", "accepted", "accept answer"))
        {
            return "Helpful answers explain concepts step by step, use examples when possible, and stay focused on the question.\n\n" +
                   "The question author can mark one answer as accepted when it solves the problem. " +
                   "Upvotes and accepted answers both improve your reputation.";
        }

        if (MatchesAny(normalized, "challenge", "challenges", "leaderboard", "compete", "competition"))
        {
            return "Challenges are time-bound activities where you compete on reputation-related scores.\n\n" +
                   "Open Challenges to see active events, join the leaderboard, and track your progress toward the target score.";
        }

        if (MatchesAny(normalized, "certificate", "certificates", "eligibility", "print certificate"))
        {
            return "Certificates recognize sustained contribution on Musharaka.\n\n" +
                   "You typically need enough reputation points and a minimum number of answers to qualify. " +
                   "Joining a study community can add Community Builder recognition. Visit the Certificates page to check your eligibility and print your certificate.";
        }

        if (MatchesAny(normalized, "profile", "my profile", "account", "username", "user page"))
        {
            return "Your profile shows your activity and public information on Musharaka.\n\n" +
                   "Open Profile from the menu to review your details and see how you appear to other students on the platform.";
        }

        if (MatchesAny(normalized, "admin", "dashboard", "admin dashboard", "statistics", "stats", "manage platform"))
        {
            return "The admin dashboard gives platform managers an overview of activity — questions, answers, courses, communities, and more.\n\n" +
                   "If you have admin access, open Admin Dashboard from the menu. Regular students use the main pages like Questions, Courses, and Communities for day-to-day work.";
        }

        if (MatchesAny(normalized, "search", "filter", "filtering", "find", "browse", "sort", "lookup"))
        {
            return "Musharaka makes it easy to find content:\n\n" +
                   "On Questions, filter by course or tag. On Courses, use search to browse the catalog. " +
                   "On Communities, filter by visibility or course. On Tags, explore topics and jump to related questions.";
        }

        return BuildFallbackReply();
    }

    private static string BuildFallbackReply()
    {
        return "I'm Musharaka's built-in guide — not external AI — but I can help with platform features.\n\n" +
               "Try asking about: questions, tags, courses, answers, comments, votes, reputation, badges, " +
               "communities, channels, challenges, certificates, profile, search, or the admin dashboard.\n\n" +
               "Examples: \"How do I add tags?\", \"How do I join a private community?\", or \"How does reputation work?\" " +
               "You can also click a suggested prompt on the right.";
    }

    private static string NormalizePrompt(string prompt)
    {
        return prompt.Trim().ToLowerInvariant();
    }

    private static bool MatchesAny(string normalized, params string[] keywords)
    {
        foreach (var keyword in keywords)
        {
            if (normalized.Contains(keyword, StringComparison.Ordinal))
            {
                return true;
            }
        }

        return false;
    }
}
