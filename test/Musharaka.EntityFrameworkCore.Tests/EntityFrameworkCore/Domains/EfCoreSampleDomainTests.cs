using Musharaka.Samples;
using Xunit;

namespace Musharaka.EntityFrameworkCore.Domains;

[Collection(MusharakaTestConsts.CollectionDefinitionName)]
public class EfCoreSampleDomainTests : SampleDomainTests<MusharakaEntityFrameworkCoreTestModule>
{

}
