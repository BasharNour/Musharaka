using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Musharaka.Permissions;
using Musharaka.Reputation;
using Volo.Abp.Application.Services;
using Volo.Abp.Authorization;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Identity;
using Volo.Abp.Users;

namespace Musharaka.Challenges;

[Authorize(MusharakaPermissions.Challenges.Default)]
public class ChallengeAppService : ApplicationService, IChallengeAppService
{
    private readonly IRepository<StudyChallenge, Guid> _challengeRepository;
    private readonly IRepository<ChallengeParticipant> _participantRepository;
    private readonly IRepository<UserReputation, Guid> _reputationRepository;
    private readonly IIdentityUserRepository _identityUserRepository;

    public ChallengeAppService(
        IRepository<StudyChallenge, Guid> challengeRepository,
        IRepository<ChallengeParticipant> participantRepository,
        IRepository<UserReputation, Guid> reputationRepository,
        IIdentityUserRepository identityUserRepository)
    {
        _challengeRepository = challengeRepository;
        _participantRepository = participantRepository;
        _reputationRepository = reputationRepository;
        _identityUserRepository = identityUserRepository;
    }

    public async Task<List<ChallengeDto>> GetListAsync()
    {
        var challenges = await _challengeRepository.GetListAsync();
        return await MapToDtosAsync(challenges.OrderByDescending(c => c.CreationTime).ToList());
    }

    public async Task<ChallengeDto> GetAsync(Guid id)
    {
        var challenge = await _challengeRepository.GetAsync(id);
        var dtos = await MapToDtosAsync(new List<StudyChallenge> { challenge });
        return dtos[0];
    }

    public async Task<List<ChallengeLeaderboardEntryDto>> GetLeaderboardAsync(Guid id)
    {
        var participants = await _participantRepository.GetListAsync(p => p.ChallengeId == id);
        var ordered = participants.OrderByDescending(p => p.Score).ToList();

        var userIds = ordered.Select(p => p.UserId).ToList();
        var users = userIds.Any()
            ? await _identityUserRepository.GetListByIdsAsync(userIds)
            : new List<IdentityUser>();
        var userMap = users.ToDictionary(u => u.Id, u => u.UserName ?? string.Empty);

        return ordered
            .Select((participant, index) => new ChallengeLeaderboardEntryDto
            {
                UserId = participant.UserId,
                UserName = userMap.GetValueOrDefault(participant.UserId, "Unknown"),
                Score = participant.Score,
                Rank = index + 1
            })
            .ToList();
    }

    [Authorize(MusharakaPermissions.Challenges.Join)]
    public async Task JoinAsync(Guid id)
    {
        if (!CurrentUser.IsAuthenticated)
        {
            throw new AbpAuthorizationException();
        }

        var userId = CurrentUser.GetId();
        if (await _participantRepository.AnyAsync(p => p.ChallengeId == id && p.UserId == userId))
        {
            return;
        }

        var reputation = await _reputationRepository.FindAsync(r => r.UserId == userId);
        var score = reputation?.Score ?? 0;

        await _participantRepository.InsertAsync(
            new ChallengeParticipant(id, userId, score, Clock.Now),
            autoSave: true);
    }

    private async Task<List<ChallengeDto>> MapToDtosAsync(List<StudyChallenge> challenges)
    {
        var challengeIds = challenges.Select(c => c.Id).ToList();
        var participants = challengeIds.Any()
            ? await _participantRepository.GetListAsync(p => challengeIds.Contains(p.ChallengeId))
            : new List<ChallengeParticipant>();

        var currentUserId = CurrentUser.Id;

        return challenges.Select(challenge =>
        {
            var challengeParticipants = participants.Where(p => p.ChallengeId == challenge.Id).ToList();
            var myParticipation = currentUserId.HasValue
                ? challengeParticipants.FirstOrDefault(p => p.UserId == currentUserId.Value)
                : null;

            var isEnded = challenge.EndDate < Clock.Now;
            var myScore = myParticipation?.Score;

            return new ChallengeDto
            {
                Id = challenge.Id,
                Title = challenge.Title,
                Description = challenge.Description,
                StartDate = challenge.StartDate,
                EndDate = challenge.EndDate,
                TargetScore = challenge.TargetScore,
                IsActive = challenge.IsActive && !isEnded,
                IsEnded = isEnded,
                IsTargetReached = myScore.HasValue && myScore.Value >= challenge.TargetScore,
                ParticipantCount = challengeParticipants.Count,
                IsJoined = myParticipation != null,
                MyScore = myScore,
                CreationTime = challenge.CreationTime,
                CreatorId = challenge.CreatorId
            };
        }).ToList();
    }
}
