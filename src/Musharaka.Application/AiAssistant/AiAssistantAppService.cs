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
        var normalized = prompt.ToLowerInvariant();

        if (normalized.Contains("reputation") || normalized.Contains("badge"))
        {
            return "[Rule-based assistant] Reputation grows when you ask helpful questions, provide useful answers, and receive upvotes. " +
                   "Badges recognize milestones like your first question, first answer, and accepted answers. " +
                   "Visit the Reputation page to track your progress.";
        }

        if (normalized.Contains("question") || normalized.Contains("ask"))
        {
            return "[Rule-based assistant] A good question includes a clear title, enough context in the body, the relevant course, and tags. " +
                   "Search existing questions first, then use the New Question button on the Questions page.";
        }

        if (normalized.Contains("answer") || normalized.Contains("helpful"))
        {
            return "[Rule-based assistant] Helpful answers explain the concept step by step, include examples when possible, and stay focused on the question. " +
                   "Upvotes and accepted answers boost your reputation.";
        }

        if (normalized.Contains("channel") || normalized.Contains("post"))
        {
            return "[Rule-based assistant] Each study community has channels like #general, #announcements, and #resources. " +
                   "Join a community, pick a channel from the left sidebar, and read or post updates. Announcement channels are read-only for members.";
        }

        if (normalized.Contains("community") || normalized.Contains("join") || normalized.Contains("private"))
        {
            return "[Rule-based assistant] Study communities let students collaborate around a course or topic. " +
                   "Browse Communities, open one that fits your interests, and click Join. Private communities require a join code from the community owner.";
        }

        if (normalized.Contains("challenge"))
        {
            return "[Rule-based assistant] Challenges are time-bound activities where you compete on reputation-related scores. " +
                   "Open Challenges to see active events, join the leaderboard, and track whether you reached the target score.";
        }

        if (normalized.Contains("certificate"))
        {
            return "[Rule-based assistant] Certificates are awarded when you reach at least 50 reputation points and contribute at least 3 answers. " +
                   "Joining a study community adds Community Builder recognition to your certificate. Visit the Certificates page to check eligibility.";
        }

        if (normalized.Contains("vote") || normalized.Contains("upvote"))
        {
            return "[Rule-based assistant] Use upvotes to highlight helpful questions and answers. You cannot vote on your own content. " +
                   "Voting helps the best content rise to the top for everyone.";
        }

        return "[Rule-based assistant] I provide guided help about Musharaka features — not live AI. " +
               "Try one of the suggested prompts or ask about questions, answers, reputation, communities, channels, challenges, or certificates.";
    }
}
