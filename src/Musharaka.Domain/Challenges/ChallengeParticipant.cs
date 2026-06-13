using System;
using Volo.Abp.Domain.Entities;

namespace Musharaka.Challenges;

public class ChallengeParticipant : Entity
{
    public Guid ChallengeId { get; set; }

    public Guid UserId { get; set; }

    public int Score { get; set; }

    public DateTime JoinedAt { get; set; }

    protected ChallengeParticipant()
    {
    }

    public ChallengeParticipant(Guid challengeId, Guid userId, int score, DateTime joinedAt)
    {
        ChallengeId = challengeId;
        UserId = userId;
        Score = score;
        JoinedAt = joinedAt;
    }

    public override object[] GetKeys()
    {
        return new object[] { ChallengeId, UserId };
    }
}
