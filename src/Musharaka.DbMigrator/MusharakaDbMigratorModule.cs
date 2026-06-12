using Musharaka.EntityFrameworkCore;
using Volo.Abp.Autofac;
using Volo.Abp.Modularity;

namespace Musharaka.DbMigrator;

[DependsOn(
    typeof(AbpAutofacModule),
    typeof(MusharakaEntityFrameworkCoreModule),
    typeof(MusharakaApplicationContractsModule)
)]
public class MusharakaDbMigratorModule : AbpModule
{
}
