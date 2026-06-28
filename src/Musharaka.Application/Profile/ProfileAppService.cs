using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Musharaka.Answers;
using Musharaka.Comments;
using Musharaka.Data;
using Musharaka.Permissions;
using Musharaka.Questions;
using Musharaka.Reputation;
using Volo.Abp.Application.Services;
using Volo.Abp.Authorization;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Identity;
using Volo.Abp.Users;

namespace Musharaka.Profile;

[Authorize(MusharakaPermissions.Profile.Default)]
public class ProfileAppService : ApplicationService, IProfileAppService
{
    private readonly ReputationManager _reputationManager;
    private readonly IIdentityUserRepository _identityUserRepository;
    private readonly IdentityUserManager _userManager;
    private readonly IRepository<Question, Guid> _questionRepository;
    private readonly IRepository<Answer, Guid> _answerRepository;
    private readonly IRepository<Comment, Guid> _commentRepository;

    public ProfileAppService(
        ReputationManager reputationManager,
        IIdentityUserRepository identityUserRepository,
        IdentityUserManager userManager,
        IRepository<Question, Guid> questionRepository,
        IRepository<Answer, Guid> answerRepository,
        IRepository<Comment, Guid> commentRepository)
    {
        _reputationManager = reputationManager;
        _identityUserRepository = identityUserRepository;
        _userManager = userManager;
        _questionRepository = questionRepository;
        _answerRepository = answerRepository;
        _commentRepository = commentRepository;
    }

    public async Task<ProfileDto> GetMyProfileAsync()
    {
        if (!CurrentUser.IsAuthenticated)
        {
            throw new AbpAuthorizationException();
        }

        return await BuildProfileAsync(CurrentUser.GetId());
    }

    public async Task<ProfileDto> GetUserProfileAsync(Guid userId)
    {
        return await BuildProfileAsync(userId);
    }

    private async Task<ProfileDto> BuildProfileAsync(Guid userId)
    {
        var reputation = await _reputationManager.GetReputationAsync(userId);

        var user = await _identityUserRepository.FindAsync(userId);

        var questionsCount = await _questionRepository.CountAsync(q => q.CreatorId == userId);
        var answersCount = await _answerRepository.CountAsync(a => a.CreatorId == userId);
        var acceptedAnswersCount = await _answerRepository.CountAsync(a => a.CreatorId == userId && a.IsAccepted);
        var commentsCount = await _commentRepository.CountAsync(c => c.CreatorId == userId);

        var dto = new ProfileDto
        {
            UserId = userId,
            UserName = user?.UserName ?? string.Empty,
            ReputationScore = reputation.Score,
            Badges = reputation.Badges,
            QuestionsCount = (int)questionsCount,
            AnswersCount = (int)answersCount,
            AcceptedAnswersCount = (int)acceptedAnswersCount,
            CommentsCount = (int)commentsCount
        };

        if (user != null && CurrentUser.IsAuthenticated && CurrentUser.GetId() == userId)
        {
            dto.Email = user.Email;
            dto.Name = user.Name;
            dto.Surname = user.Surname;
            dto.PhoneNumber = user.PhoneNumber;
            dto.ConcurrencyStamp = user.ConcurrencyStamp;
            dto.IsExternal = user.IsExternal;
            dto.HasPassword = user.PasswordHash != null;
            dto.IsAdmin = await _userManager.IsInRoleAsync(user, StudentRoleDataSeeder.AdminRoleName);
        }

        return dto;
    }
}
