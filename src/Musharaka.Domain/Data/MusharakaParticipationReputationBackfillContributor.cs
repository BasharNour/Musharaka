using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Musharaka.Reputation;
using Volo.Abp.Data;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Guids;
using Volo.Abp.Identity;
using Volo.Abp.Uow;

namespace Musharaka.Data;

/// <summary>
/// Ensures first-question (+2) and first-answer (+5) participation bonuses are reflected in
/// <see cref="UserReputation.Score"/> for users who earned badges before participation points existed.
/// Idempotent: sets Score to max(current, expectedMin) on every run.
/// </summary>
public class MusharakaParticipationReputationBackfillContributor : IDataSeedContributor, ITransientDependency
{
    private const int FirstQuestionBonus = 2;
    private const int FirstAnswerBonus = 5;

    private readonly IRepository<UserBadge, Guid> _badgeRepository;
    private readonly IRepository<UserReputation, Guid> _reputationRepository;
    private readonly IdentityUserManager _userManager;
    private readonly IGuidGenerator _guidGenerator;

    public MusharakaParticipationReputationBackfillContributor(
        IRepository<UserBadge, Guid> badgeRepository,
        IRepository<UserReputation, Guid> reputationRepository,
        IdentityUserManager userManager,
        IGuidGenerator guidGenerator)
    {
        _badgeRepository = badgeRepository;
        _reputationRepository = reputationRepository;
        _userManager = userManager;
        _guidGenerator = guidGenerator;
    }

    [UnitOfWork]
    public virtual async Task SeedAsync(DataSeedContext context)
    {
        var participationBadges = await _badgeRepository.GetListAsync(b =>
            b.BadgeType == BadgeType.FirstQuestion || b.BadgeType == BadgeType.FirstAnswer);

        var badgesByUser = participationBadges
            .GroupBy(b => b.UserId)
            .ToDictionary(g => g.Key, g => g.Select(b => b.BadgeType).ToHashSet());

        foreach (var (userId, badgeTypes) in badgesByUser)
        {
            if (await IsAdminUserAsync(userId))
            {
                continue;
            }

            var expectedMin = 0;
            if (badgeTypes.Contains(BadgeType.FirstQuestion))
            {
                expectedMin += FirstQuestionBonus;
            }

            if (badgeTypes.Contains(BadgeType.FirstAnswer))
            {
                expectedMin += FirstAnswerBonus;
            }

            if (expectedMin == 0)
            {
                continue;
            }

            var reputation = await _reputationRepository.FindAsync(r => r.UserId == userId);
            if (reputation == null)
            {
                reputation = new UserReputation(_guidGenerator.Create())
                {
                    UserId = userId,
                    Score = expectedMin
                };
                await _reputationRepository.InsertAsync(reputation, autoSave: true);
                continue;
            }

            if (reputation.Score < expectedMin)
            {
                reputation.Score = expectedMin;
                await _reputationRepository.UpdateAsync(reputation, autoSave: true);
            }
        }
    }

    private async Task<bool> IsAdminUserAsync(Guid userId)
    {
        var user = await _userManager.FindByIdAsync(userId.ToString());
        if (user == null)
        {
            return false;
        }

        return await _userManager.IsInRoleAsync(user, StudentRoleDataSeeder.AdminRoleName);
    }
}
