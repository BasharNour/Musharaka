using System;
using Volo.Abp.Domain.Entities;

namespace Musharaka.Communities;

public class StudyCommunityMember : Entity
{
    public Guid CommunityId { get; set; }

    public Guid UserId { get; set; }

    public DateTime JoinedAt { get; set; }

    public bool IsOwner { get; set; }

    protected StudyCommunityMember()
    {
    }

    public StudyCommunityMember(Guid communityId, Guid userId, DateTime joinedAt, bool isOwner = false)
    {
        CommunityId = communityId;
        UserId = userId;
        JoinedAt = joinedAt;
        IsOwner = isOwner;
    }

    public override object[] GetKeys()
    {
        return new object[] { CommunityId, UserId };
    }
}
