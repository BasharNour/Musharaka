using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Musharaka.Permissions;
using Volo.Abp;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Identity;

namespace Musharaka.Comments;

[Authorize(MusharakaPermissions.Comments.Default)]
public class CommentAppService : MusharakaAppService, ICommentAppService
{
    private readonly IRepository<Comment, Guid> _commentRepository;
    private readonly IIdentityUserRepository _identityUserRepository;
    private readonly IPermissionChecker _permissionChecker;

    public CommentAppService(
        IRepository<Comment, Guid> commentRepository,
        IIdentityUserRepository identityUserRepository,
        IPermissionChecker permissionChecker)
    {
        _commentRepository = commentRepository;
        _identityUserRepository = identityUserRepository;
        _permissionChecker = permissionChecker;
    }

    public async Task<CommentDto> GetAsync(Guid id)
    {
        var comment = await _commentRepository.GetAsync(id);
        return (await MapToDtosAsync(new List<Comment> { comment })).Single();
    }

    public async Task<List<CommentDto>> GetListByQuestionIdAsync(Guid questionId)
    {
        var comments = await _commentRepository.GetListAsync(c => c.QuestionId == questionId);
        return await MapToDtosAsync(
            comments.OrderBy(c => c.CreationTime).ToList()
        );
    }

    public async Task<List<CommentDto>> GetListByAnswerIdAsync(Guid answerId)
    {
        var comments = await _commentRepository.GetListAsync(c => c.AnswerId == answerId);
        return await MapToDtosAsync(
            comments.OrderBy(c => c.CreationTime).ToList()
        );
    }

    [Authorize(MusharakaPermissions.Comments.Create)]
    public async Task<CommentDto> CreateForQuestionAsync(Guid questionId, CreateUpdateCommentDto input)
    {
        var comment = new Comment
        {
            Body = input.Body,
            QuestionId = questionId,
            AnswerId = null
        };

        ValidateCommentBody(input.Body);
        ValidateCommentTarget(comment.QuestionId, comment.AnswerId);
        await _commentRepository.InsertAsync(comment);
        return (await MapToDtosAsync(new List<Comment> { comment })).Single();
    }

    [Authorize(MusharakaPermissions.Comments.Create)]
    public async Task<CommentDto> CreateForAnswerAsync(Guid answerId, CreateUpdateCommentDto input)
    {
        var comment = new Comment
        {
            Body = input.Body,
            QuestionId = null,
            AnswerId = answerId
        };

        ValidateCommentBody(input.Body);
        ValidateCommentTarget(comment.QuestionId, comment.AnswerId);
        await _commentRepository.InsertAsync(comment);
        return (await MapToDtosAsync(new List<Comment> { comment })).Single();
    }

    [Authorize(MusharakaPermissions.Comments.Edit)]
    public async Task<CommentDto> UpdateAsync(Guid id, CreateUpdateCommentDto input)
    {
        var comment = await _commentRepository.GetAsync(id);
        await EnsureCreatorOrAdminAsync(comment.CreatorId);
        ValidateCommentBody(input.Body);
        comment.Body = input.Body;
        ValidateCommentTarget(comment.QuestionId, comment.AnswerId);
        await _commentRepository.UpdateAsync(comment);
        return (await MapToDtosAsync(new List<Comment> { comment })).Single();
    }

    [Authorize(MusharakaPermissions.Comments.Delete)]
    public async Task DeleteAsync(Guid id)
    {
        var comment = await _commentRepository.GetAsync(id);
        await EnsureCreatorOrAdminAsync(comment.CreatorId);
        await _commentRepository.DeleteAsync(id);
    }

    private static void ValidateCommentTarget(Guid? questionId, Guid? answerId)
    {
        if (questionId.HasValue == answerId.HasValue)
        {
            throw new UserFriendlyException("A comment must target either a question or an answer.");
        }
    }

    private static void ValidateCommentBody(string body)
    {
        if (string.IsNullOrWhiteSpace(body))
        {
            throw new UserFriendlyException("Comment body cannot be empty.");
        }
    }

    private async Task<List<CommentDto>> MapToDtosAsync(List<Comment> comments)
    {
        if (!comments.Any())
        {
            return new List<CommentDto>();
        }

        var isAdmin = await IsAdminAsync();
        var userMap = await BuildUserNameMapAsync(comments.Select(c => c.CreatorId));

        return comments.Select(comment =>
        {
            var isOwner = comment.CreatorId.HasValue && comment.CreatorId == CurrentUser.Id;
            var canManage = isOwner || isAdmin;

            return new CommentDto
            {
                Id = comment.Id,
                Body = comment.Body,
                QuestionId = comment.QuestionId,
                AnswerId = comment.AnswerId,
                CreationTime = comment.CreationTime,
                CreatorId = comment.CreatorId,
                LastModificationTime = comment.LastModificationTime,
                LastModifierId = comment.LastModifierId,
                AuthorName = comment.CreatorId.HasValue
                    ? userMap.GetValueOrDefault(comment.CreatorId.Value, "Unknown")
                    : "Unknown",
                CanEdit = canManage,
                CanDelete = canManage
            };
        }).ToList();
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
