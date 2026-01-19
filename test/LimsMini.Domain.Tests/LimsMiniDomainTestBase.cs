using Volo.Abp.Modularity;

namespace LimsMini;

/* Inherit from this class for your domain layer tests. */
public abstract class LimsMiniDomainTestBase<TStartupModule> : LimsMiniTestBase<TStartupModule>
    where TStartupModule : IAbpModule
{

}
