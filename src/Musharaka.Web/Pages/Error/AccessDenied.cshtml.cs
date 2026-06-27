using Microsoft.AspNetCore.Authorization;

namespace Musharaka.Web.Pages.Error;

[AllowAnonymous]
public class AccessDeniedModel : MusharakaPageModel
{
    public void OnGet()
    {
    }
}
