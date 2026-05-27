namespace DesktopPet.Application.Models;

public sealed record TaskCardViewModel(
    string TaskId,
    string Title,
    string Description,
    int Current,
    int Target,
    string ProgressLabel,
    bool IsReadyToClaim,
    bool IsClaimed,
    string RewardLabel);
