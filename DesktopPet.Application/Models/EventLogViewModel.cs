namespace DesktopPet.Application.Models;

public sealed record EventLogViewModel(
    string Title,
    string Description,
    string CategoryLabel,
    string AccentHex,
    string HappenedLabel);
