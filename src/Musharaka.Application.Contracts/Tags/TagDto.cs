using System;
using Volo.Abp.Application.Dtos;

namespace Musharaka.Tags;

public class TagDto : AuditedEntityDto<Guid>
{
    public string Name { get; set; }

    public string Slug { get; set; }

    public string Description { get; set; }
}
