using DesktopPet.Application.Models;
using DesktopPet.Application.Services;
using DesktopPet.Presentation.Abstractions.Scenes;
using DesktopPet.WinForms.Forms;

namespace DesktopPet.WinForms.Infrastructure;

internal sealed class PetApplicationContext : ApplicationContext
{
    private readonly PetDashboardForm _dashboardForm;
    private readonly FloatingPetForm _floatingPetForm;
    private readonly NotifyIcon _trayIcon;

    public PetApplicationContext(PetGameService petService, IPetSceneComposer sceneComposer)
    {
        _dashboardForm = new PetDashboardForm(petService, sceneComposer);
        _floatingPetForm = new FloatingPetForm();
        _trayIcon = BuildTrayIcon();

        _dashboardForm.StateUpdated += HandleStateUpdated;
        _dashboardForm.CompanionVisibilityChanged += HandleCompanionVisibilityChanged;
        _dashboardForm.ExitRequested += ExitApplication;
        _floatingPetForm.DashboardRequested += ShowDashboard;

        _dashboardForm.Show();
        _floatingPetForm.Show();
    }

    protected override void ExitThreadCore()
    {
        _trayIcon.Visible = false;
        _trayIcon.Dispose();

        _dashboardForm.AllowClose = true;
        _floatingPetForm.AllowClose = true;
        _dashboardForm.Close();
        _floatingPetForm.Close();

        base.ExitThreadCore();
    }

    private NotifyIcon BuildTrayIcon()
    {
        var trayMenu = new ContextMenuStrip();
        trayMenu.Items.Add("打开主面板", null, (_, _) => ShowDashboard());
        trayMenu.Items.Add("显示桌宠卡", null, (_, _) => ShowCompanion());
        trayMenu.Items.Add("隐藏桌宠卡", null, (_, _) => HideCompanion());
        trayMenu.Items.Add("退出", null, (_, _) => ExitApplication());

        var trayIcon = new NotifyIcon
        {
            Icon = SystemIcons.Application,
            Visible = true,
            Text = "桌面宠物养成",
            ContextMenuStrip = trayMenu
        };

        trayIcon.DoubleClick += (_, _) => ShowDashboard();
        return trayIcon;
    }

    private void HandleStateUpdated(PetDashboardState dashboard, DesktopPetSceneFrame scene)
    {
        _floatingPetForm.UpdateScene(dashboard, scene);
    }

    private void HandleCompanionVisibilityChanged(bool visible)
    {
        if (visible)
        {
            ShowCompanion();
            return;
        }

        HideCompanion();
    }

    private void ShowDashboard()
    {
        if (!_dashboardForm.Visible)
        {
            _dashboardForm.Show();
        }

        if (_dashboardForm.WindowState == FormWindowState.Minimized)
        {
            _dashboardForm.WindowState = FormWindowState.Normal;
        }

        _dashboardForm.BringToFront();
        _dashboardForm.Focus();
    }

    private void ShowCompanion()
    {
        if (!_floatingPetForm.Visible)
        {
            _floatingPetForm.Show();
        }

        _floatingPetForm.BringToFront();
        _dashboardForm.SetCompanionVisible(true);
    }

    private void HideCompanion()
    {
        _floatingPetForm.Hide();
        _dashboardForm.SetCompanionVisible(false);
    }

    private void ExitApplication()
    {
        ExitThread();
    }
}
