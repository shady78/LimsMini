using LimsMini.Localization;
using Volo.Abp.AspNetCore.Mvc;

namespace LimsMini.Controllers;

/* Inherit your controllers from this class.
 */
public abstract class LimsMiniController : AbpControllerBase
{
    protected LimsMiniController()
    {
        LocalizationResource = typeof(LimsMiniResource);
    }
}
