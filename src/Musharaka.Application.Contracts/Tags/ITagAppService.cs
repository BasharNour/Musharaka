using System;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace Musharaka.Tags;

public interface ITagAppService :
    ICrudAppService<
        TagDto,
        Guid,
        TagListFilterDto,
        CreateUpdateTagDto>
{

}
