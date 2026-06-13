using System;
using System.Collections.Generic;
using System.Linq;
using Musharaka.Answers;
using Volo.Abp.Domain.Entities.Auditing;

namespace Musharaka.Questions;

public class Question : AuditedAggregateRoot<Guid>
{
    public string Title { get; set; }

    public string Body { get; set; }

    public Guid CourseId { get; set; }

    public QuestionStatus Status { get; set; }

    public int ViewCount { get; set; }

    public ICollection<QuestionTag> Tags { get; private set; }

    public ICollection<Answer> Answers { get; private set; }

    protected Question()
    {
        Tags = new List<QuestionTag>();
        Answers = new List<Answer>();
    }

    public Question(Guid id) : this()
    {
        Id = id;
    }

    public void SetTags(IEnumerable<Guid> tagIds)
    {
        Tags.Clear();
        foreach (var tagId in tagIds)
        {
            Tags.Add(new QuestionTag(Id, tagId));
        }
    }
}
