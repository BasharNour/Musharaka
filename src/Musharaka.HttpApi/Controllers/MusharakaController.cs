using Musharaka.Localization;
using Volo.Abp.AspNetCore.Mvc;

namespace Musharaka.Controllers;

/* Inherit your controllers from this class.
 */
public abstract class MusharakaController : AbpControllerBase
{
    protected MusharakaController()
    {
        LocalizationResource = typeof(MusharakaResource);
    }
}
