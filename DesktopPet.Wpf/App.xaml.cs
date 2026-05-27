using WpfApplication = System.Windows.Application;
using System.Windows;
using DesktopPet.Application.Contracts;
using DesktopPet.Application.Models;
using DesktopPet.Application.Services;
using DesktopPet.Core.Enums;
using DesktopPet.Infrastructure.Persistence;
using DesktopPet.Presentation.Abstractions.Scenes;

namespace DesktopPet.Wpf;

public partial class App : WpfApplication
{
    private PetGameService? _petService;
    private IPetSceneComposer? _sceneComposer;
    private MainWindow? _mainWindow;
    private FloatingPetWindow? _floatingWindow;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        IPetGameRepository repository = new JsonPetGameRepository();
        _petService = new PetGameService(repository);
        _sceneComposer = new DefaultPetSceneComposer();

        _mainWindow = new MainWindow(_petService, _sceneComposer);
        _mainWindow.DashboardUpdated += async dashboard => await RefreshFloatingAsync(dashboard);
        _mainWindow.Show();

        _floatingWindow = new FloatingPetWindow();
        _floatingWindow.DashboardRequested += () => ShowMainWindow();
        _floatingWindow.FeedRequested += async () => await PerformQuickActionAsync(PetActionType.FeedSnack);
        _floatingWindow.CleanRequested += async () => await PerformQuickActionAsync(PetActionType.CleanUp);
        _floatingWindow.VisibilityToggleRequested += visible => SetFloatingVisible(visible);
        _floatingWindow.Show();

        _ = RefreshFloatingAsync();
    }

    private void ShowMainWindow()
    {
        if (_mainWindow is null)
        {
            return;
        }

        if (!_mainWindow.IsVisible)
        {
            _mainWindow.Show();
        }

        _mainWindow.WindowState = WindowState.Normal;
        _mainWindow.Activate();
    }

    private void SetFloatingVisible(bool visible)
    {
        if (_floatingWindow is null)
        {
            return;
        }

        if (visible)
        {
            _floatingWindow.Show();
            return;
        }

        _floatingWindow.Hide();
    }

    private async Task PerformQuickActionAsync(PetActionType action)
    {
        if (_petService is null || _sceneComposer is null)
        {
            return;
        }

        var result = await _petService.PerformActionAsync(action);
        await RefreshFloatingAsync(result.Dashboard);
    }

    private async Task RefreshFloatingAsync(PetDashboardState? dashboard = null)
    {
        if (_petService is null || _sceneComposer is null || _floatingWindow is null)
        {
            return;
        }

        var current = dashboard ?? await _petService.GetDashboardAsync();
        var scene = _sceneComposer.Compose(current);
        _floatingWindow.UpdateScene(current, scene);
    }
}
