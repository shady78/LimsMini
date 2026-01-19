using System.Threading.Tasks;
using Volo.Abp.DependencyInjection;

namespace LimsMini.Data;

/* This is used if database provider does't define
 * ILimsMiniDbSchemaMigrator implementation.
 */
public class NullLimsMiniDbSchemaMigrator : ILimsMiniDbSchemaMigrator, ITransientDependency
{
    public Task MigrateAsync()
    {
        return Task.CompletedTask;
    }
}
