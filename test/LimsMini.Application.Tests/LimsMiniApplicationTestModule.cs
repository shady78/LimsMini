using Volo.Abp.Modularity;

namespace LimsMini;

[DependsOn(
    typeof(LimsMiniApplicationModule),
    typeof(LimsMiniDomainTestModule)
)]
public class LimsMiniApplicationTestModule : AbpModule
{

}
