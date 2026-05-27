namespace DesktopPet.Application.Models;

public sealed record SaveSlotViewModel(
    string SlotId,
    string SlotName,
    string AccentHex,
    string CoverNote,
    string PetName,
    string StageLabel,
    string MoodLabel,
    bool IsActive,
    string LastPlayedLabel);
