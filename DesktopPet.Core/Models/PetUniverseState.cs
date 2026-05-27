namespace DesktopPet.Core.Models;

public sealed class PetUniverseState
{
    public string ActiveSlotId { get; set; } = string.Empty;

    public List<PetSaveSlot> Slots { get; set; } = [];

    public static PetUniverseState CreateDefault()
    {
        var firstSlot = new PetSaveSlot
        {
            SlotName = "晨光桌面",
            AccentHex = "#F08A5D",
            CoverNote = "默认起始存档，适合先体验轻陪伴循环。",
            Companion = PetCompanion.CreateDefault()
        };

        return new PetUniverseState
        {
            ActiveSlotId = firstSlot.SlotId,
            Slots = [firstSlot]
        };
    }
}
