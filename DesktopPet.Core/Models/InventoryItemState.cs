using DesktopPet.Core.Enums;

namespace DesktopPet.Core.Models;

public sealed class InventoryItemState
{
    public string ItemId { get; set; } = string.Empty;

    public string Title { get; set; } = string.Empty;

    public InventoryCategory Category { get; set; }

    public int Quantity { get; set; }

    public string AccentHex { get; set; } = "#F08A5D";

    public string Description { get; set; } = string.Empty;
}
