using System;
using Volo.Abp.Domain.Entities.Auditing;

namespace Musharaka.Communities;

public class StudyCommunityJoinRequest : AuditedAggregateRoot<Guid>
{
    public Guid CommunityId { get; set; }

    public Guid UserId { get; set; }

    public CommunityJoinRequestStatus Status { get; set; }

    public DateTime RequestedAt { get; set; }

    public DateTime? ReviewedAt { get; set; }

    public Guid? ReviewedByUserId { get; set; }

    protected StudyCommunityJoinRequest()
    {
    }

    public StudyCommunityJoinRequest(Guid id, Guid communityId, Guid userId, DateTime requestedAt)
        : base(id)
    {
        CommunityId = communityId;
        UserId = userId;
        Status = CommunityJoinRequestStatus.Pending;
        RequestedAt = requestedAt;
    }

    public void MarkPending(DateTime requestedAt)
    {
        Status = CommunityJoinRequestStatus.Pending;
        RequestedAt = requestedAt;
        ReviewedAt = null;
        ReviewedByUserId = null;
    }

    public void Approve(DateTime reviewedAt, Guid reviewedByUserId)
    {
        Status = CommunityJoinRequestStatus.Approved;
        ReviewedAt = reviewedAt;
        ReviewedByUserId = reviewedByUserId;
    }

    public void Decline(DateTime reviewedAt, Guid reviewedByUserId)
    {
        Status = CommunityJoinRequestStatus.Declined;
        ReviewedAt = reviewedAt;
        ReviewedByUserId = reviewedByUserId;
    }
}
