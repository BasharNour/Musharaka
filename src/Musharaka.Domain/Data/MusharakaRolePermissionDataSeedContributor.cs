using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.Data;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Guids;
using Volo.Abp.Identity;
using Volo.Abp.PermissionManagement;
using Volo.Abp.Uow;

namespace Musharaka.Data;

public class MusharakaRolePermissionDataSeedContributor : IDataSeedContributor, ITransientDependency
{
    public const string StudentRoleName = StudentRoleDataSeeder.StudentRoleName;
    private const string GroupName = "Musharaka";

    private readonly IPermissionDataSeeder _permissionDataSeeder;
    private readonly IPermissionManager _permissionManager;
    private readonly IdentityRoleManager _roleManager;
    private readonly IdentityUserManager _userManager;
    private readonly IIdentityUserRepository _userRepository;
    private readonly IPermissionDefinitionManager _permissionDefinitionManager;
    private readonly IGuidGenerator _guidGenerator;

    public MusharakaRolePermissionDataSeedContributor(
        IPermissionDataSeeder permissionDataSeeder,
        IPermissionManager permissionManager,
        IdentityRoleManager roleManager,
        IdentityUserManager userManager,
        IIdentityUserRepository userRepository,
        IPermissionDefinitionManager permissionDefinitionManager,
        IGuidGenerator guidGenerator)
    {
        _permissionDataSeeder = permissionDataSeeder;
        _permissionManager = permissionManager;
        _roleManager = roleManager;
        _userManager = userManager;
        _userRepository = userRepository;
        _permissionDefinitionManager = permissionDefinitionManager;
        _guidGenerator = guidGenerator;
    }

    [UnitOfWork]
    public virtual async Task SeedAsync(DataSeedContext context)
    {
        await StudentRoleDataSeeder.EnsureStudentRoleAsync(_roleManager, _guidGenerator);

        await _permissionDataSeeder.SeedAsync(
            RolePermissionValueProvider.ProviderName,
            StudentRoleName,
            GetStudentPermissions());

        await EnsureStudentPermissionsGrantedAsync();
        await RevokeStudentAdminPermissionsAsync();

        await _permissionDataSeeder.SeedAsync(
            RolePermissionValueProvider.ProviderName,
            StudentRoleDataSeeder.AdminRoleName,
            await GetAllMusharakaPermissionsAsync());

        await EnsureAdminPermissionsGrantedAsync();
        await AssignStudentRoleToNonAdminUsersAsync();
    }

    /// <summary>
    /// Baseline Musharaka permissions for the Student role (application features only).
    /// Does not include Administration, Identity, or tenant management permissions.
    /// </summary>
    public static IReadOnlyList<string> GetStudentPermissions()
    {
        return new[]
        {
            GroupName + ".Courses",
            GroupName + ".Courses.Resources",
            GroupName + ".Tags",
            GroupName + ".Questions",
            GroupName + ".Questions.Create",
            GroupName + ".Questions.Edit",
            GroupName + ".Questions.Delete",
            GroupName + ".Answers",
            GroupName + ".Answers.Create",
            GroupName + ".Answers.Edit",
            GroupName + ".Answers.Delete",
            GroupName + ".Answers.Accept",
            GroupName + ".Votes",
            GroupName + ".Votes.Create",
            GroupName + ".Comments",
            GroupName + ".Comments.Create",
            GroupName + ".Comments.Edit",
            GroupName + ".Comments.Delete",
            GroupName + ".Reputation",
            GroupName + ".Profile",
            GroupName + ".Certificates",
            GroupName + ".Communities",
            GroupName + ".Communities.Join",
            GroupName + ".Challenges",
            GroupName + ".Challenges.Join",
            GroupName + ".AiAssistant"
        };
    }

    private async Task EnsureStudentPermissionsGrantedAsync()
    {
        foreach (var permission in GetStudentPermissions())
        {
            await _permissionManager.SetForRoleAsync(StudentRoleName, permission, true);
        }
    }

    private async Task EnsureAdminPermissionsGrantedAsync()
    {
        foreach (var permission in await GetAllMusharakaPermissionsAsync())
        {
            await _permissionManager.SetForRoleAsync(StudentRoleDataSeeder.AdminRoleName, permission, true);
        }
    }

    private async Task RevokeStudentAdminPermissionsAsync()
    {
        var adminOnlyPermissions = new[]
        {
            GroupName + ".Books",
            GroupName + ".Books.Create",
            GroupName + ".Books.Edit",
            GroupName + ".Books.Delete",
            GroupName + ".Courses.Create",
            GroupName + ".Courses.Edit",
            GroupName + ".Courses.Delete",
            GroupName + ".Courses.Resources.Create",
            GroupName + ".Courses.Resources.Edit",
            GroupName + ".Courses.Resources.Delete",
            GroupName + ".Tags.Create",
            GroupName + ".Tags.Edit",
            GroupName + ".Tags.Delete",
            GroupName + ".Dashboard",
            GroupName + ".Communities.Create",
            GroupName + ".Communities.Edit",
            GroupName + ".Communities.Manage",
            GroupName + ".Communities.Delete",
            GroupName + ".Challenges.Create",
            GroupName + ".Challenges.Edit",
            GroupName + ".Challenges.Delete",
            GroupName + ".Achievements",
            GroupName + ".Achievements.Manage",
            GroupName + ".Achievements.Create",
            GroupName + ".Achievements.Edit",
            GroupName + ".Achievements.Delete",
            GroupName + ".CertificateRules",
            GroupName + ".CertificateRules.Manage",
            GroupName + ".CertificateRules.Create",
            GroupName + ".CertificateRules.Edit",
            GroupName + ".CertificateRules.Delete"
        };

        foreach (var permission in adminOnlyPermissions)
        {
            await _permissionManager.SetForRoleAsync(StudentRoleName, permission, false);
        }
    }

    private async Task AssignStudentRoleToNonAdminUsersAsync()
    {
        var users = await _userRepository.GetListAsync(includeDetails: true);
        foreach (var user in users)
        {
            if (await _userManager.IsInRoleAsync(user, StudentRoleDataSeeder.AdminRoleName))
            {
                continue;
            }

            if (!await _userManager.IsInRoleAsync(user, StudentRoleName))
            {
                (await _userManager.AddToRoleAsync(user, StudentRoleName)).CheckErrors();
            }
        }
    }

    private async Task<IEnumerable<string>> GetAllMusharakaPermissionsAsync()
    {
        var permissions = new List<string>();

        foreach (var permission in await _permissionDefinitionManager.GetPermissionsAsync())
        {
            if (permission.Name.StartsWith(GroupName + "."))
            {
                permissions.Add(permission.Name);
            }
        }

        return permissions;
    }
}
