namespace DesktopPet.Application.Models;

public sealed record PetStatViewModel(
    string Key,
    string Label,
    int Value,
    string Hint,
    string AccentHex);
