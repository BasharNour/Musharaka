using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Musharaka.Answers;
using Musharaka.Comments;
using Musharaka.Courses;
using Musharaka.Permissions;
using Musharaka.Reputation;
using Musharaka.Tags;
using Musharaka.Votes;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Identity;

namespace Musharaka.Questions;

[Authorize(MusharakaPermissions.Questions.Default)]
public class QuestionAppService : MusharakaAppService, IQuestionAppService
{
    private readonly IQuestionRepository _questionRepository;
    private readonly IRepository<Answer, Guid> _answerRepository;
    private readonly IRepository<Comment, Guid> _commentRepository;
    private readonly IRepository<Vote, Guid> _voteRepository;
    private readonly IRepository<Course, Guid> _courseRepository;
    private readonly IRepository<Tag, Guid> _tagRepository;
    private readonly ReputationManager _reputationManager;
    private readonly IIdentityUserRepository _identityUserRepository;
    private readonly IPermissionChecker _permissionChecker;

    public QuestionAppService(
        IQuestionRepository questionRepository,
        IRepository<Answer, Guid> answerRepository,
        IRepository<Comment, Guid> commentRepository,
        IRepository<Vote, Guid> voteRepository,
        IRepository<Course, Guid> courseRepository,
        IRepository<Tag, Guid> tagRepository,
        ReputationManager reputationManager,
        IIdentityUserRepository identityUserRepository,
        IPermissionChecker permissionChecker)
    {
        _questionRepository = questionRepository;
        _answerRepository = answerRepository;
        _commentRepository = commentRepository;
        _voteRepository = voteRepository;
        _courseRepository = courseRepository;
        _tagRepository = tagRepository;
        _reputationManager = reputationManager;
        _identityUserRepository = identityUserRepository;
        _permissionChecker = permissionChecker;
    }

    public async Task<QuestionDto> GetAsync(Guid id)
    {
        var question = await _questionRepository.GetWithTagsAsync(id);
        return await ToDtoAsync(question);
    }

    public async Task<PagedResultDto<QuestionDto>> GetListAsync(QuestionListFilterDto input)
    {
        var sorting = input.Sorting.IsNullOrWhiteSpace() ? "CreationTime desc" : input.Sorting;

        var questions = await _questionRepository.GetPagedListWithTagsAsync(
            input.SkipCount,
            input.MaxResultCount,
            sorting,
            input.Filter,
            input.CourseId,
            input.TagId,
            input.Status);

        var totalCount = await _questionRepository.GetCountAsync(
            input.Filter,
            input.CourseId,
            input.TagId,
            input.Status);

        var courseIds = questions.Select(q => q.CourseId).Distinct().ToList();
        var courses = courseIds.Any()
            ? await _courseRepository.GetListAsync(c => courseIds.Contains(c.Id))
            : new List<Course>();
        var courseNameMap = courses.ToDictionary(c => c.Id, c => c.Name);

        var tagIds = questions.SelectMany(q => q.Tags).Select(t => t.TagId).Distinct().ToList();
        var tags = tagIds.Any()
            ? await _tagRepository.GetListAsync(t => tagIds.Contains(t.Id))
            : new List<Tag>();
        var tagNameMap = tags.ToDictionary(t => t.Id, t => t.Name);

        var isAdmin = await IsAdminAsync();
        var userMap = await BuildUserNameMapAsync(questions.Select(q => q.CreatorId));

        return new PagedResultDto<QuestionDto>(
            totalCount,
            questions.Select(q => ToDto(q, courseNameMap, tagNameMap, userMap, isAdmin)).ToList()
        );
    }

    [Authorize(MusharakaPermissions.Questions.Create)]
    public async Task<QuestionDto> CreateAsync(CreateUpdateQuestionDto input)
    {
        var id = GuidGenerator.Create();
        var question = new Question(id)
        {
            Title = input.Title,
            Body = input.Body,
            CourseId = input.CourseId,
            Status = input.Status,
            ViewCount = 0
        };

        question.SetTags(input.TagIds ?? new List<Guid>());
        await _questionRepository.InsertAsync(question);
        if (CurrentUser.Id.HasValue)
        {
            await _reputationManager.AwardFirstQuestionAsync(CurrentUser.Id.Value);
        }

        return await ToDtoAsync(question);
    }

    [Authorize(MusharakaPermissions.Questions.Edit)]
    public async Task<QuestionDto> UpdateAsync(Guid id, CreateUpdateQuestionDto input)
    {
        var question = await _questionRepository.GetWithTagsAsync(id);
        await EnsureCreatorOrAdminAsync(question.CreatorId);

        question.Title = input.Title;
        question.Body = input.Body;
        question.CourseId = input.CourseId;
        question.Status = input.Status;
        question.SetTags(input.TagIds ?? new List<Guid>());

        await _questionRepository.UpdateAsync(question);
        return await ToDtoAsync(question);
    }

    [Authorize(MusharakaPermissions.Questions.Delete)]
    public async Task DeleteAsync(Guid id)
    {
        var question = await _questionRepository.GetAsync(id);
        await EnsureCreatorOrAdminAsync(question.CreatorId);

        await _commentRepository.DeleteAsync(c => c.QuestionId == id);

        var answers = await _answerRepository.GetListAsync(a => a.QuestionId == id);
        var answerIds = answers.Select(a => a.Id).ToList();
        if (answerIds.Any())
        {
            await _commentRepository.DeleteAsync(c => c.AnswerId.HasValue && answerIds.Contains(c.AnswerId.Value));
            await _voteRepository.DeleteAsync(v => v.AnswerId.HasValue && answerIds.Contains(v.AnswerId.Value));
        }

        await _voteRepository.DeleteAsync(v => v.QuestionId == id);
        await _questionRepository.DeleteAsync(id);
    }

    private async Task<QuestionDto> ToDtoAsync(Question question)
    {
        var course = await _courseRepository.GetAsync(question.CourseId);

        var tagIds = question.Tags.Select(t => t.TagId).ToList();
        var tags = tagIds.Any()
            ? await _tagRepository.GetListAsync(t => tagIds.Contains(t.Id))
            : new List<Tag>();

        var isAdmin = await IsAdminAsync();
        var userMap = await BuildUserNameMapAsync(new[] { question.CreatorId });

        return ToDto(
            question,
            new Dictionary<Guid, string> { { course.Id, course.Name } },
            tags.ToDictionary(t => t.Id, t => t.Name),
            userMap,
            isAdmin
        );
    }

    private QuestionDto ToDto(
        Question question,
        Dictionary<Guid, string> courseNameMap,
        Dictionary<Guid, string> tagNameMap,
        Dictionary<Guid, string> userMap,
        bool isAdmin)
    {
        var isOwner = question.CreatorId.HasValue && question.CreatorId == CurrentUser.Id;
        var canManage = isOwner || isAdmin;

        return new QuestionDto
        {
            Id = question.Id,
            Title = question.Title,
            Body = question.Body,
            CourseId = question.CourseId,
            CourseName = courseNameMap.GetValueOrDefault(question.CourseId, string.Empty),
            Status = question.Status,
            ViewCount = question.ViewCount,
            TagIds = question.Tags.Select(t => t.TagId).ToList(),
            TagNames = question.Tags.Select(t => tagNameMap.GetValueOrDefault(t.TagId, string.Empty)).ToList(),
            CreationTime = question.CreationTime,
            CreatorId = question.CreatorId,
            LastModificationTime = question.LastModificationTime,
            LastModifierId = question.LastModifierId,
            AuthorName = question.CreatorId.HasValue
                ? userMap.GetValueOrDefault(question.CreatorId.Value, "Unknown")
                : "Unknown",
            CanEdit = canManage,
            CanDelete = canManage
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
