using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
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

    public bool IsCompleted { get; set; }

    public int ParticipantCount { get; set; }

    public int ParticipantsCount { get; set; }

    public bool IsJoined { get; set; }

    public bool CanJoin { get; set; }

    public bool CanLeave { get; set; }

    public int? MyScore { get; set; }

    public int CurrentScore { get; set; }
}

public class ChallengeLeaderboardEntryDto
{
    public Guid UserId { get; set; }

    public string UserName { get; set; }

    public int Score { get; set; }

    public int Rank { get; set; }
}

public class CreateUpdateChallengeDto : IValidatableObject
{
    [Required]
    [StringLength(128)]
    public string Title { get; set; } = string.Empty;

    [StringLength(512)]
    [DataType(DataType.MultilineText)]
    public string Description { get; set; } = string.Empty;

    [Required]
    [Range(1, int.MaxValue)]
    public int TargetScore { get; set; }

    [Required]
    public DateTime StartDate { get; set; }

    [Required]
    public DateTime EndDate { get; set; }

    public bool IsActive { get; set; } = true;

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (EndDate <= StartDate)
        {
            yield return new ValidationResult(
                "End date must be after start date.",
                new[] { nameof(EndDate) });
        }
    }
}

public interface IChallengeAppService : IApplicationService
{
    Task<List<ChallengeDto>> GetListAsync();

    Task<ChallengeDto> GetAsync(Guid id);

    Task<List<ChallengeLeaderboardEntryDto>> GetLeaderboardAsync(Guid id);

    Task<ChallengeDto> CreateAsync(CreateUpdateChallengeDto input);

    Task<ChallengeDto> UpdateAsync(Guid id, CreateUpdateChallengeDto input);

    Task DeleteAsync(Guid id);

    Task JoinAsync(Guid id);

    Task LeaveAsync(Guid id);
}
