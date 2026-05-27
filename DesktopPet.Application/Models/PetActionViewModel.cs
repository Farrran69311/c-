using DesktopPet.Core.Enums;

namespace DesktopPet.Application.Models;

public sealed record PetActionViewModel(
    PetActionType Action,
    string Title,
    string Description,
    string AccentHex,
    string MetaText);
