using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace Musharaka.Challenges;

public class ChallengeDto : AuditedEntityDto<Guid>
{
    public string Title { get; set; }

    public string Description { get; set; }

    public DateTime StartDate { get; set; }

    public DateTime EndDate { get; set; }

    public int TargetScore { get; set; }

    public bool IsActive { get; set; }

    public bool IsEnded { get; set; }

    public bool IsTargetReached { get; set; }

    public int ParticipantCount { get; set; }

    public bool IsJoined { get; set; }

    public int? MyScore { get; set; }
}

public class ChallengeLeaderboardEntryDto
{
    public Guid UserId { get; set; }

    public string UserName { get; set; }

    public int Score { get; set; }

    public int Rank { get; set; }
}

public interface IChallengeAppService : IApplicationService
{
    Task<List<ChallengeDto>> GetListAsync();

    Task<ChallengeDto> GetAsync(Guid id);

    Task<List<ChallengeLeaderboardEntryDto>> GetLeaderboardAsync(Guid id);

    Task JoinAsync(Guid id);
}
