using System;
using Volo.Abp.Domain.Entities.Auditing;

namespace Musharaka.Votes;

public class Vote : AuditedAggregateRoot<Guid>
{
    public Guid? QuestionId { get; set; }

    public Guid? AnswerId { get; set; }

    public Guid UserId { get; set; }

    public VoteTargetType TargetType { get; set; }

    public VoteValue Value { get; set; }
}
