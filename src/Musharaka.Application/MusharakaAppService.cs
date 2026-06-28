using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Musharaka.Admin;
using Musharaka.Localization;
using Musharaka.Permissions;
using Volo.Abp.Application.Services;
using Volo.Abp.Authorization;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.Identity;

namespace Musharaka;

/* Inherit your application services from this class.
 */
public abstract class MusharakaAppService : ApplicationService
{
    protected MusharakaAppService()
    {
        LocalizationResource = typeof(MusharakaResource);
    }

    protected async Task EnsureCreatorOrAdminAsync(Guid? creatorId)
    {
        if (creatorId.HasValue && creatorId.Value == CurrentUser.Id)
        {
            return;
        }

        if (await IsPlatformAdminAsync())
        {
            return;
        }

        throw new AbpAuthorizationException();
    }

    protected async Task EnsureQuestionOwnerOrAdminAsync(Guid? questionCreatorId)
    {
        await EnsureCreatorOrAdminAsync(questionCreatorId);
    }

    protected Task<bool> IsPlatformAdminAsync()
    {
        return LazyServiceProvider.LazyGetRequiredService<AdminUserChecker>().HasDashboardPermissionAsync();
    }

    protected async Task<Dictionary<Guid, string>> BuildUserNameMapAsync(IEnumerable<Guid?> creatorIds)
    {
        var ids = creatorIds
            .Where(id => id.HasValue)
            .Select(id => id!.Value)
            .Distinct()
            .ToList();

        return await BuildUserNameMapAsync(ids);
    }

    protected async Task<Dictionary<Guid, string>> BuildUserNameMapAsync(IEnumerable<Guid> userIds)
    {
        var ids = userIds.Distinct().ToList();
        if (!ids.Any())
        {
            return new Dictionary<Guid, string>();
        }

        var identityUserRepository = LazyServiceProvider.LazyGetRequiredService<IIdentityUserRepository>();
        var users = await identityUserRepository.GetListByIdsAsync(ids);
        return users.ToDictionary(u => u.Id, u => u.UserName ?? string.Empty);
    }
}
