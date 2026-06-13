using System;
using Volo.Abp.Domain.Entities;

namespace Musharaka.Questions;

public class QuestionTag : Entity
{
    public Guid QuestionId { get; set; }

    public Guid TagId { get; set; }

    protected QuestionTag() { }

    public QuestionTag(Guid questionId, Guid tagId)
    {
        QuestionId = questionId;
        TagId = tagId;
    }

    public override object[] GetKeys() => new object[] { QuestionId, TagId };
}
