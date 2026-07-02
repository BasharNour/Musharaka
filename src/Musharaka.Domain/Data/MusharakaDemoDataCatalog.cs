using System;
using System.Collections.Generic;
using System.Linq;

namespace Musharaka.Data;

public static class MusharakaDemoDataCatalog
{
    public const string DemoEmailDomain = "@musharaka.demo";

    public static readonly IReadOnlyList<string> DemoUserEmails = new[]
    {
        "student1@musharaka.demo",
        "student2@musharaka.demo",
        "student3@musharaka.demo",
        "mentor@musharaka.demo"
    };

    public static readonly IReadOnlyList<string> CourseCodes =
        MusharakaItStudyPlanDemoDefinitions.Courses
            .Select(c => c.Code)
            .ToArray();

    public static readonly IReadOnlyList<string> TagSlugs =
        MusharakaItStudyPlanDemoDefinitions.Tags
            .Select(t => t.Slug)
            .ToArray();

    public static readonly IReadOnlyList<string> QuestionTitles =
        MusharakaItStudyPlanDemoDefinitions.GetAllQuestionTitles();

    public static readonly IReadOnlyList<string> CommunityNames =
        MusharakaItStudyPlanDemoDefinitions.GetAllCommunityNames();

    public static readonly IReadOnlyList<string> LegacyCommunityNames = new[]
    {
        "CS101 Study Group",
        "Database Learners",
        "Web Dev Circle",
        "Algorithms Study Hub",
        "OS Research Circle",
        "CS101 Programming Circle",
        "Database Study Hub",
        "Operating Systems Research Group",
        "Web Development Lab",
        "Software Engineering Team Space",
        "AI Study Circle"
    };

    public static readonly IReadOnlyList<string> ChallengeTitles = new[]
    {
        "Answer Sprint: Help 3 classmates",
        "Database Week Challenge",
        "Algorithms Practice Tournament",
        "Community Builder Quest",
        "Accepted Answer Quest",
        "Exam Prep Marathon"
    };

    public static readonly IReadOnlyList<string> LegacyChallengeTitles = new[]
    {
        "Answer Sprint",
        "Question Explorer"
    };

    public static readonly IReadOnlyList<string> MessyTitlePatterns = new[]
    {
        "test", "asd", "asdf", "hello", "q1", "q2", "new question",
        "untitled", "aaa", "bbb", "zzz", "foo", "bar", "sample"
    };

    public static bool IsDemoEmail(string? email)
    {
        return !string.IsNullOrWhiteSpace(email) &&
               email.EndsWith(DemoEmailDomain, StringComparison.OrdinalIgnoreCase);
    }

    public static bool IsMessyTestTitle(string title)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            return true;
        }

        var normalized = title.Trim().ToLowerInvariant();
        if (normalized.Length <= 2)
        {
            return true;
        }

        foreach (var pattern in MessyTitlePatterns)
        {
            if (normalized == pattern ||
                normalized.StartsWith(pattern + " ", StringComparison.Ordinal) ||
                normalized.EndsWith(" " + pattern, StringComparison.Ordinal) ||
                normalized.Contains(" " + pattern + " ", StringComparison.Ordinal))
            {
                return true;
            }
        }

        return false;
    }
}
