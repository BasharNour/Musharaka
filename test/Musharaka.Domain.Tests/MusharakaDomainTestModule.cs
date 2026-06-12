using Volo.Abp.Modularity;

namespace Musharaka;

[DependsOn(
    typeof(MusharakaDomainModule),
    typeof(MusharakaTestBaseModule)
)]
public class MusharakaDomainTestModule : AbpModule
{

}
