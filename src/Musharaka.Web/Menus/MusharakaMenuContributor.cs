using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Musharaka.Data;
using Musharaka.Localization;
using Musharaka.MultiTenancy;
using Musharaka.Permissions;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.Identity;
using Volo.Abp.Identity.Web.Navigation;
using Volo.Abp.SettingManagement.Web.Navigation;
using Volo.Abp.TenantManagement.Web.Navigation;
using Volo.Abp.UI.Navigation;
using Volo.Abp.Users;

namespace Musharaka.Web.Menus;

public class MusharakaMenuContributor : IMenuContributor
{
    public async Task ConfigureMenuAsync(MenuConfigurationContext context)
    {
        if (context.Menu.Name == StandardMenus.Main)
        {
            await ConfigureMainMenuAsync(context);
        }
        else if (context.Menu.Name == StandardMenus.User)
        {
            ConfigureUserMenu(context);
        }
    }

    private static void ConfigureUserMenu(MenuConfigurationContext context)
    {
        var l = context.GetLocalizer<MusharakaResource>();

        var manageItem = context.Menu.GetMenuItemOrNull("Account.Manage");
        if (manageItem != null)
        {
            manageItem.DisplayName = l["Menu:MyAccount"];
            manageItem.Url = "/Profile";
            manageItem.Target = null;
            manageItem.RequirePermissions(MusharakaPermissions.Profile.Default);
        }

        context.Menu.TryRemoveMenuItem("Account.LinkedAccounts");
        context.Menu.TryRemoveMenuItem("Account.SecurityLogs");
        context.Menu.TryRemoveMenuItem("Account.AuthorityDelegation");
        context.Menu.TryRemoveMenuItem("Account.Sessions");
        context.Menu.TryRemoveMenuItem("Account.ExternalLogins");
    }

    private static async Task ConfigureMainMenuAsync(MenuConfigurationContext context)
    {
        var l = context.GetLocalizer<MusharakaResource>();

        context.Menu.AddItem(
            new ApplicationMenuItem(
                MusharakaMenus.Home,
                l["Menu:Home"],
                "~/",
                icon: "fa fa-home",
                order: 1
            )
        );

        context.Menu.AddItem(
            new ApplicationMenuItem(
                MusharakaMenus.Questions,
                l["Menu:Questions"],
                url: "/Questions",
                icon: "fa fa-comments",
                order: 2
            ).RequirePermissions(MusharakaPermissions.Questions.Default)
        );

        context.Menu.AddItem(
            new ApplicationMenuItem(
                MusharakaMenus.Courses,
                l["Menu:Courses"],
                url: "/Courses",
                icon: "fa fa-graduation-cap",
                order: 3
            ).RequirePermissions(MusharakaPermissions.Courses.Default)
        );

        context.Menu.AddItem(
            new ApplicationMenuItem(
                MusharakaMenus.Tags,
                l["Menu:Tags"],
                url: "/Tags",
                icon: "fa fa-tags",
                order: 4
            ).RequirePermissions(MusharakaPermissions.Tags.Default)
        );

        context.Menu.AddItem(
            new ApplicationMenuItem(
                MusharakaMenus.Communities,
                l["Menu:Communities"],
                url: "/Communities",
                icon: "fa fa-users",
                order: 5
            ).RequirePermissions(MusharakaPermissions.Communities.Default)
        );

        context.Menu.AddItem(
            new ApplicationMenuItem(
                MusharakaMenus.Challenges,
                l["Menu:Challenges"],
                url: "/Challenges",
                icon: "fa fa-trophy",
                order: 6
            ).RequirePermissions(MusharakaPermissions.Challenges.Default)
        );

        context.Menu.AddItem(
            new ApplicationMenuItem(
                MusharakaMenus.AiAssistant,
                l["Menu:AiAssistant"],
                url: "/AiAssistant",
                icon: "fa fa-robot",
                order: 7
            ).RequirePermissions(MusharakaPermissions.AiAssistant.Default)
        );

        context.Menu.AddItem(
            new ApplicationMenuItem(
                MusharakaMenus.Certificates,
                l["Menu:Certificates"],
                url: "/Certificates",
                icon: "fa fa-certificate",
                order: 8
            ).RequirePermissions(MusharakaPermissions.Certificates.Default)
        );

        if (await context.IsGrantedAsync(MusharakaPermissions.Reputation.Default))
        {
            var currentUser = context.ServiceProvider.GetRequiredService<ICurrentUser>();
            if (currentUser.IsAuthenticated && currentUser.Id.HasValue)
            {
                var userManager = context.ServiceProvider.GetRequiredService<IdentityUserManager>();
                var user = await userManager.GetByIdAsync(currentUser.Id.Value);
                if (!await userManager.IsInRoleAsync(user, StudentRoleDataSeeder.AdminRoleName))
                {
                    context.Menu.AddItem(
                        new ApplicationMenuItem(
                            MusharakaMenus.Reputation,
                            l["Menu:Reputation"],
                            url: "/Reputation",
                            icon: "fa fa-star",
                            order: 9
                        ).RequirePermissions(MusharakaPermissions.Reputation.Default)
                    );
                }
            }
        }

        context.Menu.AddItem(
            new ApplicationMenuItem(
                MusharakaMenus.Profile,
                l["Menu:MyAccount"],
                url: "/Profile",
                icon: "fa fa-user",
                order: 10
            ).RequirePermissions(MusharakaPermissions.Profile.Default)
        );

        context.Menu.AddItem(
            new ApplicationMenuItem(
                MusharakaMenus.AdminDashboard,
                l["Menu:AdminDashboard"],
                url: "/AdminDashboard",
                icon: "fa fa-chart-line",
                order: 11
            ).RequirePermissions(MusharakaPermissions.Dashboard.Default)
        );

        var administration = context.Menu.GetAdministration();
        administration.Order = 100;
        administration.SetSubItemOrder(IdentityMenuNames.GroupName, 1);

        if (MultiTenancyConsts.IsEnabled)
        {
            administration.SetSubItemOrder(TenantManagementMenuNames.GroupName, 1);
        }
        else
        {
            administration.TryRemoveMenuItem(TenantManagementMenuNames.GroupName);
        }

        administration.SetSubItemOrder(SettingManagementMenuNames.GroupName, 3);
    }
}
