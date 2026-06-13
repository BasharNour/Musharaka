using System;
using System.Collections.Generic;

namespace Musharaka.Certificates;

public class AchievementsPageDto
{
    public Guid UserId { get; set; }

    public string UserName { get; set; } = string.Empty;

    public int ReputationScore { get; set; }

    public int QuestionsCount { get; set; }

    public int AnswersCount { get; set; }

    public int AcceptedAnswersCount { get; set; }

    public int CommentsCount { get; set; }

    public int CommunitiesJoinedCount { get; set; }

    public int ChallengesJoinedCount { get; set; }

    public int ChallengesCompletedCount { get; set; }

    public int BadgesEarnedCount { get; set; }

    public string Level { get; set; } = string.Empty;

    public bool IsAdminUser { get; set; }

    public string AdminMessage { get; set; } = string.Empty;

    public DateTime IssuedAt { get; set; }

    public List<AchievementDto> Achievements { get; set; } = new();

    public List<BadgeDisplayDto> Badges { get; set; } = new();

    public List<CertificateItemDto> Certificates { get; set; } = new();
}

public class AchievementDto
{
    public string Code { get; set; } = string.Empty;

    public string Title { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public string Requirement { get; set; } = string.Empty;

    public int CurrentValue { get; set; }

    public int TargetValue { get; set; }

    public bool IsCompleted { get; set; }

    public string RewardBadgeName { get; set; } = string.Empty;

    public string Icon { get; set; } = string.Empty;
}

public class BadgeDisplayDto
{
    public string Code { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public string Icon { get; set; } = string.Empty;

    public string Color { get; set; } = string.Empty;

    public DateTime? EarnedAt { get; set; }

    public string RelatedAchievement { get; set; } = string.Empty;
}

public class CertificateItemDto
{
    public string Code { get; set; } = string.Empty;

    public string Title { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public string Level { get; set; } = string.Empty;

    public string Icon { get; set; } = string.Empty;

    public bool SupportsCompletion { get; set; }

    public List<CertificateRequirementDto> Requirements { get; set; } = new();

    public bool IsUnlocked { get; set; }

    public string LockedHint { get; set; } = string.Empty;
}

public class CertificateRequirementDto
{
    public string Label { get; set; } = string.Empty;

    public int CurrentValue { get; set; }

    public int TargetValue { get; set; }

    public bool IsMet => CurrentValue >= TargetValue;
}
