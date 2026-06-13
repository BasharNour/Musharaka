using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Musharaka.Communities;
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

    public CommunityChannelDto SelectedChannel { get; set; }

    private readonly ICommunityAppService _communityAppService;

    public DetailModel(ICommunityAppService communityAppService)
    {
        _communityAppService = communityAppService;
    }

    public async Task OnGetAsync()
    {
        Community = await _communityAppService.GetAsync(Id);
        Members = await _communityAppService.GetMembersAsync(Id);
        Channels = await _communityAppService.GetChannelsAsync(Id);
        Resources = await _communityAppService.GetResourcesAsync(Id);
        RelatedQuestions = await _communityAppService.GetRelatedQuestionsAsync(Id);

        SelectedChannel = ChannelId.HasValue
            ? Channels.FirstOrDefault(c => c.Id == ChannelId.Value)
            : Channels.FirstOrDefault();

        if (Community.IsMember && SelectedChannel != null)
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
}
