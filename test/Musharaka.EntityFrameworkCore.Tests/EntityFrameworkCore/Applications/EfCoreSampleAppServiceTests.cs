using Musharaka.Samples;
using Xunit;

namespace Musharaka.EntityFrameworkCore.Applications;

[Collection(MusharakaTestConsts.CollectionDefinitionName)]
public class EfCoreSampleAppServiceTests : SampleAppServiceTests<MusharakaEntityFrameworkCoreTestModule>
{

}
