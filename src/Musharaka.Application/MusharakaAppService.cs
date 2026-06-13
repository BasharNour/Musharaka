using System;
using System.Threading.Tasks;
using Musharaka.Localization;
using Musharaka.Permissions;
using Volo.Abp.Application.Services;
using Volo.Abp.Authorization;
using Volo.Abp.Authorization.Permissions;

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

        var permissionChecker = LazyServiceProvider.LazyGetRequiredService<IPermissionChecker>();
        if (await permissionChecker.IsGrantedAsync(MusharakaPermissions.Dashboard.Default))
        {
            return;
        }

        throw new AbpAuthorizationException();
    }

    protected async Task EnsureQuestionOwnerOrAdminAsync(Guid? questionCreatorId)
    {
        await EnsureCreatorOrAdminAsync(questionCreatorId);
    }
}
