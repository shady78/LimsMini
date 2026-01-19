using Volo.Abp.Modularity;

namespace LimsMini;

[DependsOn(
    typeof(LimsMiniDomainModule),
    typeof(LimsMiniTestBaseModule)
)]
public class LimsMiniDomainTestModule : AbpModule
{

}
