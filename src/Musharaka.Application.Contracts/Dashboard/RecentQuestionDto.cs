using System;
using Musharaka.Questions;

namespace Musharaka.Dashboard;

public class RecentQuestionDto
{
    public Guid Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public QuestionStatus Status { get; set; }

    public DateTime CreationTime { get; set; }
}
