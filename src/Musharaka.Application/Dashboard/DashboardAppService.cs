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
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Identity;

namespace Musharaka.Dashboard;

[Authorize(MusharakaPermissions.Dashboard.Default)]
public class DashboardAppService : ApplicationService, IDashboardAppService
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
        return new DashboardDto
        {
            TotalUsers = (int)await _identityUserRepository.GetCountAsync(),
            TotalCourses = (int)await _courseRepository.GetCountAsync(),
            TotalTags = (int)await _tagRepository.GetCountAsync(),
            TotalQuestions = (int)await _questionRepository.GetCountAsync(),
            TotalAnswers = (int)await _answerRepository.GetCountAsync(),
            TotalComments = (int)await _commentRepository.GetCountAsync(),
            TotalVotes = (int)await _voteRepository.GetCountAsync(),
            TotalReputationRecords = (int)await _reputationRepository.GetCountAsync(),
            TotalCommunities = (int)await _communityRepository.GetCountAsync(),
            TotalCommunityMembers = (int)await _communityMemberRepository.GetCountAsync(),
            TotalCommunityPosts = (int)await _communityPostRepository.GetCountAsync(),
            TopUsersByReputation = await GetTopUsersByReputationAsync(),
            RecentQuestions = await GetRecentQuestionsAsync()
        };
    }

    private async Task<List<TopUserDto>> GetTopUsersByReputationAsync()
    {
        var reputationQueryable = await _reputationRepository.GetQueryableAsync();
        var topReputations = await AsyncExecuter.ToListAsync(
            reputationQueryable
                .OrderByDescending(r => r.Score)
                .Take(TopUsersCount));

        var result = new List<TopUserDto>();
        foreach (var reputation in topReputations)
        {
            var user = await _identityUserRepository.FindAsync(reputation.UserId);
            result.Add(new TopUserDto
            {
                UserId = reputation.UserId,
                UserName = user?.UserName ?? string.Empty,
                Score = reputation.Score
            });
        }

        return result;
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
