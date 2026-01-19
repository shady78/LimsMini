using Volo.Abp.Settings;

namespace LimsMini.Settings;

public class LimsMiniSettingDefinitionProvider : SettingDefinitionProvider
{
    public override void Define(ISettingDefinitionContext context)
    {
        //Define your own settings here. Example:
        //context.Add(new SettingDefinition(LimsMiniSettings.MySetting1));
    }
}
