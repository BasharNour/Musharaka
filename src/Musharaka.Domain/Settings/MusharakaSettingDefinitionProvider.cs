using Volo.Abp.Settings;

namespace Musharaka.Settings;

public class MusharakaSettingDefinitionProvider : SettingDefinitionProvider
{
    public override void Define(ISettingDefinitionContext context)
    {
        //Define your own settings here. Example:
        //context.Add(new SettingDefinition(MusharakaSettings.MySetting1));
    }
}
