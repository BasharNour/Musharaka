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
        var questionTask = _questionAppService.GetAsync(Id);
        var answersTask = _answerAppService.GetListByQuestionIdAsync(Id);
        var questionScoreTask = _voteAppService.GetQuestionScoreAsync(Id);
        var questionCommentsTask = _commentAppService.GetListByQuestionIdAsync(Id);

        await Task.WhenAll(questionTask, answersTask, questionScoreTask, questionCommentsTask);

        Question = await questionTask;
        Answers = await answersTask;
        QuestionScore = await questionScoreTask;
        QuestionComments = await questionCommentsTask;

        if (Answers.Count == 0)
        {
            return;
        }

        var answerIds = Answers.Select(a => a.Id).ToList();
        var answerScoresTask = _voteAppService.GetAnswerScoresAsync(answerIds);
        var answerCommentsTask = _commentAppService.GetListByAnswerIdsAsync(answerIds);
        await Task.WhenAll(answerScoresTask, answerCommentsTask);

        AnswerScores = await answerScoresTask;
        AnswerComments = await answerCommentsTask;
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
