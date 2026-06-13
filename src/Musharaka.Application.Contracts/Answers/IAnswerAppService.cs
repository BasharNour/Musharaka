using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace Musharaka.Answers;

public interface IAnswerAppService :
    ICrudAppService<
        AnswerDto,
        Guid,
        PagedAndSortedResultRequestDto,
        CreateUpdateAnswerDto>
{
    Task<List<AnswerDto>> GetListByQuestionIdAsync(Guid questionId);

    Task<AnswerDto> AcceptAnswerAsync(Guid answerId);
}
