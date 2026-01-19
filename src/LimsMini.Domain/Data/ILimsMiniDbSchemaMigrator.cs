using System.Threading.Tasks;

namespace LimsMini.Data;

public interface ILimsMiniDbSchemaMigrator
{
    Task MigrateAsync();
}
