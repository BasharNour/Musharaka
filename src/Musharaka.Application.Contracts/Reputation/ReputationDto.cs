using System;
using System.Collections.Generic;

namespace Musharaka.Reputation;

public class ReputationDto
{
    public Guid UserId { get; set; }

    public int Score { get; set; }

    public List<BadgeType> Badges { get; set; } = new();
}
