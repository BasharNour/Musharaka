using System;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Musharaka.Security;
using MusharakaProfile = Musharaka.Profile;
using Volo.Abp;
using Volo.Abp.Account;
using Volo.Abp.Identity.Settings;
using Volo.Abp.Settings;
using Volo.Abp.Validation;

namespace Musharaka.Web.Pages.Profile;

public class IndexModel : MusharakaPageModel
{
    private readonly MusharakaProfile.IProfileAppService _profileAppService;
    private readonly IProfileAppService _accountProfileAppService;
    private readonly ISettingProvider _settingProvider;

    public IndexModel(
        MusharakaProfile.IProfileAppService profileAppService,
        IProfileAppService accountProfileAppService,
        ISettingProvider settingProvider)
    {
        _profileAppService = profileAppService;
        _accountProfileAppService = accountProfileAppService;
        _settingProvider = settingProvider;
    }

    public MusharakaProfile.ProfileDto Profile { get; set; } = null!;

    [BindProperty(SupportsGet = true)]
    public string Tab { get; set; } = "overview";

    [BindProperty]
    public UpdateProfileDto AccountInput { get; set; } = new();

    [BindProperty]
    public ChangePasswordInput PasswordInput { get; set; } = new();

    [BindProperty]
    [Display(Name = "ConfirmPassword")]
    public string? ConfirmPassword { get; set; }

    public bool CanUpdateUserName { get; set; }

    public async Task OnGetAsync()
    {
        await LoadProfileAsync();
        Tab = NormalizeTab(Tab, Profile.IsAdmin);
        SyncAccountInputFromProfile();
    }

    public async Task<IActionResult> OnPostUpdateAccountAsync()
    {
        await LoadProfileAsync();
        Tab = NormalizeTab("account", Profile.IsAdmin);

        try
        {
            AccountInput.Email = Profile.Email ?? string.Empty;
            await _accountProfileAppService.UpdateAsync(AccountInput);
            Alerts.Success(L["AccountSettingsSaved"].Value);
            await LoadProfileAsync();
            SyncAccountInputFromProfile();
        }
        catch (AbpValidationException ex)
        {
            Alerts.Danger(ex.Message);
            await LoadProfileAsync();
        }
        catch (BusinessException ex)
        {
            Alerts.Danger(ex.Message);
            await LoadProfileAsync();
        }

        return Page();
    }

    public async Task<IActionResult> OnPostChangePasswordAsync()
    {
        await LoadProfileAsync();
        Tab = NormalizeTab("security", Profile.IsAdmin);

        if (string.IsNullOrWhiteSpace(PasswordInput.NewPassword) ||
            PasswordInput.NewPassword != ConfirmPassword)
        {
            Alerts.Danger(L["PasswordConfirmationMismatch"].Value);
            await LoadProfileAsync();
            return Page();
        }

        var passwordValidation = MusharakaPasswordPolicy.Validate(PasswordInput.NewPassword);
        if (!passwordValidation.IsValid)
        {
            Alerts.Danger(L[passwordValidation.ErrorKeys[0]].Value);
            await LoadProfileAsync();
            return Page();
        }

        try
        {
            await _accountProfileAppService.ChangePasswordAsync(PasswordInput);
            PasswordInput = new ChangePasswordInput();
            ConfirmPassword = null;
            Alerts.Success(L["PasswordChangedSuccessfully"].Value);
        }
        catch (AbpValidationException ex)
        {
            Alerts.Danger(ex.Message);
        }
        catch (BusinessException ex)
        {
            Alerts.Danger(ex.Message);
        }

        await LoadProfileAsync();
        return Page();
    }

    private async Task LoadProfileAsync()
    {
        Profile = await _profileAppService.GetMyProfileAsync();

        CanUpdateUserName = await _settingProvider.IsTrueAsync(IdentitySettingNames.User.IsUserNameUpdateEnabled);
    }

    private static string NormalizeTab(string tab, bool isAdmin)
    {
        tab = string.IsNullOrWhiteSpace(tab) ? (isAdmin ? "account" : "overview") : tab.ToLowerInvariant();

        if (isAdmin)
        {
            return tab is "account" or "security" ? tab : "account";
        }

        return tab is "overview" or "badges" or "account" or "security" ? tab : "overview";
    }

    private void SyncAccountInputFromProfile()
    {
        AccountInput = new UpdateProfileDto
        {
            UserName = Profile.UserName,
            Email = Profile.Email ?? string.Empty,
            Name = Profile.Name,
            Surname = Profile.Surname,
            PhoneNumber = Profile.PhoneNumber,
            ConcurrencyStamp = Profile.ConcurrencyStamp
        };
    }
}
