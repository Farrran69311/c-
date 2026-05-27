namespace DesktopPet.Application.Models;

public sealed record InventoryItemViewModel(
    string ItemId,
    string Title,
    string CategoryLabel,
    string Description,
    int Quantity,
    string AccentHex);
