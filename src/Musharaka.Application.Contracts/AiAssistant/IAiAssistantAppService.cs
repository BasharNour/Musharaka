using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace Musharaka.AiAssistant;

public class AiAssistantRequestDto
{
    public string Prompt { get; set; }
}

public class AiAssistantResponseDto
{
    public string Reply { get; set; }

    public List<string> SuggestedPrompts { get; set; } = new();

    public bool IsRuleBased { get; set; }
}

public interface IAiAssistantAppService : IApplicationService
{
    Task<AiAssistantResponseDto> AskAsync(AiAssistantRequestDto input);

    Task<List<string>> GetSuggestedPromptsAsync();
}
