using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Musharaka.Permissions;
using Volo.Abp.Application.Services;
using Volo.Abp.Authorization;
using Volo.Abp.Users;

namespace Musharaka.Reputation;

[Authorize(MusharakaPermissions.Reputation.Default)]
public class ReputationAppService : MusharakaAppService, IReputationAppService
{
    private readonly ReputationManager _reputationManager;

    public ReputationAppService(ReputationManager reputationManager)
    {
        _reputationManager = reputationManager;
    }

    public async Task<ReputationDto> GetMyReputationAsync()
    {
        if (!CurrentUser.IsAuthenticated)
        {
            throw new AbpAuthorizationException();
        }

        return await _reputationManager.GetReputationAsync(CurrentUser.GetId());
    }

    public async Task<ReputationDto> GetUserReputationAsync(Guid userId)
    {
        return await _reputationManager.GetReputationAsync(userId);
    }
}
