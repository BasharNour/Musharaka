using System;
using Volo.Abp.Domain.Entities.Auditing;

namespace Musharaka.Reputation;

public class UserBadge : AuditedAggregateRoot<Guid>
{
    public Guid UserId { get; set; }

    public BadgeType BadgeType { get; set; }

    public DateTime AwardedAt { get; set; }

    protected UserBadge()
    {
    }

    public UserBadge(Guid id)
    {
        Id = id;
    }
}
