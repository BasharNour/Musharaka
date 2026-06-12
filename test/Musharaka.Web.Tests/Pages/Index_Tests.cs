using System.Threading.Tasks;
using Shouldly;
using Xunit;

namespace Musharaka.Pages;

[Collection(MusharakaTestConsts.CollectionDefinitionName)]
public class Index_Tests : MusharakaWebTestBase
{
    [Fact]
    public async Task Welcome_Page()
    {
        var response = await GetResponseAsStringAsync("/");
        response.ShouldNotBeNull();
    }
}
