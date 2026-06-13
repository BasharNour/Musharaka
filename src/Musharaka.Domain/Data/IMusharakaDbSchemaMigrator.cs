using System.Threading.Tasks;

namespace Musharaka.Data;

public interface IMusharakaDbSchemaMigrator
{
    Task MigrateAsync();
}
