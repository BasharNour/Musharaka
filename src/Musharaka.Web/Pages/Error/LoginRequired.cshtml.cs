using Microsoft.AspNetCore.Authorization;

namespace Musharaka.Web.Pages.Error;

[AllowAnonymous]
public class LoginRequiredModel : MusharakaPageModel
{
    public string? ReturnUrl { get; private set; }

    public void OnGet(string? returnUrl = null)
    {
        ReturnUrl = string.IsNullOrWhiteSpace(returnUrl) ? "/" : returnUrl;
    }
}
