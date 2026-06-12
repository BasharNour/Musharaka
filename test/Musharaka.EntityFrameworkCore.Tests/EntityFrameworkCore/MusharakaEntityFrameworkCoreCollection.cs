using Xunit;

namespace Musharaka.EntityFrameworkCore;

[CollectionDefinition(MusharakaTestConsts.CollectionDefinitionName)]
public class MusharakaEntityFrameworkCoreCollection : ICollectionFixture<MusharakaEntityFrameworkCoreFixture>
{

}
