using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Musharaka.Answers;
using Musharaka.Permissions;
using Musharaka.Questions;
using Musharaka.Reputation;
using Volo.Abp;
using Volo.Abp.Application.Services;
using Volo.Abp.Authorization;
using Volo.Abp.Domain.Repositories;

namespace Musharaka.Votes;

[Authorize(MusharakaPermissions.Votes.Default)]
public class VoteAppService : MusharakaAppService, IVoteAppService
{
    private readonly IRepository<Vote, Guid> _voteRepository;
    private readonly IRepository<Question, Guid> _questionRepository;
    private readonly IRepository<Answer, Guid> _answerRepository;
    private readonly ReputationManager _reputationManager;
    private readonly VoteScoreCalculator _voteScoreCalculator;

    public VoteAppService(
        IRepository<Vote, Guid> voteRepository,
        IRepository<Question, Guid> questionRepository,
        IRepository<Answer, Guid> answerRepository,
        ReputationManager reputationManager,
        VoteScoreCalculator voteScoreCalculator)
    {
        _voteRepository = voteRepository;
        _questionRepository = questionRepository;
        _answerRepository = answerRepository;
        _reputationManager = reputationManager;
        _voteScoreCalculator = voteScoreCalculator;
    }

    [Authorize(MusharakaPermissions.Votes.Create)]
    public async Task VoteAsync(VoteInputDto input)
    {
        var userId = CurrentUser.Id;
        if (!userId.HasValue)
        {
            throw new AbpAuthorizationException();
        }

        ValidateVoteInput(input);
        await EnsureNotSelfVoteAsync(input, userId.Value);

        var existingVote = await FindExistingVoteAsync(input, userId.Value);
        if (existingVote == null)
        {
            var vote = new Vote
            {
                QuestionId = input.TargetType == VoteTargetType.Question ? input.QuestionId : null,
                AnswerId = input.TargetType == VoteTargetType.Answer ? input.AnswerId : null,
                UserId = userId.Value,
                TargetType = input.TargetType,
                Value = input.Value
            };

            await _voteRepository.InsertAsync(vote);
            await ApplyReputationDeltaAsync(vote, userId.Value, GetReputationPoints(vote.TargetType, vote.Value));
            return;
        }

        if (existingVote.Value == input.Value)
        {
            var reputationDelta = -GetReputationPoints(existingVote.TargetType, existingVote.Value);
            await _voteRepository.DeleteAsync(existingVote);
            await ApplyReputationDeltaAsync(existingVote, userId.Value, reputationDelta);
            return;
        }

        var delta = GetReputationPoints(input.TargetType, input.Value) -
                    GetReputationPoints(existingVote.TargetType, existingVote.Value);

        existingVote.Value = input.Value;
        await _voteRepository.UpdateAsync(existingVote);
        await ApplyReputationDeltaAsync(existingVote, userId.Value, delta);
    }

    [AllowAnonymous]
    public Task<int> GetQuestionScoreAsync(Guid questionId)
    {
        return _voteScoreCalculator.GetQuestionScoreAsync(questionId);
    }

    [AllowAnonymous]
    public Task<Dictionary<Guid, int>> GetQuestionScoresAsync(IReadOnlyList<Guid> questionIds)
    {
        return _voteScoreCalculator.GetQuestionScoresAsync(questionIds);
    }

    [AllowAnonymous]
    public Task<int> GetAnswerScoreAsync(Guid answerId)
    {
        return _voteScoreCalculator.GetAnswerScoreAsync(answerId);
    }

    [AllowAnonymous]
    public Task<Dictionary<Guid, int>> GetAnswerScoresAsync(IReadOnlyList<Guid> answerIds)
    {
        return _voteScoreCalculator.GetAnswerScoresAsync(answerIds);
    }

    [AllowAnonymous]
    public Task<QuestionPageVoteScoresDto> GetQuestionPageScoresAsync(
        Guid questionId,
        IReadOnlyList<Guid> answerIds)
    {
        return _voteScoreCalculator.GetQuestionPageScoresAsync(questionId, answerIds);
    }

    private async Task ApplyReputationDeltaAsync(Vote vote, Guid voterId, int delta)
    {
        if (vote.TargetType == VoteTargetType.Question && vote.QuestionId.HasValue)
        {
            await _reputationManager.ApplyQuestionVoteAsync(vote.QuestionId.Value, voterId, delta);
            return;
        }

        if (vote.TargetType == VoteTargetType.Answer && vote.AnswerId.HasValue)
        {
            await _reputationManager.ApplyAnswerVoteAsync(vote.AnswerId.Value, voterId, delta);
        }
    }

    private static int GetReputationPoints(VoteTargetType targetType, VoteValue value)
    {
        if (targetType == VoteTargetType.Question)
        {
            return value == VoteValue.Upvote ? 5 : -2;
        }

        return value == VoteValue.Upvote ? 10 : -2;
    }

    private async Task<Vote?> FindExistingVoteAsync(VoteInputDto input, Guid userId)
    {
        if (input.TargetType == VoteTargetType.Question)
        {
            return await _voteRepository.FindAsync(v =>
                v.UserId == userId &&
                v.QuestionId == input.QuestionId);
        }

        return await _voteRepository.FindAsync(v =>
            v.UserId == userId &&
            v.AnswerId == input.AnswerId);
    }

    private async Task EnsureNotSelfVoteAsync(VoteInputDto input, Guid userId)
    {
        if (input.TargetType == VoteTargetType.Question && input.QuestionId.HasValue)
        {
            var question = await _questionRepository.GetAsync(input.QuestionId.Value);
            if (question.CreatorId == userId)
            {
                throw new UserFriendlyException("You cannot vote on your own question.");
            }

            return;
        }

        if (input.TargetType == VoteTargetType.Answer && input.AnswerId.HasValue)
        {
            var answer = await _answerRepository.GetAsync(input.AnswerId.Value);
            if (answer.CreatorId == userId)
            {
                throw new UserFriendlyException("You cannot vote on your own answer.");
            }
        }
    }

    private static void ValidateVoteInput(VoteInputDto input)
    {
        if (input.QuestionId.HasValue && input.AnswerId.HasValue)
        {
            throw new UserFriendlyException("A vote can target either a question or an answer, not both.");
        }

        if (input.TargetType == VoteTargetType.Question && !input.QuestionId.HasValue)
        {
            throw new UserFriendlyException("Question vote requires a question.");
        }

        if (input.TargetType == VoteTargetType.Question && input.AnswerId.HasValue)
        {
            throw new UserFriendlyException("Question vote cannot include an answer.");
        }

        if (input.TargetType == VoteTargetType.Answer && !input.AnswerId.HasValue)
        {
            throw new UserFriendlyException("Answer vote requires an answer.");
        }

        if (input.TargetType == VoteTargetType.Answer && input.QuestionId.HasValue)
        {
            throw new UserFriendlyException("Answer vote cannot include a question.");
        }

        if (input.Value != VoteValue.Upvote && input.Value != VoteValue.Downvote)
        {
            throw new UserFriendlyException("Invalid vote value.");
        }
    }
}
