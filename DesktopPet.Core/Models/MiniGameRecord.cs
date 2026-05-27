using DesktopPet.Core.Enums;

namespace DesktopPet.Core.Models;

public sealed class MiniGameRecord
{
    public MiniGameType GameType { get; set; }

    public int HighScore { get; set; }

    public int SessionsPlayed { get; set; }

    public DateTimeOffset LastPlayedUtc { get; set; } = DateTimeOffset.UtcNow;
}
