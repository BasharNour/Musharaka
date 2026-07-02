using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Musharaka.Permissions;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Domain.Repositories;

namespace Musharaka.Tags;

[Authorize(MusharakaPermissions.Tags.Default)]
public class TagAppService : MusharakaAppService, ITagAppService
{
    private readonly IRepository<Tag, Guid> _repository;

    public TagAppService(IRepository<Tag, Guid> repository)
    {
        _repository = repository;
    }

    [AllowAnonymous]
    public async Task<TagDto> GetAsync(Guid id)
    {
        var tag = await _repository.GetAsync(id);
        return ObjectMapper.Map<Tag, TagDto>(tag);
    }

    [AllowAnonymous]
    public async Task<PagedResultDto<TagDto>> GetListAsync(TagListFilterDto input)
    {
        var queryable = await _repository.GetQueryableAsync();

        if (!input.Filter.IsNullOrWhiteSpace())
        {
            queryable = queryable.Where(t =>
                t.Name.Contains(input.Filter!) ||
                t.Slug.Contains(input.Filter!) ||
                t.Description.Contains(input.Filter!));
        }

        var totalCount = await AsyncExecuter.CountAsync(queryable);

        var query = queryable
            .OrderBy(input.Sorting.IsNullOrWhiteSpace() ? "Name" : input.Sorting)
            .Skip(input.SkipCount)
            .Take(input.MaxResultCount);

        var tags = await AsyncExecuter.ToListAsync(query);

        return new PagedResultDto<TagDto>(
            totalCount,
            ObjectMapper.Map<List<Tag>, List<TagDto>>(tags)
        );
    }

    [Authorize(MusharakaPermissions.Tags.Create)]
    public async Task<TagDto> CreateAsync(CreateUpdateTagDto input)
    {
        await EnsureSlugIsUniqueAsync(input.Slug);
        var tag = ObjectMapper.Map<CreateUpdateTagDto, Tag>(input);
        await _repository.InsertAsync(tag);
        return ObjectMapper.Map<Tag, TagDto>(tag);
    }

    [Authorize(MusharakaPermissions.Tags.Edit)]
    public async Task<TagDto> UpdateAsync(Guid id, CreateUpdateTagDto input)
    {
        await EnsureSlugIsUniqueAsync(input.Slug, id);
        var tag = await _repository.GetAsync(id);
        ObjectMapper.Map(input, tag);
        await _repository.UpdateAsync(tag);
        return ObjectMapper.Map<Tag, TagDto>(tag);
    }

    [Authorize(MusharakaPermissions.Tags.Delete)]
    public async Task DeleteAsync(Guid id)
    {
        await _repository.DeleteAsync(id);
    }

    private async Task EnsureSlugIsUniqueAsync(string slug, Guid? excludeId = null)
    {
        var normalized = slug.Trim();
        var exists = await _repository.AnyAsync(t =>
            t.Slug == normalized && (excludeId == null || t.Id != excludeId.Value));

        if (exists)
        {
            throw new UserFriendlyException(L["TagSlugAlreadyExists"]);
        }
    }
}
