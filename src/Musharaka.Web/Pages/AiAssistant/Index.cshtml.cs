using System.Collections.Generic;
using System.Threading.Tasks;
using Musharaka.AiAssistant;

namespace Musharaka.Web.Pages.AiAssistant;

public class IndexModel : MusharakaPageModel
{
    public List<string> SuggestedPrompts { get; set; } = new();

    private readonly IAiAssistantAppService _aiAssistantAppService;

    public IndexModel(IAiAssistantAppService aiAssistantAppService)
    {
        _aiAssistantAppService = aiAssistantAppService;
    }

    public async Task OnGetAsync()
    {
        SuggestedPrompts = await _aiAssistantAppService.GetSuggestedPromptsAsync();
    }
}
