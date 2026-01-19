using System;
using System.Collections.Generic;
using System.Text;
using LimsMini.Localization;
using Volo.Abp.Application.Services;

namespace LimsMini;

/* Inherit your application services from this class.
 */
public abstract class LimsMiniAppService : ApplicationService
{
    protected LimsMiniAppService()
    {
        LocalizationResource = typeof(LimsMiniResource);
    }
}
