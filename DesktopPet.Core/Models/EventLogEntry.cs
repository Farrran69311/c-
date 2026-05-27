using DesktopPet.Core.Enums;

namespace DesktopPet.Core.Models;

public sealed class EventLogEntry
{
    public string Id { get; init; } = Guid.NewGuid().ToString("N");

    public EventCategory Category { get; set; }

    public string Title { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public DateTimeOffset HappenedAtUtc { get; set; } = DateTimeOffset.UtcNow;
}
