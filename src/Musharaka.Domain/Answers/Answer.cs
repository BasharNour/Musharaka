using System;
using Volo.Abp.Domain.Entities.Auditing;

namespace Musharaka.Answers;

public class Answer : AuditedAggregateRoot<Guid>
{
    public Guid QuestionId { get; set; }

    public string Body { get; set; }

    public bool IsAccepted { get; set; }
}
