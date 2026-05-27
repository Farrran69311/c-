using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using DesktopPet.Application.Models;
using DesktopPet.Presentation.Abstractions.Scenes;

namespace DesktopPet.Wpf;

public partial class FloatingPetWindow : Window
{
    private Point _dragStart;
    private Point _windowStart;
    private bool _dragging;
    private readonly ContextMenu _menu;
    private readonly DispatcherTimer _hintTimer;
    private readonly DispatcherTimer _idleTimer;
    private readonly string[] _idleHints =
    [
        "双击打开面板 · 右键更多操作",
        "右键能快速喂食和清洁",
        "把我拖到顺手的桌面角落",
        "点我一下会有小反馈"
    ];
    private readonly string[] _idleStatusHints =
    [
        "我在桌面边上慢慢巡逻。",
        "今天也要把小窝照顾好。",
        "如果太忙，可以先喂零食。",
        "右键一下，能看到快捷菜单。"
    ];
    private readonly string[] _sparklyHints =
    [
        "现在状态很好，适合继续叠收益。",
        "我今天精神特别足。",
        "再来一点互动，我会更开心。"
    ];
    private readonly string[] _sleepyHints =
    [
        "我有点困，先打个盹更划算。",
        "现在适合轻一点的互动。",
        "让我慢慢恢复一下体力。"
    ];
    private readonly string[] _gloomyHints =
    [
        "先把低状态补起来，我会舒服很多。",
        "今天想先稳一稳，不想太吵。",
        "先照顾好小窝，再去冲收益。"
    ];
    private readonly Brush _shellBaseBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FCFFF9F4")!);
    private readonly Brush _shellMenuBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFFDF3E7")!);
    private readonly Brush _shellUpdateBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFF5FBF8")!);
    private int _idleIndex;
    private string _statusHint = "正在同步桌宠状态...";
    private string _moodLabel = string.Empty;

    public FloatingPetWindow()
    {
        InitializeComponent();

        _menu = BuildContextMenu();
        ContextMenu = _menu;
        if (QuickFeedButton is not null)
        {
            QuickFeedButton.Click += (_, _) => FeedRequested?.Invoke();
        }

        if (QuickOpenButton is not null)
        {
            QuickOpenButton.Click += (_, _) => DashboardRequested?.Invoke();
        }

        _hintTimer = new DispatcherTimer
        {
            Interval = TimeSpan.FromSeconds(6)
        };
        _hintTimer.Tick += (_, _) =>
        {
            ActionHintText.Text = _idleHints[_idleIndex % _idleHints.Length];
            RightClickHintText.Text = "右键呼出菜单";
            HintText.Text = _statusHint;
            _hintTimer.Stop();
        };

        _idleTimer = new DispatcherTimer
        {
            Interval = TimeSpan.FromSeconds(8)
        };
        _idleTimer.Tick += (_, _) =>
        {
            if (_dragging)
            {
                return;
            }

            _idleIndex++;
            ActionHintText.Text = _idleHints[_idleIndex % _idleHints.Length];
            var source = _moodLabel switch
            {
                "闪闪发亮" => _sparklyHints,
                "困呼呼" => _sleepyHints,
                "有点蔫" => _gloomyHints,
                _ => _idleStatusHints
            };
            HintText.Text = source[_idleIndex % source.Length];
        };
        _idleTimer.Start();

        MouseLeftButtonDown += OnMouseLeftButtonDown;
        MouseLeftButtonUp += OnMouseLeftButtonUp;
        MouseMove += OnMouseMove;
        MouseRightButtonUp += (_, _) =>
        {
            RightClickHintText.Text = "菜单已打开";
            HintText.Text = "可以快速喂食、清洁或打开主面板。";
            PetVisual.ReactToMenu();
            ActionHintText.Text = "菜单已展开 · 选择一个动作";
            Shell.Background = _shellMenuBrush;
            _hintTimer.Stop();
            _hintTimer.Start();
            _menu.IsOpen = true;
        };
        _menu.Closed += (_, _) =>
        {
            RightClickHintText.Text = "右键呼出菜单";
            ActionHintText.Text = _idleHints[_idleIndex % _idleHints.Length];
            HintText.Text = _statusHint;
            Shell.Background = _shellBaseBrush;
        };
        MouseDoubleClick += (_, _) => DashboardRequested?.Invoke();
        Loaded += (_, _) => PositionNearBottomRight();
    }

    public event Action? DashboardRequested;
    public event Action? FeedRequested;
    public event Action? CleanRequested;
    public event Action<bool>? VisibilityToggleRequested;

    public string WindowKey => $"{Left:0},{Top:0},{Width:0},{Height:0}";

    public void UpdateScene(PetDashboardState dashboard, DesktopPetSceneFrame scene)
    {
        NameText.Text = $"{dashboard.Name} / {dashboard.MoodLabel}";
        MoodTagText.Text = $"{dashboard.StageLabel} · {dashboard.CurrentTheme}";
        _moodLabel = dashboard.MoodLabel;
        _statusHint = dashboard.StatusHeadline;
        HintText.Text = _statusHint;
        Shell.Background = _shellUpdateBrush;
        PetVisual.Scene = scene;
        PetVisual.ReactToUpdate(dashboard.MoodLabel switch
        {
            "闪闪发亮" => "开心",
            "困呼呼" => "困困",
            "有点蔫" => "慢一点",
            _ => dashboard.MoodLabel
        });
        _hintTimer.Stop();
        _hintTimer.Start();
    }

    private ContextMenu BuildContextMenu()
    {
        var menu = new ContextMenu();
        menu.Items.Add(CreateMenuItem("打开主面板", () => DashboardRequested?.Invoke()));
        menu.Items.Add(CreateMenuItem("喂点零食", () => FeedRequested?.Invoke()));
        menu.Items.Add(CreateMenuItem("洗香香", () => CleanRequested?.Invoke()));
        menu.Items.Add(new Separator());
        menu.Items.Add(CreateMenuItem("隐藏桌宠卡", () => VisibilityToggleRequested?.Invoke(false)));
        return menu;
    }

    private static MenuItem CreateMenuItem(string text, Action action)
    {
        var item = new MenuItem
        {
            Header = text
        };
        item.Click += (_, _) => action();
        return item;
    }

    private void PositionNearBottomRight()
    {
        var area = SystemParameters.WorkArea;
        Left = area.Right - Width - 20;
        Top = area.Bottom - Height - 28;
    }

    private void OnMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        if (e.LeftButton != MouseButtonState.Pressed)
        {
            return;
        }

        _dragging = true;
        _dragStart = e.GetPosition(null);
        _windowStart = new Point(Left, Top);
        ActionHintText.Text = "松开后可拖动位置";
        RightClickHintText.Text = "拖动中";
        HintText.Text = "正在拖动桌宠卡...";
        _hintTimer.Stop();
        _hintTimer.Start();
        CaptureMouse();
    }

    private void OnMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
    {
        _dragging = false;
        ReleaseMouseCapture();
        ActionHintText.Text = "已响应点击";
        RightClickHintText.Text = "右键呼出菜单";
        HintText.Text = "收到，这一下我感受到了。";
        _hintTimer.Stop();
        _hintTimer.Start();
    }

    private void OnMouseMove(object sender, MouseEventArgs e)
    {
        if (!_dragging)
        {
            return;
        }

        var current = e.GetPosition(null);
        var delta = current - _dragStart;
        Left = _windowStart.X + delta.X;
        Top = _windowStart.Y + delta.Y;
    }
}
