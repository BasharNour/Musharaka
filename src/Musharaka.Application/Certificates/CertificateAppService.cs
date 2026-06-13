using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Musharaka.Communities;
using Musharaka.Permissions;
using Musharaka.Profile;
using Volo.Abp.Application.Services;
using Volo.Abp.Authorization;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Users;

namespace Musharaka.Certificates;

[Authorize(MusharakaPermissions.Certificates.Default)]
public class CertificateAppService : ApplicationService, ICertificateAppService
{
    private const int MinimumReputation = 50;
    private const int MinimumAnswers = 3;

    private readonly IProfileAppService _profileAppService;
    private readonly IRepository<StudyCommunityMember> _communityMemberRepository;

    public CertificateAppService(
        IProfileAppService profileAppService,
        IRepository<StudyCommunityMember> communityMemberRepository)
    {
        _profileAppService = profileAppService;
        _communityMemberRepository = communityMemberRepository;
    }

    public async Task<CertificateDto> GetMyCertificateAsync()
    {
        if (!CurrentUser.IsAuthenticated)
        {
            throw new AbpAuthorizationException();
        }

        var profile = await _profileAppService.GetMyProfileAsync();
        var communitiesJoined = await _communityMemberRepository.CountAsync(m => m.UserId == CurrentUser.GetId());

        var isEligible = profile.ReputationScore >= MinimumReputation &&
                         profile.AnswersCount >= MinimumAnswers;

        var hasCommunityBuilder = communitiesJoined >= 1;

        var level = profile.ReputationScore switch
        {
            >= 100 => "Expert Contributor",
            >= 75 => "Advanced Scholar",
            >= 50 => "Active Learner",
            _ => "Emerging Member"
        };

        return new CertificateDto
        {
            UserId = profile.UserId,
            UserName = profile.UserName,
            Title = hasCommunityBuilder
                ? "Musharaka Community Builder Certificate"
                : "Musharaka Community Certificate",
            Level = level,
            ReputationScore = profile.ReputationScore,
            QuestionsCount = profile.QuestionsCount,
            AnswersCount = profile.AnswersCount,
            AcceptedAnswersCount = profile.AcceptedAnswersCount,
            Badges = profile.Badges.Select(b => b.ToString()).ToList(),
            IsEligible = isEligible,
            EligibilityMessage = isEligible
                ? "You have earned this certificate based on your community contributions."
                : $"Earn at least {MinimumReputation} reputation points and {MinimumAnswers} answers to unlock your certificate.",
            CommunitiesJoinedCount = (int)communitiesJoined,
            HasCommunityBuilderCertificate = hasCommunityBuilder,
            CommunityBuilderMessage = hasCommunityBuilder
                ? $"You have joined {communitiesJoined} study communit{(communitiesJoined == 1 ? "y" : "ies")} — thank you for building Musharaka together."
                : "Join at least one study community to earn the Community Builder recognition on your certificate.",
            IssuedAt = Clock.Now
        };
    }
}
