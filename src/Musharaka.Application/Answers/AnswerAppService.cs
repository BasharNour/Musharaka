using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Musharaka.Comments;
using Musharaka.Permissions;
using Musharaka.Questions;
using Musharaka.Reputation;
using Musharaka.Votes;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Identity;

namespace Musharaka.Answers;

[Authorize(MusharakaPermissions.Answers.Default)]
public class AnswerAppService : MusharakaAppService, IAnswerAppService
{
    private readonly IRepository<Answer, Guid> _answerRepository;
    private readonly IRepository<Comment, Guid> _commentRepository;
    private readonly IRepository<Vote, Guid> _voteRepository;
    private readonly IQuestionRepository _questionRepository;
    private readonly ReputationManager _reputationManager;
    private readonly IIdentityUserRepository _identityUserRepository;
    private readonly IPermissionChecker _permissionChecker;

    public AnswerAppService(
        IRepository<Answer, Guid> answerRepository,
        IRepository<Comment, Guid> commentRepository,
        IRepository<Vote, Guid> voteRepository,
        IQuestionRepository questionRepository,
        ReputationManager reputationManager,
        IIdentityUserRepository identityUserRepository,
        IPermissionChecker permissionChecker)
    {
        _answerRepository = answerRepository;
        _commentRepository = commentRepository;
        _voteRepository = voteRepository;
        _questionRepository = questionRepository;
        _reputationManager = reputationManager;
        _identityUserRepository = identityUserRepository;
        _permissionChecker = permissionChecker;
    }

    public async Task<AnswerDto> GetAsync(Guid id)
    {
        var answer = await _answerRepository.GetAsync(id);
        return await ToDtoAsync(answer);
    }

    public async Task<PagedResultDto<AnswerDto>> GetListAsync(PagedAndSortedResultRequestDto input)
    {
        var queryable = await _answerRepository.GetQueryableAsync();
        var query = queryable
            .OrderBy(input.Sorting.IsNullOrWhiteSpace() ? "CreationTime desc" : input.Sorting)
            .Skip(input.SkipCount)
            .Take(input.MaxResultCount);

        var answers = await AsyncExecuter.ToListAsync(query);
        var totalCount = await AsyncExecuter.CountAsync(queryable);

        var dtos = new List<AnswerDto>();
        foreach (var answer in answers)
        {
            dtos.Add(await ToDtoAsync(answer));
        }

        return new PagedResultDto<AnswerDto>(totalCount, dtos);
    }

    public async Task<List<AnswerDto>> GetListByQuestionIdAsync(Guid questionId)
    {
        var question = await _questionRepository.GetAsync(questionId);
        var answers = await _answerRepository.GetListAsync(a => a.QuestionId == questionId);
        var isAdmin = await IsAdminAsync();
        var userMap = await BuildUserNameMapAsync(answers.Select(a => a.CreatorId));

        return answers
            .OrderByDescending(a => a.IsAccepted)
            .ThenBy(a => a.CreationTime)
            .Select(answer => ToDto(answer, question.CreatorId, userMap, isAdmin))
            .ToList();
    }

    [Authorize(MusharakaPermissions.Answers.Create)]
    public async Task<AnswerDto> CreateAsync(CreateUpdateAnswerDto input)
    {
        var answer = new Answer
        {
            QuestionId = input.QuestionId,
            Body = input.Body,
            IsAccepted = false
        };

        await _answerRepository.InsertAsync(answer);
        if (CurrentUser.Id.HasValue)
        {
            await _reputationManager.AwardFirstAnswerAsync(CurrentUser.Id.Value);
        }

        return await ToDtoAsync(answer);
    }

    [Authorize(MusharakaPermissions.Answers.Edit)]
    public async Task<AnswerDto> UpdateAsync(Guid id, CreateUpdateAnswerDto input)
    {
        var answer = await _answerRepository.GetAsync(id);
        await EnsureCreatorOrAdminAsync(answer.CreatorId);

        answer.QuestionId = input.QuestionId;
        answer.Body = input.Body;

        await _answerRepository.UpdateAsync(answer);
        return await ToDtoAsync(answer);
    }

    [Authorize(MusharakaPermissions.Answers.Delete)]
    public async Task DeleteAsync(Guid id)
    {
        var answer = await _answerRepository.GetAsync(id);
        await EnsureCreatorOrAdminAsync(answer.CreatorId);
        var hasOtherAcceptedAnswer = answer.IsAccepted && await _answerRepository.AnyAsync(a =>
            a.QuestionId == answer.QuestionId &&
            a.Id != answer.Id &&
            a.IsAccepted);

        await _commentRepository.DeleteAsync(c => c.AnswerId == id);
        await _voteRepository.DeleteAsync(v => v.AnswerId == id);
        await _answerRepository.DeleteAsync(id);

        if (answer.IsAccepted)
        {
            if (!hasOtherAcceptedAnswer)
            {
                var question = await _questionRepository.GetAsync(answer.QuestionId);
                question.Status = QuestionStatus.Open;
                await _questionRepository.UpdateAsync(question);
            }
        }
    }

    [Authorize(MusharakaPermissions.Answers.Accept)]
    public async Task<AnswerDto> AcceptAnswerAsync(Guid answerId)
    {
        var selectedAnswer = await _answerRepository.GetAsync(answerId);
        var question = await _questionRepository.GetAsync(selectedAnswer.QuestionId);
        await EnsureQuestionOwnerOrAdminAsync(question.CreatorId);
        var wasAlreadyAccepted = selectedAnswer.IsAccepted;
        var answers = await _answerRepository.GetListAsync(a => a.QuestionId == selectedAnswer.QuestionId);

        foreach (var answer in answers)
        {
            answer.IsAccepted = answer.Id == selectedAnswer.Id;
            await _answerRepository.UpdateAsync(answer);
        }

        question.Status = QuestionStatus.Answered;
        await _questionRepository.UpdateAsync(question);

        if (!wasAlreadyAccepted)
        {
            await _reputationManager.AwardAcceptedAnswerAsync(selectedAnswer.Id);
        }

        return await ToDtoAsync(selectedAnswer);
    }

    private async Task<AnswerDto> ToDtoAsync(Answer answer)
    {
        var question = await _questionRepository.GetAsync(answer.QuestionId);
        var isAdmin = await IsAdminAsync();
        var userMap = await BuildUserNameMapAsync(new[] { answer.CreatorId });
        return ToDto(answer, question.CreatorId, userMap, isAdmin);
    }

    private AnswerDto ToDto(
        Answer answer,
        Guid? questionCreatorId,
        Dictionary<Guid, string> userMap,
        bool isAdmin)
    {
        var isOwner = answer.CreatorId.HasValue && answer.CreatorId == CurrentUser.Id;
        var canManage = isOwner || isAdmin;
        var isQuestionOwner = questionCreatorId.HasValue && questionCreatorId == CurrentUser.Id;

        return new AnswerDto
        {
            Id = answer.Id,
            QuestionId = answer.QuestionId,
            Body = answer.Body,
            IsAccepted = answer.IsAccepted,
            CreationTime = answer.CreationTime,
            CreatorId = answer.CreatorId,
            LastModificationTime = answer.LastModificationTime,
            LastModifierId = answer.LastModifierId,
            AuthorName = answer.CreatorId.HasValue
                ? userMap.GetValueOrDefault(answer.CreatorId.Value, "Unknown")
                : "Unknown",
            CanEdit = canManage,
            CanDelete = canManage,
            CanAccept = isQuestionOwner || isAdmin
        };
    }

    private async Task<bool> IsAdminAsync()
    {
        return await _permissionChecker.IsGrantedAsync(MusharakaPermissions.Dashboard.Default);
    }

    private async Task<Dictionary<Guid, string>> BuildUserNameMapAsync(IEnumerable<Guid?> creatorIds)
    {
        var ids = creatorIds.Where(id => id.HasValue).Select(id => id!.Value).Distinct().ToList();
        if (!ids.Any())
        {
            return new Dictionary<Guid, string>();
        }

        var users = await _identityUserRepository.GetListByIdsAsync(ids);
        return users.ToDictionary(u => u.Id, u => u.UserName ?? string.Empty);
    }
}
