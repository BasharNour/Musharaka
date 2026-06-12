using Volo.Abp.Modularity;

namespace Musharaka;

[DependsOn(
    typeof(MusharakaApplicationModule),
    typeof(MusharakaDomainTestModule)
)]
public class MusharakaApplicationTestModule : AbpModule
{

}
