using System;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using LimsMini.Data;
using Volo.Abp.DependencyInjection;

namespace LimsMini.EntityFrameworkCore;

public class EntityFrameworkCoreLimsMiniDbSchemaMigrator
    : ILimsMiniDbSchemaMigrator, ITransientDependency
{
    private readonly IServiceProvider _serviceProvider;

    public EntityFrameworkCoreLimsMiniDbSchemaMigrator(
        IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public async Task MigrateAsync()
    {
        /* We intentionally resolve the LimsMiniDbContext
         * from IServiceProvider (instead of directly injecting it)
         * to properly get the connection string of the current tenant in the
         * current scope.
         */

        await _serviceProvider
            .GetRequiredService<LimsMiniDbContext>()
            .Database
            .MigrateAsync();
    }
}
