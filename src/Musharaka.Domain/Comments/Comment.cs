using System;
using Volo.Abp.Domain.Entities.Auditing;

namespace Musharaka.Comments;

public class Comment : AuditedAggregateRoot<Guid>
{
    public string Body { get; set; }

    public Guid? QuestionId { get; set; }

    public Guid? AnswerId { get; set; }
}
