using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Musharaka.Answers;
using Musharaka.Comments;
using Musharaka.Communities;
using Musharaka.Courses;
using Musharaka.Permissions;
using Musharaka.Questions;
using Musharaka.Reputation;
using Musharaka.Tags;
using Musharaka.Votes;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Identity;

namespace Musharaka.Dashboard;

[Authorize(MusharakaPermissions.Dashboard.Default)]
public class DashboardAppService : MusharakaAppService, IDashboardAppService
{
    private const int TopUsersCount = 5;
    private const int RecentQuestionsCount = 5;

    private readonly IIdentityUserRepository _identityUserRepository;
    private readonly IRepository<Course, Guid> _courseRepository;
    private readonly IRepository<Tag, Guid> _tagRepository;
    private readonly IRepository<Question, Guid> _questionRepository;
    private readonly IRepository<Answer, Guid> _answerRepository;
    private readonly IRepository<Comment, Guid> _commentRepository;
    private readonly IRepository<Vote, Guid> _voteRepository;
    private readonly IRepository<UserReputation, Guid> _reputationRepository;
    private readonly IRepository<StudyCommunity, Guid> _communityRepository;
    private readonly IRepository<StudyCommunityMember> _communityMemberRepository;
    private readonly IRepository<CommunityPost, Guid> _communityPostRepository;

    public DashboardAppService(
        IIdentityUserRepository identityUserRepository,
        IRepository<Course, Guid> courseRepository,
        IRepository<Tag, Guid> tagRepository,
        IRepository<Question, Guid> questionRepository,
        IRepository<Answer, Guid> answerRepository,
        IRepository<Comment, Guid> commentRepository,
        IRepository<Vote, Guid> voteRepository,
        IRepository<UserReputation, Guid> reputationRepository,
        IRepository<StudyCommunity, Guid> communityRepository,
        IRepository<StudyCommunityMember> communityMemberRepository,
        IRepository<CommunityPost, Guid> communityPostRepository)
    {
        _identityUserRepository = identityUserRepository;
        _courseRepository = courseRepository;
        _tagRepository = tagRepository;
        _questionRepository = questionRepository;
        _answerRepository = answerRepository;
        _commentRepository = commentRepository;
        _voteRepository = voteRepository;
        _reputationRepository = reputationRepository;
        _communityRepository = communityRepository;
        _communityMemberRepository = communityMemberRepository;
        _communityPostRepository = communityPostRepository;
    }

    public async Task<DashboardDto> GetAsync()
    {
        var totalUsersTask = _identityUserRepository.GetCountAsync();
        var totalCoursesTask = _courseRepository.GetCountAsync();
        var totalTagsTask = _tagRepository.GetCountAsync();
        var totalQuestionsTask = _questionRepository.GetCountAsync();
        var totalAnswersTask = _answerRepository.GetCountAsync();
        var totalCommentsTask = _commentRepository.GetCountAsync();
        var totalVotesTask = _voteRepository.GetCountAsync();
        var totalReputationTask = _reputationRepository.GetCountAsync();
        var totalCommunitiesTask = _communityRepository.GetCountAsync();
        var totalMembersTask = _communityMemberRepository.GetCountAsync();
        var totalPostsTask = _communityPostRepository.GetCountAsync();
        var topUsersTask = GetTopUsersByReputationAsync();
        var recentQuestionsTask = GetRecentQuestionsAsync();

        await Task.WhenAll(
            totalUsersTask,
            totalCoursesTask,
            totalTagsTask,
            totalQuestionsTask,
            totalAnswersTask,
            totalCommentsTask,
            totalVotesTask,
            totalReputationTask,
            totalCommunitiesTask,
            totalMembersTask,
            totalPostsTask,
            topUsersTask,
            recentQuestionsTask);

        return new DashboardDto
        {
            TotalUsers = (int)await totalUsersTask,
            TotalCourses = (int)await totalCoursesTask,
            TotalTags = (int)await totalTagsTask,
            TotalQuestions = (int)await totalQuestionsTask,
            TotalAnswers = (int)await totalAnswersTask,
            TotalComments = (int)await totalCommentsTask,
            TotalVotes = (int)await totalVotesTask,
            TotalReputationRecords = (int)await totalReputationTask,
            TotalCommunities = (int)await totalCommunitiesTask,
            TotalCommunityMembers = (int)await totalMembersTask,
            TotalCommunityPosts = (int)await totalPostsTask,
            TopUsersByReputation = await topUsersTask,
            RecentQuestions = await recentQuestionsTask
        };
    }

    private async Task<List<TopUserDto>> GetTopUsersByReputationAsync()
    {
        var reputationQueryable = await _reputationRepository.GetQueryableAsync();
        var topReputations = await AsyncExecuter.ToListAsync(
            reputationQueryable
                .OrderByDescending(r => r.Score)
                .Take(TopUsersCount));

        var userMap = await BuildUserNameMapAsync(topReputations.Select(r => r.UserId));

        return topReputations
            .Select(reputation => new TopUserDto
            {
                UserId = reputation.UserId,
                UserName = userMap.GetValueOrDefault(reputation.UserId, string.Empty),
                Score = reputation.Score
            })
            .ToList();
    }

    private async Task<List<RecentQuestionDto>> GetRecentQuestionsAsync()
    {
        var questionQueryable = await _questionRepository.GetQueryableAsync();
        var recentQuestions = await AsyncExecuter.ToListAsync(
            questionQueryable
                .OrderByDescending(q => q.CreationTime)
                .Take(RecentQuestionsCount));

        return recentQuestions
            .Select(q => new RecentQuestionDto
            {
                Id = q.Id,
                Title = q.Title,
                Status = q.Status,
                CreationTime = q.CreationTime
            })
            .ToList();
    }
}
