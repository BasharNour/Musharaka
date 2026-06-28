using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Musharaka.Answers;
using Musharaka.Communities;
using Musharaka.Courses;
using Musharaka.Questions;
using Musharaka.Reputation;
using Musharaka.Tags;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Users;

namespace Musharaka.Home;

[AllowAnonymous]
public class HomeDashboardAppService : MusharakaAppService, IHomeDashboardAppService
{
    private readonly IRepository<Question, Guid> _questionRepository;
    private readonly IRepository<Answer, Guid> _answerRepository;
    private readonly IRepository<Course, Guid> _courseRepository;
    private readonly IRepository<Tag, Guid> _tagRepository;
    private readonly IRepository<QuestionTag> _questionTagRepository;
    private readonly IRepository<UserReputation, Guid> _reputationRepository;
    private readonly IRepository<StudyCommunity, Guid> _communityRepository;
    private readonly IRepository<StudyCommunityMember> _memberRepository;

    public HomeDashboardAppService(
        IRepository<Question, Guid> questionRepository,
        IRepository<Answer, Guid> answerRepository,
        IRepository<Course, Guid> courseRepository,
        IRepository<Tag, Guid> tagRepository,
        IRepository<QuestionTag> questionTagRepository,
        IRepository<UserReputation, Guid> reputationRepository,
        IRepository<StudyCommunity, Guid> communityRepository,
        IRepository<StudyCommunityMember> memberRepository)
    {
        _questionRepository = questionRepository;
        _answerRepository = answerRepository;
        _courseRepository = courseRepository;
        _tagRepository = tagRepository;
        _questionTagRepository = questionTagRepository;
        _reputationRepository = reputationRepository;
        _communityRepository = communityRepository;
        _memberRepository = memberRepository;
    }

    public async Task<HomeDashboardDto> GetAsync()
    {
        var questionQueryable = await _questionRepository.GetQueryableAsync();
        var recentQuestionEntities = await AsyncExecuter.ToListAsync(
            questionQueryable
                .OrderByDescending(q => q.CreationTime)
                .Take(5));

        var courseIds = recentQuestionEntities.Select(q => q.CourseId).Distinct().ToList();
        var courses = courseIds.Any()
            ? await _courseRepository.GetListAsync(c => courseIds.Contains(c.Id))
            : new List<Course>();
        var courseMap = courses.ToDictionary(c => c.Id, c => c.Name);

        var recentQuestions = recentQuestionEntities
            .Select(q => new HomeQuestionSummaryDto
            {
                Id = q.Id,
                Title = q.Title,
                CourseName = courseMap.GetValueOrDefault(q.CourseId, string.Empty),
                ViewCount = q.ViewCount,
                CreationTime = q.CreationTime
            })
            .ToList();

        var reputationQueryable = await _reputationRepository.GetQueryableAsync();
        var topReputations = await AsyncExecuter.ToListAsync(
            reputationQueryable
                .OrderByDescending(r => r.Score)
                .Take(5));

        var userMap = await BuildUserNameMapAsync(topReputations.Select(r => r.UserId));

        var questionTagQueryable = await _questionTagRepository.GetQueryableAsync();
        var tagCounts = await AsyncExecuter.ToListAsync(
            questionTagQueryable
                .GroupBy(qt => qt.TagId)
                .Select(g => new { TagId = g.Key, Count = g.Count() })
                .OrderByDescending(x => x.Count)
                .Take(6));

        var tagIds = tagCounts.Select(x => x.TagId).ToList();
        var tags = tagIds.Any()
            ? await _tagRepository.GetListAsync(t => tagIds.Contains(t.Id))
            : new List<Tag>();
        var tagMap = tags.ToDictionary(t => t.Id, t => t.Name);

        int? myScore = null;
        if (CurrentUser.IsAuthenticated)
        {
            var myReputation = await _reputationRepository.FindAsync(r => r.UserId == CurrentUser.GetId());
            myScore = myReputation?.Score;
        }

        var myCommunities = await GetMyCommunitiesAsync(5);

        var totalQuestions = (int)await _questionRepository.GetCountAsync();
        var totalAnswers = (int)await _answerRepository.GetCountAsync();
        var totalCourses = (int)await _courseRepository.GetCountAsync();
        var totalTags = (int)await _tagRepository.GetCountAsync();

        return new HomeDashboardDto
        {
            TotalQuestions = totalQuestions,
            TotalAnswers = totalAnswers,
            TotalCourses = totalCourses,
            TotalTags = totalTags,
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

    private async Task<List<HomeCommunitySummaryDto>> GetMyCommunitiesAsync(int maxResultCount)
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

        if (!communities.Any())
        {
            return new List<HomeCommunitySummaryDto>();
        }

        var selectedIds = communities.Select(c => c.Id).ToList();
        var memberQueryable = await _memberRepository.GetQueryableAsync();
        var memberCounts = await AsyncExecuter.ToListAsync(
            memberQueryable
                .Where(m => selectedIds.Contains(m.CommunityId))
                .GroupBy(m => m.CommunityId)
                .Select(g => new { CommunityId = g.Key, Count = g.Count() }));
        var memberCountMap = memberCounts.ToDictionary(x => x.CommunityId, x => x.Count);

        var communityCourseIds = communities
            .Where(c => c.CourseId.HasValue)
            .Select(c => c.CourseId!.Value)
            .Distinct()
            .ToList();
        var communityCourses = communityCourseIds.Any()
            ? await _courseRepository.GetListAsync(c => communityCourseIds.Contains(c.Id))
            : new List<Course>();
        var communityCourseMap = communityCourses.ToDictionary(c => c.Id, c => c.Name);

        return communities.Select(c => new HomeCommunitySummaryDto
        {
            Id = c.Id,
            Name = c.Name,
            CourseName = c.CourseId.HasValue
                ? communityCourseMap.GetValueOrDefault(c.CourseId.Value, string.Empty)
                : string.Empty,
            MemberCount = memberCountMap.GetValueOrDefault(c.Id, 0)
        }).ToList();
    }
}
