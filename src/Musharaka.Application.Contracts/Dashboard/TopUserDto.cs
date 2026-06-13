using System;

namespace Musharaka.Dashboard;

public class TopUserDto
{
    public Guid UserId { get; set; }

    public string UserName { get; set; } = string.Empty;

    public int Score { get; set; }
}
