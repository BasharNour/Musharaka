using System;
using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace Musharaka.Profile;

public interface IProfileAppService : IApplicationService
{
    Task<ProfileDto> GetMyProfileAsync();

    Task<ProfileDto> GetUserProfileAsync(Guid userId);
}
