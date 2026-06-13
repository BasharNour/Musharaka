using System;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Musharaka.Data;
using Volo.Abp.DependencyInjection;

namespace Musharaka.EntityFrameworkCore;

public class EntityFrameworkCoreMusharakaDbSchemaMigrator
    : IMusharakaDbSchemaMigrator, ITransientDependency
{
    private readonly IServiceProvider _serviceProvider;

    public EntityFrameworkCoreMusharakaDbSchemaMigrator(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public async Task MigrateAsync()
    {
        /* We intentionally resolving the MusharakaDbContext
         * from IServiceProvider (instead of directly injecting it)
         * to properly get the connection string of the current tenant in the
         * current scope.
         */

        await _serviceProvider
            .GetRequiredService<MusharakaDbContext>()
            .Database
            .MigrateAsync();
    }
}
