using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Musharaka.Permissions;
using Musharaka.Reputation;
using Volo.Abp;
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

    [Authorize(MusharakaPermissions.Challenges.Create)]
    public async Task<ChallengeDto> CreateAsync(CreateUpdateChallengeDto input)
    {
        ValidateChallengeDates(input);

        var challenge = new StudyChallenge(
            GuidGenerator.Create(),
            input.Title.Trim(),
            input.Description?.Trim() ?? string.Empty,
            input.StartDate,
            input.EndDate,
            input.TargetScore,
            input.IsActive);

        await _challengeRepository.InsertAsync(challenge, autoSave: true);
        var dtos = await MapToDtosAsync(new List<StudyChallenge> { challenge });
        return dtos[0];
    }

    [Authorize(MusharakaPermissions.Challenges.Edit)]
    public async Task<ChallengeDto> UpdateAsync(Guid id, CreateUpdateChallengeDto input)
    {
        ValidateChallengeDates(input);

        var challenge = await _challengeRepository.GetAsync(id);
        challenge.Title = input.Title.Trim();
        challenge.Description = input.Description?.Trim() ?? string.Empty;
        challenge.StartDate = input.StartDate;
        challenge.EndDate = input.EndDate;
        challenge.TargetScore = input.TargetScore;
        challenge.IsActive = input.IsActive;

        await _challengeRepository.UpdateAsync(challenge, autoSave: true);
        var dtos = await MapToDtosAsync(new List<StudyChallenge> { challenge });
        return dtos[0];
    }

    [Authorize(MusharakaPermissions.Challenges.Delete)]
    public async Task DeleteAsync(Guid id)
    {
        await _challengeRepository.GetAsync(id);
        await _participantRepository.DeleteAsync(p => p.ChallengeId == id);
        await _challengeRepository.DeleteAsync(id);
    }

    [Authorize(MusharakaPermissions.Challenges.Join)]
    public async Task JoinAsync(Guid id)
    {
        if (!CurrentUser.IsAuthenticated)
        {
            throw new AbpAuthorizationException();
        }

        await _challengeRepository.GetAsync(id);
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

    [Authorize(MusharakaPermissions.Challenges.Join)]
    public async Task LeaveAsync(Guid id)
    {
        if (!CurrentUser.IsAuthenticated)
        {
            throw new AbpAuthorizationException();
        }

        await _challengeRepository.GetAsync(id);
        var userId = CurrentUser.GetId();
        var participant = await _participantRepository.FindAsync(p => p.ChallengeId == id && p.UserId == userId);
        if (participant == null)
        {
            return;
        }

        await _participantRepository.DeleteAsync(participant, autoSave: true);
    }

    private static void ValidateChallengeDates(CreateUpdateChallengeDto input)
    {
        if (input.EndDate <= input.StartDate)
        {
            throw new UserFriendlyException("End date must be after start date.");
        }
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
            var currentScore = myScore ?? 0;
            var isJoined = myParticipation != null;
            var isCompleted = currentScore >= challenge.TargetScore;
            var isActive = challenge.IsActive && !isEnded;

            return new ChallengeDto
            {
                Id = challenge.Id,
                Title = challenge.Title,
                Description = challenge.Description,
                StartDate = challenge.StartDate,
                EndDate = challenge.EndDate,
                TargetScore = challenge.TargetScore,
                IsActive = isActive,
                IsEnded = isEnded,
                IsTargetReached = isCompleted,
                IsCompleted = isCompleted,
                ParticipantCount = challengeParticipants.Count,
                ParticipantsCount = challengeParticipants.Count,
                IsJoined = isJoined,
                CanJoin = !isJoined && isActive,
                CanLeave = isJoined && !isCompleted,
                MyScore = myScore,
                CurrentScore = currentScore,
                CreationTime = challenge.CreationTime,
                CreatorId = challenge.CreatorId
            };
        }).ToList();
    }
}
