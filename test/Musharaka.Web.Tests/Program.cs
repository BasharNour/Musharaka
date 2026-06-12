using Microsoft.AspNetCore.Builder;
using Musharaka;
using Volo.Abp.AspNetCore.TestBase;

var builder = WebApplication.CreateBuilder();
builder.Environment.ContentRootPath = GetWebProjectContentRootPathHelper.Get("Musharaka.Web.csproj"); 
await builder.RunAbpModuleAsync<MusharakaWebTestModule>(applicationName: "Musharaka.Web");

public partial class Program
{
}
