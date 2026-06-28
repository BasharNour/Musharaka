using System;
using System.Collections.Generic;

namespace Musharaka.Votes;

public class QuestionPageVoteScoresDto
{
    public int QuestionScore { get; set; }

    public Dictionary<Guid, int> AnswerScores { get; set; } = new();
}
