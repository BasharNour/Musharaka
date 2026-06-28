using System;
using System.Threading.Tasks;
using Musharaka.Data;
using Musharaka.Permissions;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Identity;
using Volo.Abp.Users;

namespace Musharaka.Admin;

public class AdminUserChecker : ITransientDependency
{
    private readonly IdentityUserManager _userManager;
    private readonly IPermissionChecker _permissionChecker;
    private readonly ICurrentUser _currentUser;

    public AdminUserChecker(
        IdentityUserManager userManager,
        IPermissionChecker permissionChecker,
        ICurrentUser currentUser)
    {
        _userManager = userManager;
        _permissionChecker = permissionChecker;
        _currentUser = currentUser;
    }

    public Task<bool> HasDashboardPermissionAsync()
    {
        return _permissionChecker.IsGrantedAsync(MusharakaPermissions.Dashboard.Default);
    }

    public async Task<bool> IsUserInAdminRoleAsync(Guid userId)
    {
        var user = await _userManager.FindByIdAsync(userId.ToString());
        if (user == null)
        {
            return false;
        }

        return await _userManager.IsInRoleAsync(user, StudentRoleDataSeeder.AdminRoleName);
    }

    public async Task<bool> IsCurrentUserInAdminRoleAsync()
    {
        if (!_currentUser.IsAuthenticated || !_currentUser.Id.HasValue)
        {
            return false;
        }

        return await IsUserInAdminRoleAsync(_currentUser.Id.Value);
    }
}
