using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Musharaka.Achievements;
using Musharaka.Admin;
using Musharaka.Data;
using Musharaka.Permissions;
using Musharaka.Profile;
using Musharaka.Reputation;
using Volo.Abp.Authorization;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Identity;
using Volo.Abp.Users;

namespace Musharaka.Certificates;

[Authorize(MusharakaPermissions.Certificates.Default)]
public class CertificateAppService : MusharakaAppService, ICertificateAppService
{
    private const int MinimumReputation = 50;
    private const int MinimumAnswers = 3;

    private const string AdminRewardMessage =
        "Achievements, badges, and certificates are designed for student users. " +
        "Admin accounts manage the reward system and do not earn student rewards.";

    private readonly IProfileAppService _profileAppService;
    private readonly IRepository<UserBadge, Guid> _badgeRepository;
    private readonly IRepository<AchievementRule, Guid> _achievementRuleRepository;
    private readonly IRepository<CertificateRule, Guid> _certificateRuleRepository;
    private readonly RewardMetricsCalculator _metricsCalculator;
    private readonly ReputationManager _reputationManager;
    private readonly IIdentityUserRepository _identityUserRepository;
    private readonly IdentityUserManager _userManager;
    private readonly AdminUserChecker _adminUserChecker;

    public CertificateAppService(
        IProfileAppService profileAppService,
        IRepository<UserBadge, Guid> badgeRepository,
        IRepository<AchievementRule, Guid> achievementRuleRepository,
        IRepository<CertificateRule, Guid> certificateRuleRepository,
        RewardMetricsCalculator metricsCalculator,
        ReputationManager reputationManager,
        IIdentityUserRepository identityUserRepository,
        IdentityUserManager userManager,
        AdminUserChecker adminUserChecker)
    {
        _profileAppService = profileAppService;
        _badgeRepository = badgeRepository;
        _achievementRuleRepository = achievementRuleRepository;
        _certificateRuleRepository = certificateRuleRepository;
        _metricsCalculator = metricsCalculator;
        _reputationManager = reputationManager;
        _identityUserRepository = identityUserRepository;
        _userManager = userManager;
        _adminUserChecker = adminUserChecker;
    }

    public async Task<CertificateDto> GetMyCertificateAsync()
    {
        if (!CurrentUser.IsAuthenticated)
        {
            throw new AbpAuthorizationException();
        }

        var profile = await _profileAppService.GetMyProfileAsync();
        var isAdmin = await _adminUserChecker.IsCurrentUserInAdminRoleAsync();
        var metrics = await _metricsCalculator.GetMetricsAsync(profile.UserId);
        var communitiesJoined = metrics[MetricType.CommunitiesJoinedCount];

        var isEligible = !isAdmin &&
                         profile.ReputationScore >= MinimumReputation &&
                         profile.AnswersCount >= MinimumAnswers;

        var hasCommunityBuilder = !isAdmin && communitiesJoined >= 1;

        return new CertificateDto
        {
            UserId = profile.UserId,
            UserName = profile.UserName,
            Title = hasCommunityBuilder
                ? "Musharaka Community Builder Certificate"
                : "Musharaka Community Certificate",
            Level = ResolveLevel(profile.ReputationScore),
            ReputationScore = profile.ReputationScore,
            QuestionsCount = profile.QuestionsCount,
            AnswersCount = profile.AnswersCount,
            AcceptedAnswersCount = profile.AcceptedAnswersCount,
            Badges = profile.Badges.Select(b => BadgeCatalog.Get(b).Name).ToList(),
            IsEligible = isEligible,
            EligibilityMessage = isAdmin
                ? AdminRewardMessage
                : isEligible
                    ? "You have earned this certificate based on your community contributions."
                    : $"Earn at least {MinimumReputation} reputation points and {MinimumAnswers} answers to unlock your certificate.",
            CommunitiesJoinedCount = communitiesJoined,
            HasCommunityBuilderCertificate = hasCommunityBuilder,
            CommunityBuilderMessage = hasCommunityBuilder
                ? $"You have joined {communitiesJoined} study communit{(communitiesJoined == 1 ? "y" : "ies")} — thank you for building Musharaka together."
                : "Join at least one study community to earn the Community Builder recognition on your certificate.",
            IssuedAt = Clock.Now
        };
    }

    public async Task<AchievementsPageDto> GetMyAchievementsAsync()
    {
        if (!CurrentUser.IsAuthenticated)
        {
            throw new AbpAuthorizationException();
        }

        var userId = CurrentUser.GetId();
        var profile = await _profileAppService.GetMyProfileAsync();

        if (await _adminUserChecker.IsCurrentUserInAdminRoleAsync())
        {
            return new AchievementsPageDto
            {
                UserId = userId,
                UserName = profile.UserName,
                Level = "Platform Administrator",
                IsAdminUser = true,
                AdminMessage = AdminRewardMessage,
                IssuedAt = Clock.Now
            };
        }

        var metrics = await _metricsCalculator.GetMetricsAsync(userId);
        var rules = (await _achievementRuleRepository.GetListAsync(r => r.IsActive))
            .OrderBy(r => r.DisplayOrder)
            .ThenBy(r => r.Title)
            .ToList();

        var achievements = rules.Select(rule =>
        {
            var current = metrics.GetValueOrDefault(rule.MetricType);
            var completed = current >= rule.TargetValue;
            return new AchievementDto
            {
                Code = rule.Code,
                Title = rule.Title,
                Description = rule.Description,
                Requirement = rule.RequirementText,
                CurrentValue = Math.Min(current, rule.TargetValue),
                TargetValue = rule.TargetValue,
                IsCompleted = completed,
                RewardBadgeName = rule.RewardBadgeType.HasValue
                    ? BadgeCatalog.Get((BadgeType)rule.RewardBadgeType.Value).Name
                    : string.Empty,
                Icon = string.IsNullOrWhiteSpace(rule.Icon) ? "fa-award" : rule.Icon
            };
        }).ToList();

        var earnedBadges = rules
            .Where(r => r.RewardBadgeType.HasValue && metrics.GetValueOrDefault(r.MetricType) >= r.TargetValue)
            .Select(r => (BadgeType)r.RewardBadgeType!.Value)
            .ToList();
        await _reputationManager.SyncRuleBadgesAsync(userId, earnedBadges);

        var badges = await BuildBadgesAsync(userId, earnedBadges);

        var certificateRules = (await _certificateRuleRepository.GetListAsync(r => r.IsActive))
            .OrderBy(r => r.DisplayOrder)
            .ThenBy(r => r.Title)
            .ToList();
        var certificates = certificateRules.Select(rule => BuildCertificateItem(rule, metrics)).ToList();

        return new AchievementsPageDto
        {
            UserId = userId,
            UserName = profile.UserName,
            ReputationScore = metrics[MetricType.ReputationScore],
            QuestionsCount = metrics[MetricType.QuestionsCount],
            AnswersCount = metrics[MetricType.AnswersCount],
            AcceptedAnswersCount = metrics[MetricType.AcceptedAnswersCount],
            CommentsCount = metrics[MetricType.CommentsCount],
            CommunitiesJoinedCount = metrics[MetricType.CommunitiesJoinedCount],
            ChallengesJoinedCount = metrics[MetricType.ChallengesJoinedCount],
            ChallengesCompletedCount = metrics[MetricType.ChallengesCompletedCount],
            BadgesEarnedCount = badges.Count,
            Level = ResolveLevel(metrics[MetricType.ReputationScore]),
            IsAdminUser = false,
            IssuedAt = Clock.Now,
            Achievements = achievements,
            Badges = badges,
            Certificates = certificates
        };
    }

    [Authorize(MusharakaPermissions.Achievements.Manage)]
    public async Task<AchievementsAdminDto> GetAdminDashboardAsync()
    {
        var achievementRules = (await _achievementRuleRepository.GetListAsync())
            .OrderBy(r => r.DisplayOrder)
            .ThenBy(r => r.Title)
            .ToList();
        var certificateRules = (await _certificateRuleRepository.GetListAsync())
            .OrderBy(r => r.DisplayOrder)
            .ThenBy(r => r.Title)
            .ToList();

        var adminUserIds = (await _userManager.GetUsersInRoleAsync(StudentRoleDataSeeder.AdminRoleName))
            .Select(u => u.Id)
            .ToList();
        var adminIdSet = adminUserIds.ToHashSet();

        var studentBadgeCount = adminIdSet.Count == 0
            ? (int)await _badgeRepository.CountAsync()
            : await AsyncExecuter.CountAsync(
                (await _badgeRepository.GetQueryableAsync()).Where(b => !adminIdSet.Contains(b.UserId)));

        var students = (await _identityUserRepository.GetListAsync())
            .Where(u => !adminIdSet.Contains(u.Id))
            .ToList();

        var activeCertificateRules = certificateRules.Where(r => r.IsActive).ToList();
        var progress = await BuildStudentProgressAsync(students, activeCertificateRules);
        var eligibleStudents = progress.Count(p => p.EligibleCertificatesCount > 0);

        return new AchievementsAdminDto
        {
            AdminMessage = AdminRewardMessage,
            ActiveAchievementsCount = achievementRules.Count(r => r.IsActive),
            ActiveBadgeTypesCount = BadgeCatalog.Map.Count,
            ActiveCertificateTypesCount = activeCertificateRules.Count,
            BadgesAwardedToStudents = studentBadgeCount,
            EligibleStudentsCount = eligibleStudents,
            Achievements = achievementRules.Select(RewardRuleDtoMapper.MapAchievementRule).ToList(),
            Badges = BadgeCatalog.Map.Select(kvp => new BadgeDisplayDto
            {
                Code = kvp.Key.ToString(),
                Name = kvp.Value.Name,
                Description = kvp.Value.Description,
                Icon = kvp.Value.Icon,
                Color = kvp.Value.Color,
                RelatedAchievement = kvp.Value.RelatedAchievement
            }).OrderBy(b => b.Name).ToList(),
            Certificates = certificateRules.Select(RewardRuleDtoMapper.MapCertificateRule).ToList(),
            StudentProgress = progress
                .OrderByDescending(p => p.ReputationScore)
                .ThenBy(p => p.UserName)
                .ToList()
        };
    }

    private CertificateItemDto BuildCertificateItem(CertificateRule rule, Dictionary<MetricType, int> metrics)
    {
        var requirements = new List<CertificateRequirementDto>
        {
            new()
            {
                Label = RewardMetricsCalculator.MetricLabel(rule.PrimaryMetricType),
                CurrentValue = metrics.GetValueOrDefault(rule.PrimaryMetricType),
                TargetValue = rule.PrimaryTargetValue
            }
        };

        if (rule.SecondaryMetricType.HasValue && rule.SecondaryTargetValue.HasValue)
        {
            requirements.Add(new CertificateRequirementDto
            {
                Label = RewardMetricsCalculator.MetricLabel(rule.SecondaryMetricType.Value),
                CurrentValue = metrics.GetValueOrDefault(rule.SecondaryMetricType.Value),
                TargetValue = rule.SecondaryTargetValue.Value
            });
        }

        var item = new CertificateItemDto
        {
            Code = rule.Code,
            Title = rule.Title,
            Description = rule.Description,
            Level = rule.Level,
            Icon = string.IsNullOrWhiteSpace(rule.Icon) ? "fa-certificate" : rule.Icon,
            SupportsCompletion = true,
            Requirements = requirements,
            IsUnlocked = requirements.All(r => r.IsMet)
        };

        if (!item.IsUnlocked)
        {
            item.LockedHint = "Keep contributing to unlock this certificate.";
        }

        return item;
    }

    private static bool IsCertificateMet(CertificateRule rule, Dictionary<MetricType, int> metrics)
    {
        if (metrics.GetValueOrDefault(rule.PrimaryMetricType) < rule.PrimaryTargetValue)
        {
            return false;
        }

        if (rule.SecondaryMetricType.HasValue && rule.SecondaryTargetValue.HasValue &&
            metrics.GetValueOrDefault(rule.SecondaryMetricType.Value) < rule.SecondaryTargetValue.Value)
        {
            return false;
        }

        return true;
    }

    private async Task<List<BadgeDisplayDto>> BuildBadgesAsync(Guid userId, List<BadgeType> earnedFromRules)
    {
        var persisted = await _badgeRepository.GetListAsync(b => b.UserId == userId);
        var earnedDates = persisted
            .GroupBy(b => b.BadgeType)
            .ToDictionary(g => g.Key, g => (DateTime?)g.Min(x => x.AwardedAt));

        var types = new HashSet<BadgeType>(persisted.Select(b => b.BadgeType));
        foreach (var badge in earnedFromRules)
        {
            types.Add(badge);
        }

        return types
            .Select(type =>
            {
                var info = BadgeCatalog.Get(type);
                return new BadgeDisplayDto
                {
                    Code = type.ToString(),
                    Name = info.Name,
                    Description = info.Description,
                    Icon = info.Icon,
                    Color = info.Color,
                    EarnedAt = earnedDates.GetValueOrDefault(type),
                    RelatedAchievement = info.RelatedAchievement
                };
            })
            .OrderBy(b => b.EarnedAt ?? DateTime.MaxValue)
            .ThenBy(b => b.Name)
            .ToList();
    }

    private async Task<List<StudentProgressDto>> BuildStudentProgressAsync(
        List<IdentityUser> students,
        List<CertificateRule> activeCertificateRules)
    {
        if (students.Count == 0)
        {
            return new List<StudentProgressDto>();
        }

        var userIds = students.Select(s => s.Id).ToList();
        var metricsByUser = await _metricsCalculator.GetMetricsForUsersAsync(userIds);

        var badgeQueryable = await _badgeRepository.GetQueryableAsync();
        var badgeCounts = await AsyncExecuter.ToListAsync(
            badgeQueryable
                .Where(b => userIds.Contains(b.UserId))
                .GroupBy(b => b.UserId)
                .Select(g => new { UserId = g.Key, Count = g.Count() }));
        var badgesByUserId = badgeCounts.ToDictionary(x => x.UserId, x => x.Count);

        var progress = new List<StudentProgressDto>(students.Count);
        foreach (var student in students)
        {
            var metrics = metricsByUser.GetValueOrDefault(student.Id) ?? new Dictionary<MetricType, int>();
            var eligibleCertificates = activeCertificateRules.Count(r => IsCertificateMet(r, metrics));

            progress.Add(new StudentProgressDto
            {
                UserId = student.Id,
                UserName = student.UserName ?? string.Empty,
                ReputationScore = metrics.GetValueOrDefault(MetricType.ReputationScore),
                QuestionsCount = metrics.GetValueOrDefault(MetricType.QuestionsCount),
                AnswersCount = metrics.GetValueOrDefault(MetricType.AnswersCount),
                AcceptedAnswersCount = metrics.GetValueOrDefault(MetricType.AcceptedAnswersCount),
                CommunitiesJoinedCount = metrics.GetValueOrDefault(MetricType.CommunitiesJoinedCount),
                BadgesEarnedCount = badgesByUserId.GetValueOrDefault(student.Id),
                EligibleCertificatesCount = eligibleCertificates
            });
        }

        return progress;
    }

    private static string ResolveLevel(int reputationScore)
    {
        return reputationScore switch
        {
            >= 100 => "Expert Contributor",
            >= 75 => "Advanced Scholar",
            >= 50 => "Active Learner",
            _ => "Emerging Member"
        };
    }
}
