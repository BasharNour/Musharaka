using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Volo.Abp.Guids;
using Volo.Abp.Identity;

namespace Musharaka.Data;

public static class StudentRoleDataSeeder
{
    public const string StudentRoleName = "Student";
    public const string AdminRoleName = "admin";

    public static async Task<IdentityRole> EnsureStudentRoleAsync(
        IdentityRoleManager roleManager,
        IGuidGenerator guidGenerator)
    {
        var role = await roleManager.FindByNameAsync(StudentRoleName);
        if (role == null)
        {
            role = new IdentityRole(guidGenerator.Create(), StudentRoleName)
            {
                IsDefault = true
            };
            (await roleManager.CreateAsync(role)).CheckErrors();
            return role;
        }

        if (!role.IsDefault)
        {
            role.IsDefault = true;
            (await roleManager.UpdateAsync(role)).CheckErrors();
        }

        return role;
    }
}
