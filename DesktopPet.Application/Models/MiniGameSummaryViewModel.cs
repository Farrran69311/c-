namespace DesktopPet.Application.Models;

public sealed record MiniGameSummaryViewModel(
    string GameKey,
    string Title,
    string Description,
    string AccentHex,
    int HighScore,
    int SessionsPlayed,
    string RewardHint);
