using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Musharaka.Answers;
using Musharaka.Comments;
using Musharaka.Questions;
using Musharaka.Votes;

namespace Musharaka.Web.Pages.Questions;

public class DetailModel : MusharakaPageModel
{
    [BindProperty(SupportsGet = true)]
    public Guid Id { get; set; }

    public QuestionDto Question { get; set; }

    public List<AnswerDto> Answers { get; set; }

    public int QuestionScore { get; set; }

    public Dictionary<Guid, int> AnswerScores { get; set; } = new();

    public List<CommentDto> QuestionComments { get; set; } = new();

    public Dictionary<Guid, List<CommentDto>> AnswerComments { get; set; } = new();

    private readonly IQuestionAppService _questionAppService;
    private readonly IAnswerAppService _answerAppService;
    private readonly IVoteAppService _voteAppService;
    private readonly ICommentAppService _commentAppService;

    public DetailModel(
        IQuestionAppService questionAppService,
        IAnswerAppService answerAppService,
        IVoteAppService voteAppService,
        ICommentAppService commentAppService)
    {
        _questionAppService = questionAppService;
        _answerAppService = answerAppService;
        _voteAppService = voteAppService;
        _commentAppService = commentAppService;
    }

    public async Task OnGetAsync()
    {
        Question = await _questionAppService.GetAsync(Id);
        Answers = await _answerAppService.GetListByQuestionIdAsync(Id);
        QuestionComments = await _commentAppService.GetListByQuestionIdAsync(Id);

        var answerIds = Answers.Select(a => a.Id).ToList();
        var voteScores = await _voteAppService.GetQuestionPageScoresAsync(Id, answerIds);
        QuestionScore = voteScores.QuestionScore;
        AnswerScores = voteScores.AnswerScores;

        if (answerIds.Count == 0)
        {
            return;
        }

        AnswerComments = await _commentAppService.GetListByAnswerIdsAsync(answerIds);
    }

    public int GetAnswerScore(Guid answerId)
    {
        return AnswerScores.TryGetValue(answerId, out var score) ? score : 0;
    }

    public List<CommentDto> GetAnswerComments(Guid answerId)
    {
        return AnswerComments.TryGetValue(answerId, out var comments) ? comments : new List<CommentDto>();
    }
}
