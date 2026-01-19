using Microsoft.Extensions.Localization;
using LimsMini.Localization;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Ui.Branding;

namespace LimsMini;

[Dependency(ReplaceServices = true)]
public class LimsMiniBrandingProvider : DefaultBrandingProvider
{
    private IStringLocalizer<LimsMiniResource> _localizer;

    public LimsMiniBrandingProvider(IStringLocalizer<LimsMiniResource> localizer)
    {
        _localizer = localizer;
    }

    public override string AppName => _localizer["AppName"];
}
