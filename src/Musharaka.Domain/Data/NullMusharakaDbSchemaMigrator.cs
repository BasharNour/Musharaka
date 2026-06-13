using System.Threading.Tasks;
using Volo.Abp.DependencyInjection;

namespace Musharaka.Data;

/* This is used if database provider does't define
 * IMusharakaDbSchemaMigrator implementation.
 */
public class NullMusharakaDbSchemaMigrator : IMusharakaDbSchemaMigrator, ITransientDependency
{
    public Task MigrateAsync()
    {
        return Task.CompletedTask;
    }
}
