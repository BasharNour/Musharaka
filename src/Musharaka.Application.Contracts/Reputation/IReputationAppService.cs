using System;
using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace Musharaka.Reputation;

public interface IReputationAppService : IApplicationService
{
    Task<ReputationDto> GetMyReputationAsync();

    Task<ReputationDto> GetUserReputationAsync(Guid userId);
}
