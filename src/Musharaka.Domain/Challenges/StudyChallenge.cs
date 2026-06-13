using System;
using System.Collections.Generic;
using Volo.Abp.Domain.Entities.Auditing;

namespace Musharaka.Challenges;

public class StudyChallenge : AuditedAggregateRoot<Guid>
{
    public string Title { get; set; }

    public string Description { get; set; }

    public DateTime StartDate { get; set; }

    public DateTime EndDate { get; set; }

    public int TargetScore { get; set; }

    public bool IsActive { get; set; } = true;

    public ICollection<ChallengeParticipant> Participants { get; set; } = new List<ChallengeParticipant>();

    protected StudyChallenge()
    {
    }

    public StudyChallenge(
        Guid id,
        string title,
        string description,
        DateTime startDate,
        DateTime endDate,
        int targetScore,
        bool isActive = true)
        : base(id)
    {
        Title = title;
        Description = description;
        StartDate = startDate;
        EndDate = endDate;
        TargetScore = targetScore;
        IsActive = isActive;
    }
}
