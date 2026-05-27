using TaskProgressStatus = DesktopPet.Core.Enums.TaskStatus;

namespace DesktopPet.Core.Models;

public sealed class TaskProgressState
{
    public string TaskId { get; set; } = string.Empty;

    public string Title { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public int Current { get; set; }

    public int Target { get; set; }

    public TaskProgressStatus Status { get; set; }

    public int CoinReward { get; set; }

    public int GemReward { get; set; }
}
