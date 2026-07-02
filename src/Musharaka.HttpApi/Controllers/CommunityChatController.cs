using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Musharaka.Communities;
using Musharaka.Permissions;
using Volo.Abp.Content;

namespace Musharaka.Controllers;

[Route("api/app/community-chat")]
[Authorize(MusharakaPermissions.Communities.Default)]
public class CommunityChatController : MusharakaController
{
    private readonly ICommunityChatAppService _communityChatAppService;

    public CommunityChatController(ICommunityChatAppService communityChatAppService)
    {
        _communityChatAppService = communityChatAppService;
    }

    [HttpGet("attachments/{attachmentId}/download")]
    public Task<IRemoteStreamContent> DownloadAttachmentAsync(Guid attachmentId)
    {
        return _communityChatAppService.DownloadAttachmentAsync(attachmentId);
    }
}
