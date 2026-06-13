using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace Musharaka.Certificates;

public class CertificateDto
{
    public Guid UserId { get; set; }

    public string UserName { get; set; }

    public string Title { get; set; }

    public string Level { get; set; }

    public int ReputationScore { get; set; }

    public int QuestionsCount { get; set; }

    public int AnswersCount { get; set; }

    public int AcceptedAnswersCount { get; set; }

    public List<string> Badges { get; set; } = new();

    public bool IsEligible { get; set; }

    public string EligibilityMessage { get; set; }

    public int CommunitiesJoinedCount { get; set; }

    public bool HasCommunityBuilderCertificate { get; set; }

    public string CommunityBuilderMessage { get; set; }

    public DateTime IssuedAt { get; set; }
}

public interface ICertificateAppService : IApplicationService
{
    Task<CertificateDto> GetMyCertificateAsync();

    Task<AchievementsPageDto> GetMyAchievementsAsync();

    Task<AchievementsAdminDto> GetAdminDashboardAsync();
}
