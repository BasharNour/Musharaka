using System;
using System.Collections.Generic;
using Musharaka.Achievements;

namespace Musharaka.Certificates;

public class AchievementsAdminDto
{
    public string AdminMessage { get; set; } = string.Empty;

    public int ActiveAchievementsCount { get; set; }

    public int ActiveBadgeTypesCount { get; set; }

    public int ActiveCertificateTypesCount { get; set; }

    public int BadgesAwardedToStudents { get; set; }

    public int EligibleStudentsCount { get; set; }

    public List<AchievementRuleDto> Achievements { get; set; } = new();

    public List<BadgeDisplayDto> Badges { get; set; } = new();

    public List<CertificateRuleDto> Certificates { get; set; } = new();

    public List<StudentProgressDto> StudentProgress { get; set; } = new();
}

public class StudentProgressDto
{
    public Guid UserId { get; set; }

    public string UserName { get; set; } = string.Empty;

    public int ReputationScore { get; set; }

    public int QuestionsCount { get; set; }

    public int AnswersCount { get; set; }

    public int AcceptedAnswersCount { get; set; }

    public int CommunitiesJoinedCount { get; set; }

    public int BadgesEarnedCount { get; set; }

    public int EligibleCertificatesCount { get; set; }
}
