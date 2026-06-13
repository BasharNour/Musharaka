using System;
using Volo.Abp.Application.Dtos;

namespace Musharaka.Votes;

public class VoteDto : AuditedEntityDto<Guid>
{
    public Guid? QuestionId { get; set; }

    public Guid? AnswerId { get; set; }

    public Guid UserId { get; set; }

    public VoteTargetType TargetType { get; set; }

    public VoteValue Value { get; set; }
}
