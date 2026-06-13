using Volo.Abp.Ui.Branding;
using Volo.Abp.DependencyInjection;
using Microsoft.Extensions.Localization;
using Musharaka.Localization;

namespace Musharaka.Web;

[Dependency(ReplaceServices = true)]
public class MusharakaBrandingProvider : DefaultBrandingProvider
{
    private IStringLocalizer<MusharakaResource> _localizer;

    public MusharakaBrandingProvider(IStringLocalizer<MusharakaResource> localizer)
    {
        _localizer = localizer;
    }

    public override string AppName => _localizer["AppName"];
}
