using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Musharaka.Courses;
using Musharaka.Home;
using Musharaka.Permissions;
using Musharaka.Questions;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Authorization;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.BlobStoring;
using Volo.Abp.Domain.Entities;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Users;

namespace Musharaka.Communities;

[Authorize(MusharakaPermissions.Communities.Default)]
public class CommunityAppService : MusharakaAppService, ICommunityAppService
{
    private readonly IRepository<StudyCommunity, Guid> _communityRepository;
    private readonly IRepository<StudyCommunityMember> _memberRepository;
    private readonly IRepository<StudyCommunityJoinRequest, Guid> _joinRequestRepository;
    private readonly IRepository<CommunityChannel, Guid> _channelRepository;
    private readonly IRepository<CommunityPost, Guid> _postRepository;
    private readonly IRepository<CommunityResource, Guid> _resourceRepository;
    private readonly IRepository<CommunityChatMessage, Guid> _chatMessageRepository;
    private readonly IRepository<CommunityChatAttachment, Guid> _chatAttachmentRepository;
    private readonly IRepository<Course, Guid> _courseRepository;
    private readonly IRepository<Question, Guid> _questionRepository;
    private readonly IPermissionChecker _permissionChecker;
    private readonly IBlobContainer<CommunityChatAttachmentContainer> _chatBlobContainer;

    public CommunityAppService(
        IRepository<StudyCommunity, Guid> communityRepository,
        IRepository<StudyCommunityMember> memberRepository,
        IRepository<StudyCommunityJoinRequest, Guid> joinRequestRepository,
        IRepository<CommunityChannel, Guid> channelRepository,
        IRepository<CommunityPost, Guid> postRepository,
        IRepository<CommunityResource, Guid> resourceRepository,
        IRepository<CommunityChatMessage, Guid> chatMessageRepository,
        IRepository<CommunityChatAttachment, Guid> chatAttachmentRepository,
        IRepository<Course, Guid> courseRepository,
        IRepository<Question, Guid> questionRepository,
        IPermissionChecker permissionChecker,
        IBlobContainer<CommunityChatAttachmentContainer> chatBlobContainer)
    {
        _communityRepository = communityRepository;
        _memberRepository = memberRepository;
        _joinRequestRepository = joinRequestRepository;
        _channelRepository = channelRepository;
        _postRepository = postRepository;
        _resourceRepository = resourceRepository;
        _chatMessageRepository = chatMessageRepository;
        _chatAttachmentRepository = chatAttachmentRepository;
        _courseRepository = courseRepository;
        _questionRepository = questionRepository;
        _permissionChecker = permissionChecker;
        _chatBlobContainer = chatBlobContainer;
    }

    [AllowAnonymous]
    public async Task<PagedResultDto<CommunityDto>> GetListAsync(CommunityListFilterDto input)
    {
        var queryable = await _communityRepository.GetQueryableAsync();

        if (!input.Filter.IsNullOrWhiteSpace())
        {
            var filter = input.Filter!;
            queryable = queryable.Where(c =>
                c.Name.Contains(filter) ||
                c.Description.Contains(filter));
        }

        if (input.CourseId.HasValue)
        {
            queryable = queryable.Where(c => c.CourseId == input.CourseId.Value);
        }

        if (input.IsPublic.HasValue)
        {
            queryable = queryable.Where(c => c.IsPublic == input.IsPublic.Value);
        }

        if (input.JoinedOnly == true && CurrentUser.IsAuthenticated)
        {
            var userId = CurrentUser.GetId();
            var myCommunityIds = (await _memberRepository.GetListAsync(m => m.UserId == userId))
                .Select(m => m.CommunityId)
                .ToList();
            queryable = queryable.Where(c => myCommunityIds.Contains(c.Id));
        }

        var totalCount = await AsyncExecuter.CountAsync(queryable);
        var communities = await AsyncExecuter.ToListAsync(
            queryable
                .OrderByDescending(c => c.CreationTime)
                .Skip(input.SkipCount)
                .Take(input.MaxResultCount));

        var dtos = await MapToDtosAsync(communities);
        return new PagedResultDto<CommunityDto>(totalCount, dtos);
    }

    public async Task<List<CommunityDto>> GetMyCommunitiesAsync(int maxResultCount = 5)
    {
        if (!CurrentUser.IsAuthenticated)
        {
            return new List<CommunityDto>();
        }

        var userId = CurrentUser.GetId();
        var memberships = await _memberRepository.GetListAsync(m => m.UserId == userId);
        var communityIds = memberships.Select(m => m.CommunityId).ToList();

        if (!communityIds.Any())
        {
            return new List<CommunityDto>();
        }

        var communities = await AsyncExecuter.ToListAsync(
            (await _communityRepository.GetQueryableAsync())
                .Where(c => communityIds.Contains(c.Id))
                .OrderByDescending(c => c.CreationTime)
                .Take(maxResultCount));

        return await MapToDtosAsync(communities);
    }

    [AllowAnonymous]
    public async Task<List<HomeCommunitySummaryDto>> GetMyCommunitiesForDashboardAsync(int maxResultCount = 5)
    {
        if (!CurrentUser.IsAuthenticated || !CurrentUser.Id.HasValue)
        {
            return new List<HomeCommunitySummaryDto>();
        }

        var userId = CurrentUser.GetId();
        var memberships = await _memberRepository.GetListAsync(m => m.UserId == userId);
        var communityIds = memberships.Select(m => m.CommunityId).Distinct().ToList();

        if (!communityIds.Any())
        {
            return new List<HomeCommunitySummaryDto>();
        }

        var communities = await AsyncExecuter.ToListAsync(
            (await _communityRepository.GetQueryableAsync())
                .Where(c => communityIds.Contains(c.Id))
                .OrderByDescending(c => c.CreationTime)
                .Take(maxResultCount));

        return await MapToHomeCommunitySummariesAsync(communities);
    }

    [AllowAnonymous]
    public async Task<CommunityDto> GetAsync(Guid id)
    {
        var community = await _communityRepository.GetAsync(id);
        var dtos = await MapToDtosAsync(new List<StudyCommunity> { community });
        return dtos[0];
    }

    public async Task<CommunityDetailPageDto> GetDetailPageAsync(Guid id, Guid? channelId = null)
    {
        var community = await _communityRepository.GetAsync(id);
        var communityDto = (await MapToDtosAsync(new List<StudyCommunity> { community })).Single();
        var result = new CommunityDetailPageDto { Community = communityDto };

        var canAccessMemberContent = communityDto.IsMember || communityDto.CanManage;
        if (canAccessMemberContent)
        {
            await EnsureMemberOrManagerAsync(id);

            result.Members = await LoadMembersInternalAsync(id);
            result.Channels = await LoadChannelsInternalAsync(id);
            result.Resources = await LoadResourcesInternalAsync(id);
            result.RelatedQuestions = await LoadRelatedQuestionsInternalAsync(community);
        }

        if (communityDto.CanManage)
        {
            result.JoinRequests = await LoadJoinRequestsInternalAsync(id);
        }

        var selectedChannel = channelId.HasValue
            ? result.Channels.FirstOrDefault(c => c.Id == channelId.Value)
            : result.Channels.FirstOrDefault();

        if (canAccessMemberContent && selectedChannel != null)
        {
            result.SelectedChannelId = selectedChannel.Id;
            result.Posts = await LoadPostsInternalAsync(id, selectedChannel.Id);
        }

        return result;
    }

    public async Task<List<CommunityMemberDto>> GetMembersAsync(Guid id)
    {
        await EnsureMemberOrManagerAsync(id);
        return await LoadMembersInternalAsync(id);
    }

    public async Task<List<CommunityChannelDto>> GetChannelsAsync(Guid communityId)
    {
        await EnsureMemberOrManagerAsync(communityId);
        return await LoadChannelsInternalAsync(communityId);
    }

    public async Task<List<CommunityPostDto>> GetPostsAsync(Guid communityId, Guid channelId)
    {
        await EnsureMemberOrManagerAsync(communityId);
        return await LoadPostsInternalAsync(communityId, channelId);
    }

    public async Task<List<CommunityResourceDto>> GetResourcesAsync(Guid communityId)
    {
        await EnsureMemberOrManagerAsync(communityId);
        return await LoadResourcesInternalAsync(communityId);
    }

    public async Task<List<QuestionDto>> GetRelatedQuestionsAsync(Guid communityId, int maxResultCount = 5)
    {
        var community = await _communityRepository.GetAsync(communityId);
        return await LoadRelatedQuestionsInternalAsync(community, maxResultCount);
    }

    [Authorize(MusharakaPermissions.Communities.Create)]
    public async Task<CommunityDto> CreateAsync(CreateCommunityDto input)
    {
        if (!CurrentUser.IsAuthenticated)
        {
            throw new AbpAuthorizationException();
        }

        var joinCode = string.Empty;

        var community = new StudyCommunity(
            GuidGenerator.Create(),
            input.Name.Trim(),
            input.Description?.Trim() ?? string.Empty,
            input.CourseId,
            input.IsPublic,
            joinCode,
            input.Rules?.Trim() ?? string.Empty);

        await _communityRepository.InsertAsync(community, autoSave: true);

        await _memberRepository.InsertAsync(
            new StudyCommunityMember(community.Id, CurrentUser.GetId(), Clock.Now, isOwner: true),
            autoSave: true);

        await CreateDefaultChannelsAsync(community.Id);

        var dtos = await MapToDtosAsync(new List<StudyCommunity> { community });
        return dtos[0];
    }

    [Authorize(MusharakaPermissions.Communities.Edit)]
    public async Task<CommunityDto> UpdateAsync(Guid id, CreateCommunityDto input)
    {
        var community = await _communityRepository.GetAsync(id);

        var joinCode = string.Empty;

        community.Name = input.Name.Trim();
        community.Description = input.Description?.Trim() ?? string.Empty;
        community.CourseId = input.CourseId;
        community.IsPublic = input.IsPublic;
        community.JoinCode = joinCode;
        community.Rules = input.Rules?.Trim() ?? string.Empty;

        await _communityRepository.UpdateAsync(community, autoSave: true);

        var dtos = await MapToDtosAsync(new List<StudyCommunity> { community });
        return dtos[0];
    }

    [Authorize(MusharakaPermissions.Communities.Join)]
    public async Task JoinAsync(JoinCommunityDto input)
    {
        if (!CurrentUser.IsAuthenticated)
        {
            throw new AbpAuthorizationException();
        }

        var community = await _communityRepository.GetAsync(input.CommunityId);
        var userId = CurrentUser.GetId();

        if (await _memberRepository.AnyAsync(m => m.CommunityId == input.CommunityId && m.UserId == userId))
        {
            return;
        }

        if (!community.IsPublic)
        {
            await RequestJoinAsync(input.CommunityId);
            return;
        }

        await _memberRepository.InsertAsync(
            new StudyCommunityMember(input.CommunityId, userId, Clock.Now),
            autoSave: true);
    }

    [Authorize(MusharakaPermissions.Communities.Join)]
    public async Task RequestJoinAsync(Guid id)
    {
        if (!CurrentUser.IsAuthenticated)
        {
            throw new AbpAuthorizationException();
        }

        var community = await _communityRepository.GetAsync(id);
        var userId = CurrentUser.GetId();

        if (await _memberRepository.AnyAsync(m => m.CommunityId == id && m.UserId == userId))
        {
            return;
        }

        if (community.IsPublic)
        {
            await _memberRepository.InsertAsync(
                new StudyCommunityMember(id, userId, Clock.Now),
                autoSave: true);
            return;
        }

        if (await CanManageCommunityAsync(id))
        {
            return;
        }

        var request = await _joinRequestRepository.FindAsync(r => r.CommunityId == id && r.UserId == userId);
        if (request == null)
        {
            await _joinRequestRepository.InsertAsync(
                new StudyCommunityJoinRequest(GuidGenerator.Create(), id, userId, Clock.Now),
                autoSave: true);
            return;
        }

        request.MarkPending(Clock.Now);
        await _joinRequestRepository.UpdateAsync(request, autoSave: true);
    }

    public async Task<List<CommunityJoinRequestDto>> GetJoinRequestsAsync(Guid id)
    {
        await EnsureCanManageCommunityAsync(id);
        return await LoadJoinRequestsInternalAsync(id);
    }

    public async Task ApproveJoinRequestAsync(Guid id)
    {
        if (!CurrentUser.IsAuthenticated)
        {
            throw new AbpAuthorizationException();
        }

        var request = await _joinRequestRepository.GetAsync(id);
        await EnsureCanManageCommunityAsync(request.CommunityId);

        if (!await _memberRepository.AnyAsync(m => m.CommunityId == request.CommunityId && m.UserId == request.UserId))
        {
            await _memberRepository.InsertAsync(
                new StudyCommunityMember(request.CommunityId, request.UserId, Clock.Now),
                autoSave: true);
        }

        request.Approve(Clock.Now, CurrentUser.GetId());
        await _joinRequestRepository.UpdateAsync(request, autoSave: true);
    }

    public async Task DeclineJoinRequestAsync(Guid id)
    {
        if (!CurrentUser.IsAuthenticated)
        {
            throw new AbpAuthorizationException();
        }

        var request = await _joinRequestRepository.GetAsync(id);
        await EnsureCanManageCommunityAsync(request.CommunityId);

        request.Decline(Clock.Now, CurrentUser.GetId());
        await _joinRequestRepository.UpdateAsync(request, autoSave: true);
    }

    [Authorize(MusharakaPermissions.Communities.Join)]
    public async Task LeaveAsync(Guid id)
    {
        if (!CurrentUser.IsAuthenticated)
        {
            throw new AbpAuthorizationException();
        }

        var userId = CurrentUser.GetId();
        var community = await _communityRepository.GetAsync(id);
        var membership = await _memberRepository.FindAsync(m => m.CommunityId == id && m.UserId == userId);
        if (membership == null)
        {
            return;
        }

        if (membership.IsOwner || community.CreatorId == userId)
        {
            throw new UserFriendlyException(L["CommunityOwnerCannotLeave"]);
        }

        await _memberRepository.DeleteAsync(membership, autoSave: true);
    }

    [Authorize(MusharakaPermissions.Communities.Delete)]
    public async Task DeleteAsync(Guid id)
    {
        var community = await _communityRepository.GetAsync(id);

        await DeleteCommunityChildrenAsync(id);
        await _memberRepository.DeleteAsync(m => m.CommunityId == id);
        await _communityRepository.DeleteAsync(community, autoSave: true);
    }

    [Authorize(MusharakaPermissions.Communities.Join)]
    public async Task<CommunityPostDto> CreatePostAsync(CreateCommunityPostDto input)
    {
        await EnsureMemberOrManagerAsync(input.CommunityId);

        var channel = await _channelRepository.GetAsync(input.ChannelId);
        if (channel.CommunityId != input.CommunityId)
        {
            throw new UserFriendlyException(L["ChannelNotInCommunity"]);
        }

        await EnsureCanPostInChannelAsync(input.CommunityId, channel);

        var post = new CommunityPost(
            GuidGenerator.Create(),
            input.CommunityId,
            input.ChannelId,
            input.Title?.Trim(),
            input.Body.Trim());

        await _postRepository.InsertAsync(post, autoSave: true);

        var dtos = await MapPostsToDtosAsync(new List<CommunityPost> { post }, input.CommunityId);
        return dtos[0];
    }

    [Authorize(MusharakaPermissions.Communities.Join)]
    public async Task<CommunityPostDto> UpdatePostAsync(Guid id, UpdateCommunityPostDto input)
    {
        var post = await _postRepository.GetAsync(id);
        await EnsureMemberOrManagerAsync(post.CommunityId);
        await EnsurePostOwnerOrAdminAsync(post);

        var channel = await _channelRepository.GetAsync(post.ChannelId);
        await EnsureCanPostInChannelAsync(post.CommunityId, channel);

        post.Title = input.Title?.Trim();
        post.Body = input.Body.Trim();

        await _postRepository.UpdateAsync(post, autoSave: true);

        var dtos = await MapPostsToDtosAsync(new List<CommunityPost> { post }, post.CommunityId);
        return dtos[0];
    }

    [Authorize(MusharakaPermissions.Communities.Join)]
    public async Task DeletePostAsync(Guid id)
    {
        var post = await _postRepository.GetAsync(id);
        await EnsureMemberOrManagerAsync(post.CommunityId);
        await EnsurePostOwnerOrAdminAsync(post);

        await _postRepository.DeleteAsync(post, autoSave: true);
    }

    private async Task CreateDefaultChannelsAsync(Guid communityId)
    {
        var defaults = new (string Name, string Description, CommunityChannelType Type, int Order, bool ReadOnly)[]
        {
            ("general", "General discussion for all members.", CommunityChannelType.General, 0, false),
            ("announcements", "Important updates from community leaders.", CommunityChannelType.Announcements, 1, true),
            ("questions", "Ask and discuss course-related questions.", CommunityChannelType.Questions, 2, false),
            ("resources", "Share helpful links and study materials.", CommunityChannelType.Resources, 3, false),
            ("study-plan", "Weekly goals and study schedules.", CommunityChannelType.StudyPlan, 4, false)
        };

        foreach (var (name, description, type, order, readOnly) in defaults)
        {
            await _channelRepository.InsertAsync(
                new CommunityChannel(
                    GuidGenerator.Create(),
                    communityId,
                    name,
                    description,
                    type,
                    order,
                    readOnly),
                autoSave: true);
        }
    }

    private async Task DeleteCommunityChildrenAsync(Guid communityId)
    {
        await _joinRequestRepository.DeleteAsync(r => r.CommunityId == communityId);

        var attachments = await _chatAttachmentRepository.GetListAsync(a => a.CommunityId == communityId);
        foreach (var attachment in attachments)
        {
            await _chatBlobContainer.DeleteAsync(attachment.BlobName);
        }

        using (DataFilter.Disable<ISoftDelete>())
        {
            await (await _chatMessageRepository.GetQueryableAsync())
                .Where(m => m.CommunityId == communityId)
                .ExecuteDeleteAsync();
        }

        await (await _chatAttachmentRepository.GetQueryableAsync())
            .Where(a => a.CommunityId == communityId)
            .ExecuteDeleteAsync();

        await _postRepository.DeleteAsync(p => p.CommunityId == communityId);
        await _resourceRepository.DeleteAsync(r => r.CommunityId == communityId);
        await _channelRepository.DeleteAsync(c => c.CommunityId == communityId);
    }

    private async Task EnsureMemberAsync(Guid communityId)
    {
        if (!CurrentUser.IsAuthenticated)
        {
            throw new AbpAuthorizationException();
        }

        var userId = CurrentUser.GetId();
        if (!await _memberRepository.AnyAsync(m => m.CommunityId == communityId && m.UserId == userId))
        {
            throw new AbpAuthorizationException();
        }
    }

    private async Task EnsureMemberOrManagerAsync(Guid communityId)
    {
        if (await CanManageCommunityAsync(communityId))
        {
            return;
        }

        await EnsureMemberAsync(communityId);
    }

    private async Task EnsureCanPostInChannelAsync(Guid communityId, CommunityChannel channel)
    {
        if (!channel.IsReadOnly)
        {
            return;
        }

        if (await CanManageCommunityAsync(communityId))
        {
            return;
        }

        throw new UserFriendlyException(L["ChannelIsReadOnly"]);
    }

    private async Task EnsurePostOwnerOrAdminAsync(CommunityPost post)
    {
        if (post.CreatorId == CurrentUser.Id)
        {
            return;
        }

        if (await CanManageCommunityAsync(post.CommunityId))
        {
            return;
        }

        throw new AbpAuthorizationException();
    }

    private async Task<bool> CanManageCommunityAsync(Guid communityId)
    {
        if (await _permissionChecker.IsGrantedAsync(MusharakaPermissions.Communities.Manage))
        {
            return true;
        }

        if (!CurrentUser.IsAuthenticated)
        {
            return false;
        }

        var membership = await _memberRepository.FindAsync(m =>
            m.CommunityId == communityId && m.UserId == CurrentUser.GetId());

        return membership?.IsOwner == true;
    }

    private async Task EnsureCanManageCommunityAsync(Guid communityId)
    {
        if (!await CanManageCommunityAsync(communityId))
        {
            throw new AbpAuthorizationException();
        }
    }

    private async Task<List<CommunityPostDto>> MapPostsToDtosAsync(List<CommunityPost> posts, Guid communityId)
    {
        var canManage = await CanManageCommunityAsync(communityId);
        var userId = CurrentUser.Id;

        var creatorIds = posts.Where(p => p.CreatorId.HasValue).Select(p => p.CreatorId!.Value).Distinct();
        var userMap = await BuildUserNameMapAsync(creatorIds);

        return posts
            .OrderByDescending(p => p.IsPinned)
            .ThenByDescending(p => p.CreationTime)
            .Select(post =>
            {
                var isOwner = post.CreatorId.HasValue && post.CreatorId == userId;
                return new CommunityPostDto
                {
                    Id = post.Id,
                    CommunityId = post.CommunityId,
                    ChannelId = post.ChannelId,
                    Title = post.Title,
                    Body = post.Body,
                    IsPinned = post.IsPinned,
                    AuthorName = post.CreatorId.HasValue
                        ? userMap.GetValueOrDefault(post.CreatorId.Value, "Unknown")
                        : "Unknown",
                    CanEdit = isOwner || canManage,
                    CanDelete = isOwner || canManage,
                    CreationTime = post.CreationTime,
                    CreatorId = post.CreatorId
                };
            })
            .ToList();
    }

    private async Task<List<CommunityMemberDto>> LoadMembersInternalAsync(Guid id)
    {
        var members = await _memberRepository.GetListAsync(m => m.CommunityId == id);
        var userMap = await BuildUserNameMapAsync(members.Select(m => m.UserId));

        return members
            .OrderByDescending(m => m.IsOwner)
            .ThenBy(m => m.JoinedAt)
            .Select(m => new CommunityMemberDto
            {
                UserId = m.UserId,
                UserName = userMap.GetValueOrDefault(m.UserId, "Unknown"),
                JoinedAt = m.JoinedAt,
                IsOwner = m.IsOwner
            })
            .ToList();
    }

    private async Task<List<CommunityChannelDto>> LoadChannelsInternalAsync(Guid communityId)
    {
        var channels = await _channelRepository.GetListAsync(c => c.CommunityId == communityId);
        return channels
            .OrderBy(c => c.DisplayOrder)
            .Select(c => new CommunityChannelDto
            {
                Id = c.Id,
                CommunityId = c.CommunityId,
                Name = c.Name,
                Description = c.Description,
                Type = c.Type,
                DisplayOrder = c.DisplayOrder,
                IsReadOnly = c.IsReadOnly,
                CreationTime = c.CreationTime,
                CreatorId = c.CreatorId
            })
            .ToList();
    }

    private async Task<List<CommunityResourceDto>> LoadResourcesInternalAsync(Guid communityId)
    {
        var resources = await _resourceRepository.GetListAsync(r => r.CommunityId == communityId);
        return resources
            .OrderByDescending(r => r.CreationTime)
            .Select(r => new CommunityResourceDto
            {
                Id = r.Id,
                CommunityId = r.CommunityId,
                Title = r.Title,
                Url = r.Url,
                Description = r.Description,
                Type = r.Type,
                CreationTime = r.CreationTime,
                CreatorId = r.CreatorId
            })
            .ToList();
    }

    private async Task<List<QuestionDto>> LoadRelatedQuestionsInternalAsync(
        StudyCommunity community,
        int maxResultCount = 5)
    {
        if (!community.CourseId.HasValue)
        {
            return new List<QuestionDto>();
        }

        var questionQueryable = await _questionRepository.GetQueryableAsync();
        var questions = await AsyncExecuter.ToListAsync(
            questionQueryable
                .Where(q => q.CourseId == community.CourseId.Value)
                .OrderByDescending(q => q.CreationTime)
                .Take(maxResultCount));

        var courses = await _courseRepository.GetListAsync(c => c.Id == community.CourseId.Value);
        var courseName = courses.FirstOrDefault()?.Name ?? string.Empty;

        return questions
            .Select(q => new QuestionDto
            {
                Id = q.Id,
                Title = q.Title,
                Body = q.Body,
                CourseId = q.CourseId,
                CourseName = courseName,
                Status = q.Status,
                ViewCount = q.ViewCount,
                CreationTime = q.CreationTime,
                CreatorId = q.CreatorId
            })
            .ToList();
    }

    private async Task<List<CommunityJoinRequestDto>> LoadJoinRequestsInternalAsync(Guid id)
    {
        var requests = await _joinRequestRepository.GetListAsync(r =>
            r.CommunityId == id && r.Status == CommunityJoinRequestStatus.Pending);

        var userMap = await BuildUserNameMapAsync(requests.Select(r => r.UserId));

        return requests
            .OrderBy(r => r.RequestedAt)
            .Select(r => new CommunityJoinRequestDto
            {
                Id = r.Id,
                CommunityId = r.CommunityId,
                UserId = r.UserId,
                UserName = userMap.GetValueOrDefault(r.UserId, "Unknown"),
                Status = r.Status,
                RequestedAt = r.RequestedAt,
                ReviewedAt = r.ReviewedAt,
                ReviewedByUserId = r.ReviewedByUserId,
                CreationTime = r.CreationTime,
                CreatorId = r.CreatorId
            })
            .ToList();
    }

    private async Task<List<CommunityPostDto>> LoadPostsInternalAsync(Guid communityId, Guid channelId)
    {
        var posts = await _postRepository.GetListAsync(p =>
            p.CommunityId == communityId && p.ChannelId == channelId);

        return await MapPostsToDtosAsync(posts, communityId);
    }

    private async Task<Dictionary<Guid, int>> GetMemberCountsAsync(IReadOnlyList<Guid> communityIds)
    {
        if (communityIds.Count == 0)
        {
            return new Dictionary<Guid, int>();
        }

        var queryable = await _memberRepository.GetQueryableAsync();
        var rows = await AsyncExecuter.ToListAsync(
            queryable
                .Where(m => communityIds.Contains(m.CommunityId))
                .GroupBy(m => m.CommunityId)
                .Select(g => new { CommunityId = g.Key, Count = g.Count() }));

        return rows.ToDictionary(x => x.CommunityId, x => x.Count);
    }

    private async Task<List<CommunityDto>> MapToDtosAsync(List<StudyCommunity> communities)
    {
        var communityIds = communities.Select(c => c.Id).ToList();
        var members = communityIds.Any()
            ? await _memberRepository.GetListAsync(m => communityIds.Contains(m.CommunityId))
            : new List<StudyCommunityMember>();

        var joinRequests = communityIds.Any() && CurrentUser.Id.HasValue
            ? await _joinRequestRepository.GetListAsync(r =>
                communityIds.Contains(r.CommunityId) && r.UserId == CurrentUser.Id.Value)
            : new List<StudyCommunityJoinRequest>();

        var courseIds = communities.Where(c => c.CourseId.HasValue).Select(c => c.CourseId!.Value).Distinct().ToList();
        var courses = courseIds.Any()
            ? await _courseRepository.GetListAsync(c => courseIds.Contains(c.Id))
            : new List<Course>();
        var courseMap = courses.ToDictionary(c => c.Id, c => c.Name);

        var membersByCommunityId = members
            .GroupBy(m => m.CommunityId)
            .ToDictionary(g => g.Key, g => g.ToList());

        var currentUserId = CurrentUser.Id;
        var canManageGlobal = await _permissionChecker.IsGrantedAsync(MusharakaPermissions.Communities.Manage);
        var canEditGlobal = await _permissionChecker.IsGrantedAsync(MusharakaPermissions.Communities.Edit);
        var canDeleteGlobal = await _permissionChecker.IsGrantedAsync(MusharakaPermissions.Communities.Delete);

        return communities.Select(community =>
        {
            var communityMembers = membersByCommunityId.GetValueOrDefault(community.Id) ?? new List<StudyCommunityMember>();
            var myMembership = currentUserId.HasValue
                ? communityMembers.FirstOrDefault(m => m.UserId == currentUserId.Value)
                : null;
            var isCreator = currentUserId.HasValue && community.CreatorId == currentUserId.Value;
            var isOwner = (myMembership?.IsOwner ?? false) || isCreator;
            var canManage = canManageGlobal || isOwner;
            var myJoinRequest = currentUserId.HasValue
                ? joinRequests.FirstOrDefault(r => r.CommunityId == community.Id && r.UserId == currentUserId.Value)
                : null;
            var hasPendingJoinRequest = myJoinRequest?.Status == CommunityJoinRequestStatus.Pending;

            return new CommunityDto
            {
                Id = community.Id,
                Name = community.Name,
                Description = community.Description,
                CourseId = community.CourseId,
                CourseName = community.CourseId.HasValue
                    ? courseMap.GetValueOrDefault(community.CourseId.Value, string.Empty)
                    : string.Empty,
                IsPublic = community.IsPublic,
                JoinCode = canEditGlobal ? community.JoinCode : null,
                Rules = community.Rules,
                MemberCount = communityMembers.Count,
                IsMember = myMembership != null,
                IsOwner = isOwner,
                IsCreator = isCreator,
                HasPendingJoinRequest = hasPendingJoinRequest,
                JoinRequestStatus = myJoinRequest?.Status,
                CanJoin = myMembership == null && !canManage && !hasPendingJoinRequest,
                CanLeave = myMembership != null && !myMembership.IsOwner && !isCreator && !canManageGlobal,
                CanManage = canManage,
                CanEdit = canEditGlobal,
                CanDelete = canDeleteGlobal,
                CreationTime = community.CreationTime,
                CreatorId = community.CreatorId
            };
        }).ToList();
    }

    private async Task<List<HomeCommunitySummaryDto>> MapToHomeCommunitySummariesAsync(
        List<StudyCommunity> communities)
    {
        if (!communities.Any())
        {
            return new List<HomeCommunitySummaryDto>();
        }

        var selectedIds = communities.Select(c => c.Id).ToList();
        var memberCounts = await GetMemberCountsAsync(selectedIds);

        var courseIds = communities
            .Where(c => c.CourseId.HasValue)
            .Select(c => c.CourseId!.Value)
            .Distinct()
            .ToList();
        var courses = courseIds.Any()
            ? await _courseRepository.GetListAsync(c => courseIds.Contains(c.Id))
            : new List<Course>();
        var courseMap = courses.ToDictionary(c => c.Id, c => c.Name);

        return communities.Select(c => new HomeCommunitySummaryDto
        {
            Id = c.Id,
            Name = c.Name,
            CourseName = c.CourseId.HasValue
                ? courseMap.GetValueOrDefault(c.CourseId.Value, string.Empty)
                : string.Empty,
            MemberCount = memberCounts.GetValueOrDefault(c.Id, 0)
        }).ToList();
    }
}
