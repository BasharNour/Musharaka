using System.Collections.Generic;

namespace Musharaka.Dashboard;

public class DashboardDto
{
    public int TotalUsers { get; set; }

    public int TotalCourses { get; set; }

    public int TotalTags { get; set; }

    public int TotalQuestions { get; set; }

    public int TotalAnswers { get; set; }

    public int TotalComments { get; set; }

    public int TotalVotes { get; set; }

    public int TotalReputationRecords { get; set; }

    public int TotalCommunities { get; set; }

    public int TotalCommunityMembers { get; set; }

    public int TotalCommunityPosts { get; set; }

    public List<TopUserDto> TopUsersByReputation { get; set; } = new();

    public List<RecentQuestionDto> RecentQuestions { get; set; } = new();
}
