using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using DesktopPet.Application.Models;
using DesktopPet.Wpf.Infrastructure;

namespace DesktopPet.Wpf.ViewModels;

internal sealed class DashboardViewModel : INotifyPropertyChanged
{
    private string _title = "桌面宠物养成";
    private string _subtitle = "更现代、更顺滑的桌宠面板。";
    private string _renameText = string.Empty;
    private string _petName = "柚子";
    private string _species = "肉桂小狐";
    private string _moodLabel = string.Empty;
    private string _stageLabel = string.Empty;
    private string _headline = string.Empty;
    private string _hint = string.Empty;
    private string _story = string.Empty;
    private string _theme = string.Empty;
    private string _storage = string.Empty;
    private string _updated = string.Empty;
    private string _accentHex = "#F08A5D";
    private string _feedback = "准备好了，可以开始照顾桌宠。";
    private bool _companionVisible = true;
    private bool _isBusy;
    private int _coins;
    private int _gems;
    private int _streakDays;
    private int _growthPercent;

    public DashboardViewModel()
    {
        CreateSaveCommand = new RelayCommand(() => CreateSaveRequested?.Invoke());
        RefreshCommand = new RelayCommand(() => RefreshRequested?.Invoke());
        ToggleCompanionCommand = new RelayCommand(() => ToggleCompanionRequested?.Invoke());
        RenameCommand = new RelayCommand(() => RenameRequested?.Invoke(RenameText), () => !string.IsNullOrWhiteSpace(RenameText));
        ExitCommand = new RelayCommand(() => ExitRequested?.Invoke());
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    public event Action? RefreshRequested;
    public event Action? CreateSaveRequested;
    public event Action<string>? RenameRequested;
    public event Action? ExitRequested;
    public event Action? ToggleCompanionRequested;

    public ICommand CreateSaveCommand { get; }
    public ICommand RefreshCommand { get; }
    public ICommand ToggleCompanionCommand { get; }
    public ICommand RenameCommand { get; }
    public ICommand ExitCommand { get; }

    public string Title { get => _title; set => SetField(ref _title, value); }
    public string Subtitle { get => _subtitle; set => SetField(ref _subtitle, value); }
    public string PetName { get => _petName; set => SetField(ref _petName, value); }
    public string Species { get => _species; set => SetField(ref _species, value); }
    public string MoodLabel { get => _moodLabel; set => SetField(ref _moodLabel, value); }
    public string StageLabel { get => _stageLabel; set => SetField(ref _stageLabel, value); }
    public string Headline { get => _headline; set => SetField(ref _headline, value); }
    public string Hint { get => _hint; set => SetField(ref _hint, value); }
    public string Story { get => _story; set => SetField(ref _story, value); }
    public string Theme { get => _theme; set => SetField(ref _theme, value); }
    public string Storage { get => _storage; set => SetField(ref _storage, value); }
    public string Updated { get => _updated; set => SetField(ref _updated, value); }
    public string AccentHex { get => _accentHex; set => SetField(ref _accentHex, value); }
    public string Feedback { get => _feedback; set => SetField(ref _feedback, value); }
    public bool IsBusy { get => _isBusy; set => SetField(ref _isBusy, value); }
    public int Coins { get => _coins; set => SetField(ref _coins, value); }
    public int Gems { get => _gems; set => SetField(ref _gems, value); }
    public int StreakDays { get => _streakDays; set => SetField(ref _streakDays, value); }
    public int GrowthPercent { get => _growthPercent; set => SetField(ref _growthPercent, value); }
    public bool CompanionVisible { get => _companionVisible; set => SetField(ref _companionVisible, value); }

    public string RenameText
    {
        get => _renameText;
        set
        {
            SetField(ref _renameText, value);
            if (RenameCommand is RelayCommand command)
            {
                command.RaiseCanExecuteChanged();
            }
        }
    }

    public string ToggleCompanionText => CompanionVisible ? "隐藏桌宠卡" : "显示桌宠卡";
    public string DailyFocusLeadText => HasDailyFocus ? "先补低状态，再把收益串起来。" : "当前还没有新的节奏建议。";
    public bool HasDailyFocus => DailyFocus.Count > 0;
    public bool HasActions => Actions.Count > 0;
    public bool HasMiniGames => MiniGames.Count > 0;
    public bool HasInventory => Inventory.Count > 0;
    public bool HasTasks => Tasks.Count > 0;
    public bool HasEvents => Events.Count > 0;
    public bool HasSaveSlots => SaveSlots.Count > 0;

    public ObservableCollection<string> DailyFocus { get; } = [];
    public ObservableCollection<PetStatViewModel> Stats { get; } = [];
    public ObservableCollection<PetActionViewModel> Actions { get; } = [];
    public ObservableCollection<InventoryItemViewModel> Inventory { get; } = [];
    public ObservableCollection<ShopItemViewModel> ShopItems { get; } = [];
    public ObservableCollection<TaskCardViewModel> Tasks { get; } = [];
    public ObservableCollection<EventLogViewModel> Events { get; } = [];
    public ObservableCollection<MiniGameSummaryViewModel> MiniGames { get; } = [];
    public ObservableCollection<SaveSlotViewModel> SaveSlots { get; } = [];

    public void Apply(PetDashboardState dashboard)
    {
        PetName = dashboard.Name;
        RenameText = dashboard.Name;
        Species = dashboard.SpeciesTitle;
        MoodLabel = dashboard.MoodLabel;
        StageLabel = dashboard.StageLabel;
        Headline = dashboard.StatusHeadline;
        Hint = dashboard.AmbientHint;
        Story = dashboard.LastStoryBeat;
        Theme = $"当前主题 / {dashboard.CurrentTheme}";
        Storage = $"当前存档：{dashboard.SlotName} / 本地目录：%LOCALAPPDATA%\\DesktopPetSuite";
        Updated = $"最近自动保存：{dashboard.LastUpdatedLocal:MM-dd HH:mm}";
        AccentHex = dashboard.AccentHex;
        Coins = dashboard.Coins;
        Gems = dashboard.Gems;
        StreakDays = dashboard.StreakDays;
        GrowthPercent = (int)Math.Round(dashboard.StageProgress * 100d);

        Replace(DailyFocus, dashboard.DailyFocus);
        Replace(Stats, dashboard.Stats);
        Replace(Actions, dashboard.Actions);
        Replace(Inventory, dashboard.Inventory);
        Replace(ShopItems, dashboard.ShopItems);
        Replace(Tasks, dashboard.Tasks);
        Replace(Events, dashboard.Events);
        Replace(MiniGames, dashboard.MiniGames);
        Replace(SaveSlots, dashboard.SaveSlots);
        NotifySectionStateChanged();
    }

    public void SetFeedback(string message)
    {
        Feedback = message;
    }

    public void SetCompanionVisible(bool visible)
    {
        CompanionVisible = visible;
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(ToggleCompanionText)));
    }

    private void NotifySectionStateChanged()
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(DailyFocusLeadText)));
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(HasDailyFocus)));
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(HasActions)));
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(HasMiniGames)));
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(HasInventory)));
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(HasTasks)));
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(HasEvents)));
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(HasSaveSlots)));
    }

    private void SetField<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value))
        {
            return;
        }

        field = value;
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

    private static void Replace<T>(ObservableCollection<T> target, IEnumerable<T> source)
    {
        target.Clear();
        foreach (var item in source)
        {
            target.Add(item);
        }
    }
}
