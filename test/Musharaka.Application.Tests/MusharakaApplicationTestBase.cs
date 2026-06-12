using Volo.Abp.Modularity;

namespace Musharaka;

public abstract class MusharakaApplicationTestBase<TStartupModule> : MusharakaTestBase<TStartupModule>
    where TStartupModule : IAbpModule
{

}
