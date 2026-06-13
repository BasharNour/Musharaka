using Musharaka.Localization;
using Volo.Abp.AspNetCore.Mvc.UI.RazorPages;

namespace Musharaka.Web.Pages;

public abstract class MusharakaPageModel : AbpPageModel
{
    protected MusharakaPageModel()
    {
        LocalizationResourceType = typeof(MusharakaResource);
    }
}
