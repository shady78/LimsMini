using LimsMini.EntityFrameworkCore;
using Volo.Abp.Autofac;
using Volo.Abp.Modularity;

namespace LimsMini.DbMigrator;

[DependsOn(
    typeof(AbpAutofacModule),
    typeof(LimsMiniEntityFrameworkCoreModule),
    typeof(LimsMiniApplicationContractsModule)
    )]
public class LimsMiniDbMigratorModule : AbpModule
{
}
