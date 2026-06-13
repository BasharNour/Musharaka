using System;

namespace Musharaka.Votes;

public class VoteInputDto
{
    public Guid? QuestionId { get; set; }

    public Guid? AnswerId { get; set; }

    public VoteTargetType TargetType { get; set; }

    public VoteValue Value { get; set; }
}
