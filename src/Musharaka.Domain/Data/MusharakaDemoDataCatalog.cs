using System;
using System.Collections.Generic;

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

    public static readonly IReadOnlyList<string> CourseCodes = new[]
    {
        "CS101", "CS201", "CS301", "CS330", "CS350", "CS370", "CS410"
    };

    public static readonly IReadOnlyList<string> TagSlugs = new[]
    {
        "csharp", "dotnet", "sql", "entity-framework", "database-design",
        "algorithms", "data-structures", "operating-systems", "html-css",
        "javascript", "software-engineering", "abp-framework", "ai",
        "machine-learning", "exam-prep"
    };

    public static readonly IReadOnlyList<string> QuestionTitles = new[]
    {
        "How do I fix a null reference exception in C#?",
        "What is the difference between primary key and foreign key?",
        "Why does Entity Framework create a new migration?",
        "How does Round Robin scheduling work in Operating Systems?",
        "When should I use an interface instead of an abstract class?",
        "How can I center a div using CSS?",
        "What is the difference between stack and queue?",
        "What is normalization in database design?",
        "How does dependency injection work in ASP.NET Core?",
        "What is the difference between supervised and unsupervised learning?",
        "How do I choose the right data structure for a problem?",
        "What are functional and non-functional requirements?"
    };

    public static readonly IReadOnlyList<string> CommunityNames = new[]
    {
        "CS101 Programming Circle",
        "Database Study Hub",
        "Operating Systems Research Group",
        "Web Development Lab",
        "Software Engineering Team Space",
        "AI Study Circle"
    };

    public static readonly IReadOnlyList<string> LegacyCommunityNames = new[]
    {
        "CS101 Study Group",
        "Database Learners",
        "Web Dev Circle",
        "Algorithms Study Hub",
        "OS Research Circle"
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
