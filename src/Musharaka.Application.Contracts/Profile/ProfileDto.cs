using System;
using System.Collections.Generic;
using Musharaka.Reputation;

namespace Musharaka.Profile;

public class ProfileDto
{
    public Guid UserId { get; set; }

    public string UserName { get; set; } = string.Empty;

    public string? Email { get; set; }

    public string? Name { get; set; }

    public string? Surname { get; set; }

    public string? PhoneNumber { get; set; }

    public string? ConcurrencyStamp { get; set; }

    public bool IsExternal { get; set; }

    public bool HasPassword { get; set; }

    public bool IsAdmin { get; set; }

    public int ReputationScore { get; set; }

    public List<BadgeType> Badges { get; set; } = new();

    public int QuestionsCount { get; set; }

    public int AnswersCount { get; set; }

    public int AcceptedAnswersCount { get; set; }

    public int CommentsCount { get; set; }
}
