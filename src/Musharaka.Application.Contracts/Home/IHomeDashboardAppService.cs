using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace Musharaka.Home;

public class HomeDashboardDto
{
    public int TotalQuestions { get; set; }

    public int TotalAnswers { get; set; }

    public int TotalCourses { get; set; }

    public int TotalTags { get; set; }

    public int? MyReputationScore { get; set; }

    public List<HomeQuestionSummaryDto> RecentQuestions { get; set; } = new();

    public List<HomeUserSummaryDto> TopUsers { get; set; } = new();

    public List<HomeTagSummaryDto> TrendingTags { get; set; } = new();

    public List<HomeCommunitySummaryDto> MyCommunities { get; set; } = new();
}

public class HomeCommunitySummaryDto : EntityDto<Guid>
{
    public string Name { get; set; }

    public string CourseName { get; set; }

    public int MemberCount { get; set; }
}

public class HomeQuestionSummaryDto : EntityDto<Guid>
{
    public string Title { get; set; }

    public string CourseName { get; set; }

    public int ViewCount { get; set; }

    public DateTime CreationTime { get; set; }
}

public class HomeUserSummaryDto
{
    public Guid UserId { get; set; }

    public string UserName { get; set; }

    public int ReputationScore { get; set; }
}

public class HomeTagSummaryDto : EntityDto<Guid>
{
    public string Name { get; set; }

    public int QuestionCount { get; set; }
}

public interface IHomeDashboardAppService : IApplicationService
{
    Task<HomeDashboardDto> GetAsync();
}
