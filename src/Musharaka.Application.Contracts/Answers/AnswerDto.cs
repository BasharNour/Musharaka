using System;
using Volo.Abp.Application.Dtos;

namespace Musharaka.Answers;

public class AnswerDto : AuditedEntityDto<Guid>
{
    public Guid QuestionId { get; set; }

    public string Body { get; set; }

    public bool IsAccepted { get; set; }

    public string AuthorName { get; set; }

    public bool CanEdit { get; set; }

    public bool CanDelete { get; set; }

    public bool CanAccept { get; set; }
}
