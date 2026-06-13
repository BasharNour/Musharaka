using System;
using Volo.Abp.Application.Dtos;

namespace Musharaka.Comments;

public class CommentDto : AuditedEntityDto<Guid>
{
    public string Body { get; set; }

    public Guid? QuestionId { get; set; }

    public Guid? AnswerId { get; set; }

    public string AuthorName { get; set; }

    public bool CanEdit { get; set; }

    public bool CanDelete { get; set; }
}
