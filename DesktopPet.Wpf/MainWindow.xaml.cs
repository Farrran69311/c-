using System.Windows;
using DesktopPet.Application.Models;
using DesktopPet.Application.Services;
using DesktopPet.Core.Enums;
using DesktopPet.Presentation.Abstractions.Scenes;
using DesktopPet.Wpf.MiniGames;
using DesktopPet.Wpf.ViewModels;

namespace DesktopPet.Wpf;

public partial class MainWindow : Window
{
    private readonly PetGameService _petService;
    private readonly DashboardViewModel _viewModel = new();
    private bool _companionVisible = true;

    public event Action<PetDashboardState>? DashboardUpdated;

    public MainWindow(PetGameService petService, IPetSceneComposer sceneComposer)
    {
        _petService = petService;
        _ = sceneComposer;

        InitializeComponent();
        DataContext = _viewModel;
        Loaded += OnLoaded;

        _viewModel.RefreshRequested += async () => await RefreshDashboardAsync();
        _viewModel.CreateSaveRequested += async () => await CreateSaveAsync();
        _viewModel.RenameRequested += async name => await RenameAsync(name);
        _viewModel.ExitRequested += Close;
        _viewModel.ToggleCompanionRequested += ToggleCompanion;
    }

    private async void OnLoaded(object sender, RoutedEventArgs e)
    {
        await RefreshDashboardAsync();
    }

    private async Task RefreshDashboardAsync()
    {
        try
        {
            _viewModel.IsBusy = true;
            Apply(await _petService.GetDashboardAsync());
            _viewModel.SetFeedback("面板已刷新。");
        }
        catch (Exception ex)
        {
            _viewModel.SetFeedback(ex.Message);
        }
        finally
        {
            _viewModel.IsBusy = false;
        }
    }

    private async Task CreateSaveAsync()
    {
        try
        {
            _viewModel.IsBusy = true;
            var dashboard = await _petService.CreateSlotAsync();
            Apply(dashboard);
            _viewModel.SetFeedback("新存档已创建。");
        }
        finally
        {
            _viewModel.IsBusy = false;
        }
    }

    private async Task RenameAsync(string name)
    {
        try
        {
            _viewModel.IsBusy = true;
            var result = await _petService.RenamePetAsync(name);
            Apply(result.Dashboard);
            _viewModel.SetFeedback(result.Feedback);
        }
        finally
        {
            _viewModel.IsBusy = false;
        }
    }

    private void ToggleCompanion()
    {
        _companionVisible = !_companionVisible;
        _viewModel.SetCompanionVisible(_companionVisible);
        _viewModel.SetFeedback(_companionVisible ? "桌宠卡已显示。" : "桌宠卡已隐藏。");
    }

    private async Task HandleActionAsync(PetActionType action)
    {
        if (action == PetActionType.PlayMiniGame)
        {
            await LaunchMiniGameAsync(MiniGameType.SnackCatch, "接零食", "在规定时间内尽量点中掉落的零食。");
            return;
        }

        try
        {
            _viewModel.IsBusy = true;
            var result = await _petService.PerformActionAsync(action);
            Apply(result.Dashboard);
            _viewModel.SetFeedback(result.Feedback);
        }
        finally
        {
            _viewModel.IsBusy = false;
        }
    }

    private async Task HandleShopItemAsync(ShopItemViewModel item)
    {
        try
        {
            _viewModel.IsBusy = true;
            var result = await _petService.BuyShopItemAsync(item.ItemId);
            Apply(result.Dashboard);
            _viewModel.SetFeedback(result.Feedback);
        }
        finally
        {
            _viewModel.IsBusy = false;
        }
    }

    private async Task HandleSaveSlotAsync(SaveSlotViewModel slot)
    {
        try
        {
            _viewModel.IsBusy = true;
            Apply(await _petService.SwitchSlotAsync(slot.SlotId));
            _viewModel.SetFeedback($"已切换到 {slot.SlotName}。");
        }
        finally
        {
            _viewModel.IsBusy = false;
        }
    }

    private async Task HandleInventoryItemAsync(InventoryItemViewModel item)
    {
        try
        {
            _viewModel.IsBusy = true;
            var result = await _petService.UseInventoryItemAsync(item.ItemId);
            Apply(result.Dashboard);
            _viewModel.SetFeedback(result.Feedback);
        }
        finally
        {
            _viewModel.IsBusy = false;
        }
    }

    private async Task HandleTaskAsync(TaskCardViewModel task)
    {
        if (!task.IsReadyToClaim)
        {
            _viewModel.SetFeedback("这个任务还没到可领取状态。");
            return;
        }

        try
        {
            _viewModel.IsBusy = true;
            var result = await _petService.PerformActionAsync(PetActionType.ClaimTaskReward);
            Apply(result.Dashboard);
            _viewModel.SetFeedback(result.Feedback);
        }
        finally
        {
            _viewModel.IsBusy = false;
        }
    }

    private async Task HandleMiniGameAsync(MiniGameSummaryViewModel game)
    {
        var gameType = Enum.TryParse<MiniGameType>(game.GameKey, out var parsed)
            ? parsed
            : MiniGameType.SnackCatch;
        await LaunchMiniGameAsync(gameType, game.Title, game.Description);
    }

    private async Task LaunchMiniGameAsync(MiniGameType gameType, string title, string hint)
    {
        var window = new SnackCatchWindow(title, hint)
        {
            Owner = this
        };

        if (window.ShowDialog() != true)
        {
            return;
        }

        try
        {
            _viewModel.IsBusy = true;
            var result = await _petService.PlayMiniGameAsync(gameType, window.FinalScore);
            Apply(result.Dashboard);
            _viewModel.SetFeedback(result.Feedback);
        }
        finally
        {
            _viewModel.IsBusy = false;
        }
    }

    private void Apply(PetDashboardState dashboard)
    {
        _viewModel.Apply(dashboard);
        DashboardUpdated?.Invoke(dashboard);
    }

    private async void ActionCard_Click(object sender, RoutedEventArgs e)
    {
        if ((sender as FrameworkElement)?.DataContext is PetActionViewModel action)
        {
            await HandleActionAsync(action.Action);
        }
    }

    private async void ShopCard_Click(object sender, RoutedEventArgs e)
    {
        if ((sender as FrameworkElement)?.DataContext is ShopItemViewModel item)
        {
            await HandleShopItemAsync(item);
        }
    }

    private async void InventoryCard_Click(object sender, RoutedEventArgs e)
    {
        if ((sender as FrameworkElement)?.DataContext is InventoryItemViewModel item)
        {
            await HandleInventoryItemAsync(item);
        }
    }

    private async void SaveCard_Click(object sender, RoutedEventArgs e)
    {
        if ((sender as FrameworkElement)?.DataContext is SaveSlotViewModel slot)
        {
            await HandleSaveSlotAsync(slot);
        }
    }

    private async void TaskCard_Click(object sender, RoutedEventArgs e)
    {
        if ((sender as FrameworkElement)?.DataContext is TaskCardViewModel task)
        {
            await HandleTaskAsync(task);
        }
    }

    private async void MiniGameCard_Click(object sender, RoutedEventArgs e)
    {
        if ((sender as FrameworkElement)?.DataContext is MiniGameSummaryViewModel game)
        {
            await HandleMiniGameAsync(game);
        }
    }
}
