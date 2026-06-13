using System;
using Volo.Abp.Domain.Entities.Auditing;

namespace Musharaka.Reputation;

public class UserReputation : AuditedAggregateRoot<Guid>
{
    public Guid UserId { get; set; }

    public int Score { get; set; }

    protected UserReputation()
    {
    }

    public UserReputation(Guid id)
    {
        Id = id;
    }
}
