namespace DesktopPet.Core.Models;

public sealed class PetSaveSlot
{
    public string SlotId { get; init; } = Guid.NewGuid().ToString("N");

    public string SlotName { get; set; } = "温馨存档";

    public string AccentHex { get; set; } = "#F08A5D";

    public string CoverNote { get; set; } = "适合慢慢养成的一份轻松存档。";

    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;

    public DateTimeOffset LastPlayedAtUtc { get; set; } = DateTimeOffset.UtcNow;

    public PetCompanion Companion { get; set; } = PetCompanion.CreateDefault();
}
