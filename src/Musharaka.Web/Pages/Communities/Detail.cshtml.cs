using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Musharaka.Communities;
using Musharaka.Courses;
using Musharaka.Questions;

namespace Musharaka.Web.Pages.Communities;

public class DetailModel : MusharakaPageModel
{
    [BindProperty(SupportsGet = true)]
    public Guid Id { get; set; }

    [BindProperty(SupportsGet = true)]
    public Guid? ChannelId { get; set; }

    public CommunityDto Community { get; set; }

    public List<CommunityMemberDto> Members { get; set; } = new();

    public List<CommunityChannelDto> Channels { get; set; } = new();

    public List<CommunityPostDto> Posts { get; set; } = new();

    public List<CommunityResourceDto> Resources { get; set; } = new();

    public List<QuestionDto> RelatedQuestions { get; set; } = new();

    public List<CommunityJoinRequestDto> JoinRequests { get; set; } = new();

    public List<CourseResourceDto> CourseResources { get; set; } = new();

    public List<SelectListItem> Courses { get; set; } = new();

    public CommunityChannelDto SelectedChannel { get; set; }

    private readonly ICommunityAppService _communityAppService;
    private readonly ICourseAppService _courseAppService;
    private readonly ICourseResourceAppService _courseResourceAppService;

    public DetailModel(
        ICommunityAppService communityAppService,
        ICourseAppService courseAppService,
        ICourseResourceAppService courseResourceAppService)
    {
        _communityAppService = communityAppService;
        _courseAppService = courseAppService;
        _courseResourceAppService = courseResourceAppService;
    }

    public async Task OnGetAsync()
    {
        Community = await _communityAppService.GetAsync(Id);
        Members = await _communityAppService.GetMembersAsync(Id);
        Channels = await _communityAppService.GetChannelsAsync(Id);
        Resources = await _communityAppService.GetResourcesAsync(Id);
        RelatedQuestions = await _communityAppService.GetRelatedQuestionsAsync(Id);
        if (Community.CanManage)
        {
            JoinRequests = await _communityAppService.GetJoinRequestsAsync(Id);
        }

        if (Community.CourseId.HasValue)
        {
            CourseResources = await _courseResourceAppService.GetListByCourseIdAsync(Community.CourseId.Value);
        }

        await LoadCoursesAsync();

        SelectedChannel = ChannelId.HasValue
            ? Channels.FirstOrDefault(c => c.Id == ChannelId.Value)
            : Channels.FirstOrDefault();

        if ((Community.IsMember || Community.CanManage) && SelectedChannel != null)
        {
            Posts = await _communityAppService.GetPostsAsync(Id, SelectedChannel.Id);
        }
    }

    public async Task<IActionResult> OnPostJoinAsync(Guid id, string joinCode)
    {
        await _communityAppService.JoinAsync(new JoinCommunityDto
        {
            CommunityId = id,
            JoinCode = joinCode
        });
        return RedirectToPage(new { id });
    }

    public async Task<IActionResult> OnPostLeaveAsync(Guid id)
    {
        await _communityAppService.LeaveAsync(id);
        return RedirectToPage("/Communities/Index");
    }

    private async Task LoadCoursesAsync()
    {
        var courses = await _courseAppService.GetListAsync(new CourseListFilterDto
        {
            MaxResultCount = 100
        });

        Courses = new List<SelectListItem> { new(L["AllCourses"].Value, "") };
        Courses.AddRange(courses.Items.Select(c => new SelectListItem(c.Name, c.Id.ToString())
        {
            Selected = Community?.CourseId == c.Id
        }));
    }
}
