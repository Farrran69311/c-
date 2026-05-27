using DesktopPet.Core.Enums;

namespace DesktopPet.Core.Models;

public sealed class PetCompanion
{
    public string Id { get; init; } = Guid.NewGuid().ToString("N");

    public string Name { get; set; } = "柚子";

    public string SpeciesTitle { get; set; } = "肉桂小狐";

    public PetStage Stage { get; set; } = PetStage.Seedling;

    public PetMood Mood { get; set; } = PetMood.Cozy;

    public double Fullness { get; set; } = 76;

    public double Happiness { get; set; } = 84;

    public double Energy { get; set; } = 72;

    public double Hygiene { get; set; } = 68;

    public double Health { get; set; } = 90;

    public double Affection { get; set; } = 58;

    public double Growth { get; set; } = 44;

    public int Coins { get; set; } = 48;

    public int Gems { get; set; } = 4;

    public int StreakDays { get; set; } = 3;

    public DateOnly LastCareDay { get; set; } = DateOnly.FromDateTime(DateTime.UtcNow);

    public string CurrentTheme { get; set; } = "日光小画室";

    public string LastStoryBeat { get; set; } = "新的桌面小窝里有暖烘烘的纸张味和刚出炉的松软气息。";

    public DateTimeOffset LastUpdatedUtc { get; set; } = DateTimeOffset.UtcNow;

    public List<InventoryItemState> Inventory { get; set; } = [];

    public List<EventLogEntry> EventLog { get; set; } = [];

    public List<TaskProgressState> DailyTasks { get; set; } = [];

    public List<MiniGameRecord> MiniGameRecords { get; set; } = [];

    public static PetCompanion CreateDefault()
    {
        return new PetCompanion
        {
            Name = "柚子",
            SpeciesTitle = "肉桂小狐",
            Stage = PetStage.Seedling,
            Mood = PetMood.Cozy,
            Fullness = 78,
            Happiness = 86,
            Energy = 74,
            Hygiene = 70,
            Health = 91,
            Affection = 60,
            Growth = 52,
            Coins = 56,
            Gems = 5,
            StreakDays = 3,
            LastCareDay = DateOnly.FromDateTime(DateTime.UtcNow),
            CurrentTheme = "日光小画室",
            LastStoryBeat = "它已经把你桌面上最温暖的那个角落，认认真真地占成了自己的小工作室。"
        };
    }
}
