using System;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace Musharaka.Questions;

public interface IQuestionAppService :
    ICrudAppService<
        QuestionDto,
        Guid,
        QuestionListFilterDto,
        CreateUpdateQuestionDto>
{

}
