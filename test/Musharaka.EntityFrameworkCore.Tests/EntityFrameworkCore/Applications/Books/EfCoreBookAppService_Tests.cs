using Musharaka.Books;
using Xunit;

namespace Musharaka.EntityFrameworkCore.Applications.Books;

[Collection(MusharakaTestConsts.CollectionDefinitionName)]
public class EfCoreBookAppService_Tests : BookAppService_Tests<MusharakaEntityFrameworkCoreTestModule>
{

}