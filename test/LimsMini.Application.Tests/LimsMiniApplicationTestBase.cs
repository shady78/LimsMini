using Volo.Abp.Modularity;

namespace LimsMini;

public abstract class LimsMiniApplicationTestBase<TStartupModule> : LimsMiniTestBase<TStartupModule>
    where TStartupModule : IAbpModule
{

}
