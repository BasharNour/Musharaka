using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace Musharaka.Dashboard;

public interface IDashboardAppService : IApplicationService
{
    Task<DashboardDto> GetAsync();
}
