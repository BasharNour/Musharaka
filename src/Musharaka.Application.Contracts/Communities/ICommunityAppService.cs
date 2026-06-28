using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;
using Musharaka.Home;
using Musharaka.Questions;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace Musharaka.Communities;

public class CommunityDto : AuditedEntityDto<Guid>
{
    public string Name { get; set; }

    public string Description { get; set; }

    public Guid? CourseId { get; set; }

    public string CourseName { get; set; }

    public bool IsPublic { get; set; }

    public string? JoinCode { get; set; }

    public string Rules { get; set; }

    public int MemberCount { get; set; }

    public bool IsMember { get; set; }

    public bool IsOwner { get; set; }

    public bool IsCreator { get; set; }

    public bool HasPendingJoinRequest { get; set; }

    public CommunityJoinRequestStatus? JoinRequestStatus { get; set; }

    public bool CanJoin { get; set; }

    public bool CanLeave { get; set; }

    public bool CanManage { get; set; }

    public bool CanEdit { get; set; }

    public bool CanDelete { get; set; }
}

public class CommunityMemberDto
{
    public Guid UserId { get; set; }

    public string UserName { get; set; }

    public DateTime JoinedAt { get; set; }

    public bool IsOwner { get; set; }
}

public class CommunityJoinRequestDto : AuditedEntityDto<Guid>
{
    public Guid CommunityId { get; set; }

    public Guid UserId { get; set; }

    public string UserName { get; set; }

    public CommunityJoinRequestStatus Status { get; set; }

    public DateTime RequestedAt { get; set; }

    public DateTime? ReviewedAt { get; set; }

    public Guid? ReviewedByUserId { get; set; }
}

public class CommunityChannelDto : AuditedEntityDto<Guid>
{
    public Guid CommunityId { get; set; }

    public string Name { get; set; }

    public string Description { get; set; }

    public CommunityChannelType Type { get; set; }

    public int DisplayOrder { get; set; }

    public bool IsReadOnly { get; set; }
}

public class CommunityPostDto : AuditedEntityDto<Guid>
{
    public Guid CommunityId { get; set; }

    public Guid ChannelId { get; set; }

    public string Title { get; set; }

    public string Body { get; set; }

    public bool IsPinned { get; set; }

    public string AuthorName { get; set; }

    public bool CanEdit { get; set; }

    public bool CanDelete { get; set; }
}

public class CommunityResourceDto : AuditedEntityDto<Guid>
{
    public Guid CommunityId { get; set; }

    public string Title { get; set; }

    public string Url { get; set; }

    public string Description { get; set; }

    public CommunityResourceType Type { get; set; }
}

public class CreateCommunityDto
{
    [Required]
    [StringLength(CommunityConsts.MaxNameLength)]
    public string Name { get; set; }

    [StringLength(CommunityConsts.MaxDescriptionLength)]
    public string Description { get; set; }

    public Guid? CourseId { get; set; }

    public bool IsPublic { get; set; } = true;

    [StringLength(CommunityConsts.MaxJoinCodeLength)]
    public string? JoinCode { get; set; }

    [StringLength(CommunityConsts.MaxRulesLength)]
    public string Rules { get; set; }
}

public class JoinCommunityDto
{
    public Guid CommunityId { get; set; }

    [StringLength(CommunityConsts.MaxJoinCodeLength)]
    public string? JoinCode { get; set; }
}

public class CreateCommunityPostDto
{
    public Guid CommunityId { get; set; }

    public Guid ChannelId { get; set; }

    [StringLength(CommunityConsts.MaxPostTitleLength)]
    public string Title { get; set; }

    [Required]
    [StringLength(CommunityConsts.MaxPostBodyLength)]
    public string Body { get; set; }
}

public class UpdateCommunityPostDto
{
    [StringLength(CommunityConsts.MaxPostTitleLength)]
    public string Title { get; set; }

    [Required]
    [StringLength(CommunityConsts.MaxPostBodyLength)]
    public string Body { get; set; }
}

public class CommunityListFilterDto : PagedAndSortedResultRequestDto
{
    public string Filter { get; set; }

    public Guid? CourseId { get; set; }

    public bool? IsPublic { get; set; }

    public bool? JoinedOnly { get; set; }
}

public class CommunityDetailPageDto
{
    public CommunityDto Community { get; set; }

    public List<CommunityMemberDto> Members { get; set; } = new();

    public List<CommunityChannelDto> Channels { get; set; } = new();

    public List<CommunityResourceDto> Resources { get; set; } = new();

    public List<QuestionDto> RelatedQuestions { get; set; } = new();

    public List<CommunityJoinRequestDto> JoinRequests { get; set; } = new();

    public List<CommunityPostDto> Posts { get; set; } = new();

    public Guid? SelectedChannelId { get; set; }
}

public interface ICommunityAppService : IApplicationService
{
    Task<PagedResultDto<CommunityDto>> GetListAsync(CommunityListFilterDto input);

    Task<List<CommunityDto>> GetMyCommunitiesAsync(int maxResultCount = 5);

    Task<List<HomeCommunitySummaryDto>> GetMyCommunitiesForDashboardAsync(int maxResultCount = 5);

    Task<CommunityDto> GetAsync(Guid id);

    Task<CommunityDetailPageDto> GetDetailPageAsync(Guid id, Guid? channelId = null);

    Task<List<CommunityMemberDto>> GetMembersAsync(Guid id);

    Task<List<CommunityChannelDto>> GetChannelsAsync(Guid communityId);

    Task<List<CommunityPostDto>> GetPostsAsync(Guid communityId, Guid channelId);

    Task<List<CommunityResourceDto>> GetResourcesAsync(Guid communityId);

    Task<List<QuestionDto>> GetRelatedQuestionsAsync(Guid communityId, int maxResultCount = 5);

    Task<CommunityDto> CreateAsync(CreateCommunityDto input);

    Task<CommunityDto> UpdateAsync(Guid id, CreateCommunityDto input);

    Task JoinAsync(JoinCommunityDto input);

    Task RequestJoinAsync(Guid id);

    Task<List<CommunityJoinRequestDto>> GetJoinRequestsAsync(Guid id);

    Task ApproveJoinRequestAsync(Guid id);

    Task DeclineJoinRequestAsync(Guid id);

    Task LeaveAsync(Guid id);

    Task DeleteAsync(Guid id);

    Task<CommunityPostDto> CreatePostAsync(CreateCommunityPostDto input);

    Task<CommunityPostDto> UpdatePostAsync(Guid id, UpdateCommunityPostDto input);

    Task DeletePostAsync(Guid id);
}
