using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Logging;
using Musharaka.Answers;
using Musharaka.Communities;
using Musharaka.Courses;
using Musharaka.Questions;
using Musharaka.Reputation;
using Musharaka.Tags;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Identity;
using Volo.Abp.Users;

namespace Musharaka.Home;

[AllowAnonymous]
public class HomeDashboardAppService : ApplicationService, IHomeDashboardAppService
{
    private readonly IRepository<Question, Guid> _questionRepository;
    private readonly IRepository<Answer, Guid> _answerRepository;
    private readonly IRepository<Course, Guid> _courseRepository;
    private readonly IRepository<Tag, Guid> _tagRepository;
    private readonly IRepository<QuestionTag> _questionTagRepository;
    private readonly IRepository<UserReputation, Guid> _reputationRepository;
    private readonly IRepository<StudyCommunity, Guid> _communityRepository;
    private readonly IRepository<StudyCommunityMember> _memberRepository;
    private readonly IIdentityUserRepository _identityUserRepository;

    public HomeDashboardAppService(
        IRepository<Question, Guid> questionRepository,
        IRepository<Answer, Guid> answerRepository,
        IRepository<Course, Guid> courseRepository,
        IRepository<Tag, Guid> tagRepository,
        IRepository<QuestionTag> questionTagRepository,
        IRepository<UserReputation, Guid> reputationRepository,
        IRepository<StudyCommunity, Guid> communityRepository,
        IRepository<StudyCommunityMember> memberRepository,
        IIdentityUserRepository identityUserRepository)
    {
        _questionRepository = questionRepository;
        _answerRepository = answerRepository;
        _courseRepository = courseRepository;
        _tagRepository = tagRepository;
        _questionTagRepository = questionTagRepository;
        _reputationRepository = reputationRepository;
        _communityRepository = communityRepository;
        _memberRepository = memberRepository;
        _identityUserRepository = identityUserRepository;
    }

    public async Task<HomeDashboardDto> GetAsync()
    {
        var questions = await _questionRepository.GetListAsync();
        var courses = await _courseRepository.GetListAsync();
        var courseMap = courses.ToDictionary(c => c.Id, c => c.Name);

        var recentQuestions = questions
            .OrderByDescending(q => q.CreationTime)
            .Take(5)
            .Select(q => new HomeQuestionSummaryDto
            {
                Id = q.Id,
                Title = q.Title,
                CourseName = courseMap.GetValueOrDefault(q.CourseId, string.Empty),
                ViewCount = q.ViewCount,
                CreationTime = q.CreationTime
            })
            .ToList();

        var reputations = await _reputationRepository.GetListAsync();
        var topReputations = reputations
            .OrderByDescending(r => r.Score)
            .Take(5)
            .ToList();

        var userIds = topReputations.Select(r => r.UserId).ToList();
        var users = userIds.Any()
            ? await _identityUserRepository.GetListByIdsAsync(userIds)
            : new List<IdentityUser>();
        var userMap = users.ToDictionary(u => u.Id, u => u.UserName ?? string.Empty);

        var questionTags = await _questionTagRepository.GetListAsync();
        var tagCounts = questionTags
            .GroupBy(qt => qt.TagId)
            .Select(g => new { TagId = g.Key, Count = g.Count() })
            .OrderByDescending(x => x.Count)
            .Take(6)
            .ToList();

        var tagIds = tagCounts.Select(x => x.TagId).ToList();
        var tags = tagIds.Any()
            ? await _tagRepository.GetListAsync(t => tagIds.Contains(t.Id))
            : new List<Tag>();
        var tagMap = tags.ToDictionary(t => t.Id, t => t.Name);

        int? myScore = null;
        if (CurrentUser.IsAuthenticated)
        {
            var myReputation = reputations.FirstOrDefault(r => r.UserId == CurrentUser.GetId());
            myScore = myReputation?.Score;
        }

        var myCommunities = await GetMyCommunitiesSafeAsync(5);

        return new HomeDashboardDto
        {
            TotalQuestions = (int)await _questionRepository.GetCountAsync(),
            TotalAnswers = (int)await _answerRepository.GetCountAsync(),
            TotalCourses = courses.Count,
            TotalTags = (int)await _tagRepository.GetCountAsync(),
            MyReputationScore = myScore,
            RecentQuestions = recentQuestions,
            TopUsers = topReputations.Select(r => new HomeUserSummaryDto
            {
                UserId = r.UserId,
                UserName = userMap.GetValueOrDefault(r.UserId, "Unknown"),
                ReputationScore = r.Score
            }).ToList(),
            TrendingTags = tagCounts.Select(x => new HomeTagSummaryDto
            {
                Id = x.TagId,
                Name = tagMap.GetValueOrDefault(x.TagId, string.Empty),
                QuestionCount = x.Count
            }).ToList(),
            MyCommunities = myCommunities
        };
    }

    private async Task<List<HomeCommunitySummaryDto>> GetMyCommunitiesSafeAsync(int maxResultCount)
    {
        if (!CurrentUser.IsAuthenticated || !CurrentUser.Id.HasValue)
        {
            return new List<HomeCommunitySummaryDto>();
        }

        try
        {
            var userId = CurrentUser.GetId();
            var memberships = await _memberRepository.GetListAsync(m => m.UserId == userId);
            var communityIds = memberships.Select(m => m.CommunityId).Distinct().ToList();

            if (!communityIds.Any())
            {
                return new List<HomeCommunitySummaryDto>();
            }

            var communities = await _communityRepository.GetListAsync(c => communityIds.Contains(c.Id));
            communities = communities
                .OrderByDescending(c => c.CreationTime)
                .Take(maxResultCount)
                .ToList();

            if (!communities.Any())
            {
                return new List<HomeCommunitySummaryDto>();
            }

            var selectedIds = communities.Select(c => c.Id).ToList();
            var memberCounts = (await _memberRepository.GetListAsync(m => selectedIds.Contains(m.CommunityId)))
                .GroupBy(m => m.CommunityId)
                .ToDictionary(g => g.Key, g => g.Count());

            var courseIds = communities
                .Where(c => c.CourseId.HasValue)
                .Select(c => c.CourseId!.Value)
                .Distinct()
                .ToList();
            var communityCourses = courseIds.Any()
                ? await _courseRepository.GetListAsync(c => courseIds.Contains(c.Id))
                : new List<Course>();
            var communityCourseMap = communityCourses.ToDictionary(c => c.Id, c => c.Name);

            return communities.Select(c => new HomeCommunitySummaryDto
            {
                Id = c.Id,
                Name = c.Name,
                CourseName = c.CourseId.HasValue
                    ? communityCourseMap.GetValueOrDefault(c.CourseId.Value, string.Empty)
                    : string.Empty,
                MemberCount = memberCounts.GetValueOrDefault(c.Id, 0)
            }).ToList();
        }
        catch (Exception ex)
        {
            Logger.LogWarning(ex, "Failed to load dashboard communities for user {UserId}", CurrentUser.Id);
            return new List<HomeCommunitySummaryDto>();
        }
    }
}
