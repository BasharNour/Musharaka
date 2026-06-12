using Volo.Abp.Modularity;

namespace Musharaka;

/* Inherit from this class for your domain layer tests. */
public abstract class MusharakaDomainTestBase<TStartupModule> : MusharakaTestBase<TStartupModule>
    where TStartupModule : IAbpModule
{

}
