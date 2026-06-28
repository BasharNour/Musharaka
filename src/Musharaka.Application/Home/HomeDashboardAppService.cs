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
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Identity;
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
    private readonly ICommunityAppService _communityAppService;

    public HomeDashboardAppService(
        IRepository<Question, Guid> questionRepository,
        IRepository<Answer, Guid> answerRepository,
        IRepository<Course, Guid> courseRepository,
        IRepository<Tag, Guid> tagRepository,
        IRepository<QuestionTag> questionTagRepository,
        IRepository<UserReputation, Guid> reputationRepository,
        ICommunityAppService communityAppService)
    {
        _questionRepository = questionRepository;
        _answerRepository = answerRepository;
        _courseRepository = courseRepository;
        _tagRepository = tagRepository;
        _questionTagRepository = questionTagRepository;
        _reputationRepository = reputationRepository;
        _communityAppService = communityAppService;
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

        var myCommunities = await GetMyCommunitiesSafeAsync(5);

        var totalQuestionsTask = _questionRepository.GetCountAsync();
        var totalAnswersTask = _answerRepository.GetCountAsync();
        var totalCoursesTask = _courseRepository.GetCountAsync();
        var totalTagsTask = _tagRepository.GetCountAsync();
        await Task.WhenAll(totalQuestionsTask, totalAnswersTask, totalCoursesTask, totalTagsTask);

        return new HomeDashboardDto
        {
            TotalQuestions = (int)await totalQuestionsTask,
            TotalAnswers = (int)await totalAnswersTask,
            TotalCourses = (int)await totalCoursesTask,
            TotalTags = (int)await totalTagsTask,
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
            return await _communityAppService.GetMyCommunitiesForDashboardAsync(maxResultCount);
        }
        catch (Exception ex)
        {
            Logger.LogWarning(ex, "Failed to load dashboard communities for user {UserId}", CurrentUser.Id);
            return new List<HomeCommunitySummaryDto>();
        }
    }
}
