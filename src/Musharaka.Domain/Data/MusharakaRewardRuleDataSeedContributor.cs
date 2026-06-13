using System;
using System.Linq;
using System.Threading.Tasks;
using Musharaka.Achievements;
using Musharaka.Reputation;
using Volo.Abp.Data;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Guids;

namespace Musharaka.Data;

/// <summary>
/// Seeds the default (system) achievement and certificate rules.
/// Idempotent: rules are matched by unique Code. Missing rules are inserted.
/// Existing system rules are corrected to canonical defaults without touching custom rules.
/// </summary>
public class MusharakaRewardRuleDataSeedContributor : IDataSeedContributor, ITransientDependency
{
    private readonly IGuidGenerator _guidGenerator;
    private readonly IRepository<AchievementRule, Guid> _achievementRuleRepository;
    private readonly IRepository<CertificateRule, Guid> _certificateRuleRepository;

    public MusharakaRewardRuleDataSeedContributor(
        IGuidGenerator guidGenerator,
        IRepository<AchievementRule, Guid> achievementRuleRepository,
        IRepository<CertificateRule, Guid> certificateRuleRepository)
    {
        _guidGenerator = guidGenerator;
        _achievementRuleRepository = achievementRuleRepository;
        _certificateRuleRepository = certificateRuleRepository;
    }

    public async Task SeedAsync(DataSeedContext context)
    {
        await SeedAchievementRulesAsync();
        await SeedCertificateRulesAsync();
    }

    private async Task SeedAchievementRulesAsync()
    {
        var defaults = new (string Code, string Title, string Description, string Requirement, MetricType Metric, int Target, BadgeType Badge, string Icon, int Order)[]
        {
            ("FirstQuestion", "First Question", "Ask your first question and start learning together.", "Ask at least 1 question", MetricType.QuestionsCount, 1, BadgeType.FirstQuestion, "fa-circle-question", 1),
            ("FirstAnswer", "First Answer", "Write your first answer to help a classmate.", "Write at least 1 answer", MetricType.AnswersCount, 1, BadgeType.FirstAnswer, "fa-reply", 2),
            ("HelpfulContributor", "Helpful Contributor", "Grow your reputation by helping others.", "Reach 50 reputation", MetricType.ReputationScore, 50, BadgeType.HelpfulContributor, "fa-hands-helping", 3),
            ("AcceptedHelper", "Accepted Helper", "Get one of your answers accepted as the solution.", "Get at least 1 accepted answer", MetricType.AcceptedAnswersCount, 1, BadgeType.AcceptedAnswer, "fa-circle-check", 4),
            ("TrustedHelper", "Trusted Helper", "Become a reliable source of accepted answers.", "Get at least 3 accepted answers", MetricType.AcceptedAnswersCount, 3, BadgeType.TrustedHelper, "fa-user-shield", 5),
            ("CommunityMember", "Community Member", "Join a study community to collaborate.", "Join at least 1 community", MetricType.CommunitiesJoinedCount, 1, BadgeType.CommunityMember, "fa-users", 6),
            ("CommunityBuilder", "Community Builder", "Be active across multiple communities.", "Join at least 2 communities", MetricType.CommunitiesJoinedCount, 2, BadgeType.CommunityBuilder, "fa-people-group", 7),
            ("ActiveDiscussant", "Active Discussant", "Take part in discussions with comments.", "Write at least 5 comments", MetricType.CommentsCount, 5, BadgeType.ActiveDiscussant, "fa-comments", 8),
            ("ChallengeParticipant", "Challenge Participant", "Join a community challenge and compete.", "Join at least 1 challenge", MetricType.ChallengesJoinedCount, 1, BadgeType.ChallengeParticipant, "fa-flag-checkered", 9),
            ("TopContributor", "Top Contributor", "Reach the top tier of community contributors.", "Reach 100 reputation", MetricType.ReputationScore, 100, BadgeType.TopContributor, "fa-crown", 10)
        };

        foreach (var d in defaults)
        {
            var existing = await _achievementRuleRepository.FindAsync(r => r.Code == d.Code);
            if (existing == null)
            {
                await _achievementRuleRepository.InsertAsync(new AchievementRule(_guidGenerator.Create())
                {
                    Code = d.Code,
                    Title = d.Title,
                    Description = d.Description,
                    RequirementText = d.Requirement,
                    MetricType = d.Metric,
                    TargetValue = d.Target,
                    RewardBadgeType = (int)d.Badge,
                    Icon = d.Icon,
                    DisplayOrder = d.Order,
                    IsActive = true,
                    IsSystem = true
                });
                continue;
            }

            if (!existing.IsSystem)
            {
                continue;
            }

            existing.Title = d.Title;
            existing.Description = d.Description;
            existing.RequirementText = d.Requirement;
            existing.MetricType = d.Metric;
            existing.TargetValue = d.Target;
            existing.RewardBadgeType = (int)d.Badge;
            existing.Icon = d.Icon;
            existing.DisplayOrder = d.Order;
            await _achievementRuleRepository.UpdateAsync(existing);
        }
    }

    private async Task SeedCertificateRulesAsync()
    {
        var defaults = new (string Code, string Title, string Description, string Requirement, MetricType Primary, int PrimaryTarget, MetricType? Secondary, int? SecondaryTarget, string Level, string Icon, int Order)[]
        {
            ("HelpfulContributorCertificate", "Helpful Contributor Certificate",
                "Awarded for consistently helping classmates with quality answers.",
                "Reputation >= 50 and Answers >= 3",
                MetricType.ReputationScore, 50, MetricType.AnswersCount, 3, "Helpful Contributor", "fa-hands-helping", 1),

            ("TrustedHelperCertificate", "Trusted Helper Certificate",
                "Awarded for repeatedly providing accepted solutions.",
                "Accepted answers >= 3",
                MetricType.AcceptedAnswersCount, 3, null, null, "Trusted Helper", "fa-user-shield", 2),

            ("CommunityBuilderCertificate", "Community Builder Certificate",
                "Awarded for actively building and joining study communities.",
                "Communities joined >= 1",
                MetricType.CommunitiesJoinedCount, 1, null, null, "Community Builder", "fa-people-group", 3),

            ("TopContributorCertificate", "Top Contributor Certificate",
                "Awarded for reaching the highest tier of community contribution.",
                "Reputation >= 100",
                MetricType.ReputationScore, 100, null, null, "Top Contributor", "fa-crown", 4),

            ("ChallengeCompletionCertificate", "Challenge Completion Certificate",
                "Awarded for completing at least one community challenge.",
                "Completed challenges >= 1",
                MetricType.ChallengesCompletedCount, 1, null, null, "Challenge Champion", "fa-flag-checkered", 5)
        };

        foreach (var d in defaults)
        {
            var existing = await _certificateRuleRepository.FindAsync(r => r.Code == d.Code);
            if (existing == null)
            {
                await _certificateRuleRepository.InsertAsync(new CertificateRule(_guidGenerator.Create())
                {
                    Code = d.Code,
                    Title = d.Title,
                    Description = d.Description,
                    RequirementText = d.Requirement,
                    PrimaryMetricType = d.Primary,
                    PrimaryTargetValue = d.PrimaryTarget,
                    SecondaryMetricType = d.Secondary,
                    SecondaryTargetValue = d.SecondaryTarget,
                    Level = d.Level,
                    Icon = d.Icon,
                    DisplayOrder = d.Order,
                    IsActive = true,
                    IsSystem = true
                });
                continue;
            }

            if (!existing.IsSystem)
            {
                continue;
            }

            existing.Title = d.Title;
            existing.Description = d.Description;
            existing.RequirementText = d.Requirement;
            existing.PrimaryMetricType = d.Primary;
            existing.PrimaryTargetValue = d.PrimaryTarget;
            existing.SecondaryMetricType = d.Secondary;
            existing.SecondaryTargetValue = d.SecondaryTarget;
            existing.Level = d.Level;
            existing.Icon = d.Icon;
            existing.DisplayOrder = d.Order;
            await _certificateRuleRepository.UpdateAsync(existing);
        }
    }
}
