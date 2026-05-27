using System.Drawing.Drawing2D;
using DesktopPet.Application.Models;
using DesktopPet.Application.Services;
using DesktopPet.Core.Enums;
using DesktopPet.Presentation.Abstractions.Scenes;
using DesktopPet.WinForms.Controls;
using DesktopPet.WinForms.Styling;

namespace DesktopPet.WinForms.Forms;

internal sealed class PetDashboardForm : Form
{
    private readonly PetGameService _petService;
    private readonly IPetSceneComposer _sceneComposer;
    private readonly System.Windows.Forms.Timer _refreshTimer;
    private readonly PetAvatarControl _avatar;
    private readonly Label _titleLabel;
    private readonly Label _subTitleLabel;
    private readonly Label _nameLabel;
    private readonly Label _stageLabel;
    private readonly Label _moodLabel;
    private readonly Label _headlineLabel;
    private readonly Label _hintLabel;
    private readonly Label _storyLabel;
    private readonly Label _coinsValueLabel;
    private readonly Label _streakValueLabel;
    private readonly Label _growthLabel;
    private readonly Label _gemsValueLabel;
    private readonly Label _themeLabel;
    private readonly Label _updatedLabel;
    private readonly Label _storageLabel;
    private readonly TextBox _renameTextBox;
    private readonly FlowLayoutPanel _focusFlow;
    private readonly FlowLayoutPanel _actionFlow;
    private readonly FlowLayoutPanel _inventoryFlow;
    private readonly FlowLayoutPanel _shopFlow;
    private readonly FlowLayoutPanel _tasksFlow;
    private readonly FlowLayoutPanel _eventsFlow;
    private readonly FlowLayoutPanel _savesFlow;
    private readonly FlowLayoutPanel _miniGamesFlow;
    private readonly FlowLayoutPanel _metaFlow;
    private readonly List<StatCardControl> _statCards = [];
    private readonly Button _toggleCompanionButton;
    private readonly Button _refreshButton;
    private readonly Button _exitButton;
    private readonly Button _createSaveButton;
    private readonly Button _renameButton;
    private bool _companionVisible = true;

    public PetDashboardForm(PetGameService petService, IPetSceneComposer sceneComposer)
    {
        _petService = petService;
        _sceneComposer = sceneComposer;

        SetStyle(
            ControlStyles.AllPaintingInWmPaint |
            ControlStyles.OptimizedDoubleBuffer |
            ControlStyles.ResizeRedraw |
            ControlStyles.UserPaint,
            true);

        AutoScaleMode = AutoScaleMode.Dpi;
        DoubleBuffered = true;
        MinimumSize = new Size(1480, 920);
        StartPosition = FormStartPosition.CenterScreen;
        Text = "桌面宠物养成";
        BackColor = AppTheme.PageBottom;

        _titleLabel = CreateLabel(AppTheme.CreateTitleFont(26f, FontStyle.Bold), AppTheme.Ink, "桌面宠物养成");
        _subTitleLabel = CreateLabel(
            AppTheme.CreateBodyFont(9.4f),
            AppTheme.MutedInk,
            "纯本地单机桌宠，包含多存档、背包、事件、任务和小游戏。");
        _nameLabel = CreateLabel(AppTheme.CreateTitleFont(29f, FontStyle.Bold), AppTheme.Ink, "柚子");
        _stageLabel = CreatePillLabel();
        _moodLabel = CreatePillLabel();
        _headlineLabel = CreateLabel(AppTheme.CreateTitleFont(16f, FontStyle.Bold), AppTheme.Ink, string.Empty);
        _hintLabel = CreateLabel(AppTheme.CreateBodyFont(10f), AppTheme.MutedInk, string.Empty);
        _storyLabel = CreateLabel(AppTheme.CreateBodyFont(9.4f), AppTheme.MutedInk, string.Empty);
        _coinsValueLabel = CreateLabel(AppTheme.CreateDisplayFont(22f), AppTheme.Ink, "0");
        _streakValueLabel = CreateLabel(AppTheme.CreateDisplayFont(22f), AppTheme.Ink, "0");
        _growthLabel = CreateLabel(AppTheme.CreateDisplayFont(22f), AppTheme.Ink, "0%");
        _gemsValueLabel = CreateLabel(AppTheme.CreateDisplayFont(22f), AppTheme.Ink, "0");
        _themeLabel = CreateLabel(AppTheme.CreateBodyFont(9.4f, FontStyle.Bold), AppTheme.AccentTeal, string.Empty);
        _updatedLabel = CreateLabel(AppTheme.CreateBodyFont(8.6f), AppTheme.MutedInk, string.Empty);
        _storageLabel = CreateLabel(AppTheme.CreateBodyFont(8.6f), AppTheme.MutedInk, "本地存档路径会显示在这里");

        _renameTextBox = new TextBox
        {
            BorderStyle = BorderStyle.None,
            Font = AppTheme.CreateBodyFont(9.2f),
            Width = 150,
            BackColor = AppTheme.SurfaceRaised,
            ForeColor = AppTheme.Ink,
            Margin = new Padding(6, 10, 6, 0)
        };

        _avatar = new PetAvatarControl
        {
            Dock = DockStyle.Fill
        };

        _focusFlow = CreateVerticalFlow();
        _actionFlow = CreateWrapFlow();
        _inventoryFlow = CreateWrapFlow();
        _shopFlow = CreateWrapFlow();
        _tasksFlow = CreateVerticalFlow();
        _eventsFlow = CreateVerticalFlow();
        _savesFlow = CreateVerticalFlow();
        _miniGamesFlow = CreateWrapFlow();
        _metaFlow = CreateVerticalFlow();

        _toggleCompanionButton = CreateHeaderButton("隐藏桌宠卡");
        _refreshButton = CreateHeaderButton("刷新存档");
        _exitButton = CreateHeaderButton("退出");
        _createSaveButton = CreateHeaderButton("新建存档");
        _renameButton = CreateHeaderButton("改名");

        _toggleCompanionButton.Click += (_, _) =>
        {
            _companionVisible = !_companionVisible;
            _toggleCompanionButton.Text = _companionVisible ? "隐藏桌宠卡" : "显示桌宠卡";
            CompanionVisibilityChanged?.Invoke(_companionVisible);
        };

        _refreshButton.Click += async (_, _) => await RefreshDashboardAsync();
        _exitButton.Click += (_, _) => ExitRequested?.Invoke();
        _createSaveButton.Click += async (_, _) => await CreateSaveAsync();
        _renameButton.Click += async (_, _) => await RenamePetAsync();

        BuildLayout();

        _refreshTimer = new System.Windows.Forms.Timer { Interval = 45000 };
        _refreshTimer.Tick += async (_, _) => await RefreshDashboardAsync();
        _refreshTimer.Start();

        Shown += async (_, _) => await RefreshDashboardAsync();
    }

    public bool AllowClose { get; set; }

    public event Action<PetDashboardState, DesktopPetSceneFrame>? StateUpdated;

    public event Action<bool>? CompanionVisibilityChanged;

    public event Action? ExitRequested;

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        if (!AllowClose && e.CloseReason == CloseReason.UserClosing)
        {
            e.Cancel = true;
            Hide();
            return;
        }

        base.OnFormClosing(e);
    }

    protected override void OnPaintBackground(PaintEventArgs e)
    {
        using var background = new LinearGradientBrush(ClientRectangle, AppTheme.PageTop, AppTheme.PageBottom, LinearGradientMode.Vertical);
        e.Graphics.FillRectangle(background, ClientRectangle);

        using var topAura = new SolidBrush(Color.FromArgb(56, AppTheme.AccentGold));
        using var sideAura = new SolidBrush(Color.FromArgb(34, AppTheme.AccentTeal));
        using var sideAura2 = new SolidBrush(Color.FromArgb(24, AppTheme.AccentBlue));
        using var baseGlow = new SolidBrush(Color.FromArgb(36, Color.White));
        e.Graphics.FillEllipse(topAura, -100, -110, 400, 250);
        e.Graphics.FillEllipse(sideAura, Width - 360, 120, 290, 250);
        e.Graphics.FillEllipse(sideAura2, Width - 560, Height - 320, 340, 260);
        e.Graphics.FillEllipse(baseGlow, Width / 2 - 180, Height - 180, 360, 120);
    }

    public void SetCompanionVisible(bool visible)
    {
        _companionVisible = visible;
        _toggleCompanionButton.Text = visible ? "隐藏桌宠卡" : "显示桌宠卡";
    }

    private void BuildLayout()
    {
        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.Transparent,
            Padding = new Padding(28, 22, 28, 20),
            ColumnCount = 1,
            RowCount = 2
        };
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 138));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

        root.Controls.Add(BuildHeader(), 0, 0);
        root.Controls.Add(BuildBody(), 0, 1);

        Controls.Add(root);
    }

    private Control BuildHeader()
    {
        var shell = new RoundedPanel
        {
            Dock = DockStyle.Fill,
            FillColor = Color.FromArgb(222, AppTheme.SurfaceRaised),
            BorderColor = Color.FromArgb(190, AppTheme.CardBorder),
            Padding = new Padding(22, 16, 18, 14),
            CornerRadius = 28,
            ShadowDepth = 14,
            ShadowOpacity = 16
        };

        var header = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            BackColor = Color.Transparent
        };
        header.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 47f));
        header.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 53f));

        var titleStack = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.Transparent
        };
        _titleLabel.Location = new Point(8, 2);
        _titleLabel.Size = new Size(520, 40);
        _subTitleLabel.Location = new Point(10, 44);
        _subTitleLabel.Size = new Size(700, 24);
        titleStack.Controls.Add(_titleLabel);
        titleStack.Controls.Add(_subTitleLabel);

        var rightStack = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            BackColor = Color.Transparent
        };
        rightStack.RowStyles.Add(new RowStyle(SizeType.Absolute, 54));
        rightStack.RowStyles.Add(new RowStyle(SizeType.Absolute, 54));

        var buttonFlow = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.RightToLeft,
            WrapContents = false,
            BackColor = Color.Transparent,
            Padding = new Padding(0, 2, 0, 0)
        };
        buttonFlow.Controls.Add(_exitButton);
        buttonFlow.Controls.Add(_refreshButton);
        buttonFlow.Controls.Add(_toggleCompanionButton);
        buttonFlow.Controls.Add(_createSaveButton);

        var renameShell = new RoundedPanel
        {
            Dock = DockStyle.Right,
            Width = 350,
            FillColor = Color.FromArgb(214, AppTheme.SurfaceRaised),
            BorderColor = Color.FromArgb(175, AppTheme.CardBorder),
            CornerRadius = 18,
            Padding = new Padding(10, 10, 10, 10),
            ShadowDepth = 0,
            ShadowOpacity = 0,
            ShowHighlight = false,
            Margin = new Padding(0)
        };

        var renameRow = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.Transparent,
            ColumnCount = 2,
            RowCount = 1
        };
        renameRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
        renameRow.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 96));
        renameRow.Controls.Add(_renameTextBox, 0, 0);
        renameRow.Controls.Add(_renameButton, 1, 0);
        renameShell.Controls.Add(renameRow);

        rightStack.Controls.Add(buttonFlow, 0, 0);
        rightStack.Controls.Add(renameShell, 0, 1);

        header.Controls.Add(titleStack, 0, 0);
        header.Controls.Add(rightStack, 1, 0);
        shell.Controls.Add(header);
        return shell;
    }

    private Control BuildBody()
    {
        var body = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 3,
            RowCount = 1,
            BackColor = Color.Transparent
        };
        body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34.5f));
        body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32.5f));
        body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33f));
        body.Padding = new Padding(0, 12, 0, 0);

        body.Controls.Add(BuildLeftColumn(), 0, 0);
        body.Controls.Add(BuildMiddleColumn(), 1, 0);
        body.Controls.Add(BuildRightColumn(), 2, 0);

        return body;
    }

    private Control BuildLeftColumn()
    {
        var left = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            RowCount = 3,
            ColumnCount = 1,
            BackColor = Color.Transparent,
            Margin = new Padding(0, 0, 12, 0)
        };
        left.RowStyles.Add(new RowStyle(SizeType.Percent, 45f));
        left.RowStyles.Add(new RowStyle(SizeType.Percent, 22f));
        left.RowStyles.Add(new RowStyle(SizeType.Percent, 33f));

        left.Controls.Add(BuildHeroPanel(), 0, 0);
        left.Controls.Add(BuildFocusPanel(), 0, 1);
        left.Controls.Add(BuildSavePanel(), 0, 2);
        return left;
    }

    private Control BuildMiddleColumn()
    {
        var middle = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            RowCount = 4,
            ColumnCount = 1,
            BackColor = Color.Transparent,
            Margin = new Padding(6, 0, 6, 0)
        };
        middle.RowStyles.Add(new RowStyle(SizeType.Percent, 30f));
        middle.RowStyles.Add(new RowStyle(SizeType.Percent, 23.5f));
        middle.RowStyles.Add(new RowStyle(SizeType.Percent, 23.25f));
        middle.RowStyles.Add(new RowStyle(SizeType.Percent, 23.25f));

        middle.Controls.Add(BuildStatsPanel(), 0, 0);
        middle.Controls.Add(BuildActionPanel(), 0, 1);
        middle.Controls.Add(BuildInventoryPanel(), 0, 2);
        middle.Controls.Add(BuildShopPanel(), 0, 3);
        return middle;
    }

    private Control BuildRightColumn()
    {
        var right = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            RowCount = 4,
            ColumnCount = 1,
            BackColor = Color.Transparent,
            Margin = new Padding(12, 0, 0, 0)
        };
        right.RowStyles.Add(new RowStyle(SizeType.Percent, 25f));
        right.RowStyles.Add(new RowStyle(SizeType.Percent, 25f));
        right.RowStyles.Add(new RowStyle(SizeType.Percent, 25f));
        right.RowStyles.Add(new RowStyle(SizeType.Percent, 25f));

        right.Controls.Add(BuildMiniGamesPanel(), 0, 0);
        right.Controls.Add(BuildTasksPanel(), 0, 1);
        right.Controls.Add(BuildEventsPanel(), 0, 2);
        right.Controls.Add(BuildMetaPanel(), 0, 3);
        return right;
    }

    private Control BuildHeroPanel()
    {
        var heroPanel = CreateShellPanel();
        var heroLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            BackColor = Color.Transparent
        };
        heroLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42f));
        heroLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58f));

        var rightStack = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 8,
            BackColor = Color.Transparent
        };
        rightStack.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
        rightStack.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));
        rightStack.RowStyles.Add(new RowStyle(SizeType.Absolute, 30));
        rightStack.RowStyles.Add(new RowStyle(SizeType.Absolute, 60));
        rightStack.RowStyles.Add(new RowStyle(SizeType.Absolute, 52));
        rightStack.RowStyles.Add(new RowStyle(SizeType.Absolute, 94));
        rightStack.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
        rightStack.RowStyles.Add(new RowStyle(SizeType.Absolute, 60));

        var badgeFlow = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoSize = false,
            BackColor = Color.Transparent,
            Margin = new Padding(0),
            Padding = new Padding(0, 4, 0, 0)
        };
        badgeFlow.Controls.Add(_stageLabel);
        badgeFlow.Controls.Add(_moodLabel);

        _headlineLabel.Dock = DockStyle.Fill;
        _hintLabel.Dock = DockStyle.Fill;
        _hintLabel.MaximumSize = new Size(380, 0);
        _headlineLabel.MaximumSize = new Size(420, 0);
        _storyLabel.Dock = DockStyle.Fill;
        _storyLabel.MaximumSize = new Size(420, 0);
        _updatedLabel.Dock = DockStyle.Fill;
        _themeLabel.Dock = DockStyle.Fill;
        _storageLabel.Dock = DockStyle.Fill;

        var metrics = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 4,
            RowCount = 1,
            BackColor = Color.Transparent
        };
        metrics.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25f));
        metrics.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25f));
        metrics.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25f));
        metrics.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25f));
        metrics.Margin = new Padding(0, 4, 0, 0);
        metrics.Controls.Add(CreateMetricCard("金币", _coinsValueLabel, "商店与成长资源"), 0, 0);
        metrics.Controls.Add(CreateMetricCard("宝石", _gemsValueLabel, "稀有本地资源"), 1, 0);
        metrics.Controls.Add(CreateMetricCard("连护", _streakValueLabel, "连续照顾天数"), 2, 0);
        metrics.Controls.Add(CreateMetricCard("阶段", _growthLabel, "进化进度"), 3, 0);

        var headlineCard = new RoundedPanel
        {
            Dock = DockStyle.Fill,
            FillColor = Color.FromArgb(204, AppTheme.SurfaceRaised),
            BorderColor = Color.FromArgb(170, AppTheme.CardBorder),
            CornerRadius = 20,
            Padding = new Padding(18, 14, 18, 12),
            ShadowDepth = 0,
            ShadowOpacity = 0,
            ShowHighlight = false,
            Margin = new Padding(0, 4, 0, 0)
        };
        headlineCard.Controls.Add(_headlineLabel);

        var summaryCard = new RoundedPanel
        {
            Dock = DockStyle.Fill,
            FillColor = Color.FromArgb(194, AppTheme.Tint(AppTheme.AccentTeal, 0.92f)),
            BorderColor = Color.FromArgb(168, AppTheme.CardBorder),
            CornerRadius = 20,
            Padding = new Padding(18, 14, 18, 12),
            ShadowDepth = 0,
            ShadowOpacity = 0,
            ShowHighlight = false,
            Margin = new Padding(0, 4, 0, 0)
        };
        summaryCard.Controls.Add(_hintLabel);

        rightStack.Controls.Add(_nameLabel, 0, 0);
        rightStack.Controls.Add(badgeFlow, 0, 1);
        rightStack.Controls.Add(_themeLabel, 0, 2);
        rightStack.Controls.Add(headlineCard, 0, 3);
        rightStack.Controls.Add(summaryCard, 0, 4);
        rightStack.Controls.Add(metrics, 0, 5);

        var footerInfo = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.Transparent
        };
        _updatedLabel.Location = new Point(0, 0);
        _updatedLabel.Size = new Size(380, 20);
        _storageLabel.Location = new Point(0, 26);
        _storageLabel.Size = new Size(420, 28);
        footerInfo.Controls.Add(_updatedLabel);
        footerInfo.Controls.Add(_storageLabel);
        rightStack.Controls.Add(footerInfo, 0, 7);

        var storyCard = new RoundedPanel
        {
            Dock = DockStyle.Bottom,
            Height = 102,
            FillColor = Color.FromArgb(236, AppTheme.Tint(AppTheme.AccentGold, 0.9f)),
            BorderColor = Color.FromArgb(206, AppTheme.Mix(AppTheme.CardBorder, AppTheme.AccentGold, 0.18f)),
            Padding = new Padding(18, 16, 18, 14),
            Margin = new Padding(0, 12, 0, 0),
            CornerRadius = 22,
            ShadowDepth = 0,
            ShadowOpacity = 0
        };
        storyCard.Controls.Add(_storyLabel);

        var rightContainer = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.Transparent
        };
        rightContainer.Controls.Add(rightStack);
        rightContainer.Controls.Add(storyCard);

        heroLayout.Controls.Add(_avatar, 0, 0);
        heroLayout.Controls.Add(rightContainer, 1, 0);
        heroPanel.Controls.Add(heroLayout);
        return heroPanel;
    }

    private Control BuildFocusPanel()
    {
        return CreateSectionPanel("今日计划", "先补低状态，再把收益串起来。", _focusFlow);
    }

    private Control BuildSavePanel()
    {
        return CreateSectionPanel("存档列表", "切换和培养多个本地桌宠家庭。", _savesFlow);
    }

    private Control BuildStatsPanel()
    {
        var panel = CreateShellPanel();
        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            RowCount = 2,
            ColumnCount = 1,
            BackColor = Color.Transparent
        };
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 44));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
        layout.Controls.Add(CreateSectionTitle("状态面板", "当前激活存档里的宠物核心状态。"), 0, 0);

        var grid = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 3,
            BackColor = Color.Transparent,
            Padding = new Padding(0, 8, 0, 0)
        };
        grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
        grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
        grid.RowStyles.Add(new RowStyle(SizeType.Percent, 33.33f));
        grid.RowStyles.Add(new RowStyle(SizeType.Percent, 33.33f));
        grid.RowStyles.Add(new RowStyle(SizeType.Percent, 33.33f));

        for (var index = 0; index < 6; index++)
        {
            var card = new StatCardControl
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(index % 2 == 0 ? 0 : 8, index < 2 ? 0 : 8, index % 2 == 0 ? 8 : 0, 0)
            };
            _statCards.Add(card);
            grid.Controls.Add(card, index % 2, index / 2);
        }

        layout.Controls.Add(grid, 0, 1);
        panel.Controls.Add(layout);
        return panel;
    }

    private Control BuildActionPanel()
    {
        return CreateSectionPanel("核心互动", "每次互动都会立刻写回本地存档。", _actionFlow);
    }

    private Control BuildInventoryPanel()
    {
        return CreateSectionPanel("背包", "当前存档里可以消耗和使用的物品。", _inventoryFlow);
    }

    private Control BuildShopPanel()
    {
        return CreateSectionPanel("温馨商店", "补充养成消耗品和长期成长道具。", _shopFlow);
    }

    private Control BuildMiniGamesPanel()
    {
        return CreateSectionPanel("小游戏", "用短时间换金币、成长和陪伴反馈。", _miniGamesFlow);
    }

    private Control BuildTasksPanel()
    {
        return CreateSectionPanel("每日任务", "简单日常能把成长循环稳稳跑起来。", _tasksFlow);
    }

    private Control BuildEventsPanel()
    {
        return CreateSectionPanel("事件记录", "最近的剧情节点和本地存档时间线。", _eventsFlow);
    }

    private Control BuildMetaPanel()
    {
        return CreateSectionPanel("版本说明", "当前本地版本状态和后续扩展方向。", _metaFlow);
    }

    private RoundedPanel CreateShellPanel()
    {
        return new RoundedPanel
        {
            Dock = DockStyle.Fill,
            FillColor = Color.FromArgb(236, AppTheme.SurfaceRaised),
            BorderColor = Color.FromArgb(198, AppTheme.CardBorder),
            Margin = new Padding(0, 0, 0, 14),
            Padding = new Padding(26, 22, 26, 24),
            CornerRadius = 30,
            ShadowDepth = 16,
            ShadowOpacity = 18
        };
    }

    private Control CreateSectionPanel(string title, string subtitle, Control body)
    {
        var panel = CreateShellPanel();
        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            RowCount = 2,
            ColumnCount = 1,
            BackColor = Color.Transparent
        };
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 46));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
        layout.Controls.Add(CreateSectionTitle(title, subtitle), 0, 0);
        layout.Controls.Add(body, 0, 1);
        panel.Controls.Add(layout);
        return panel;
    }

    private async Task RefreshDashboardAsync()
    {
        try
        {
            var dashboard = await _petService.GetDashboardAsync();
            ApplyDashboard(dashboard);
        }
        catch (Exception ex)
        {
            _headlineLabel.Text = "存档同步失败";
            _hintLabel.Text = ex.Message;
        }
    }

    private void ApplyDashboard(PetDashboardState dashboard)
    {
        var scene = _sceneComposer.Compose(dashboard);
        var accent = AppTheme.FromHex(dashboard.AccentHex);

        _nameLabel.Text = $"{dashboard.Name} / {dashboard.SpeciesTitle}";
        _renameTextBox.Text = dashboard.Name;
        _stageLabel.Text = dashboard.StageLabel;
        _moodLabel.Text = dashboard.MoodLabel;
        _stageLabel.BackColor = Color.FromArgb(235, AppTheme.Tint(accent, 0.76f));
        _moodLabel.BackColor = Color.FromArgb(235, AppTheme.Tint(accent, 0.85f));
        _headlineLabel.Text = dashboard.StatusHeadline;
        _hintLabel.Text = dashboard.AmbientHint;
        _storyLabel.Text = dashboard.LastStoryBeat;
        _coinsValueLabel.Text = dashboard.Coins.ToString();
        _gemsValueLabel.Text = dashboard.Gems.ToString();
        _streakValueLabel.Text = $"{dashboard.StreakDays}天";
        _growthLabel.Text = $"{Math.Round(dashboard.StageProgress * 100d):0}%";
        _themeLabel.Text = $"当前主题 / {dashboard.CurrentTheme}";
        _updatedLabel.Text = $"最近自动保存：{AppTheme.FormatTime(dashboard.LastUpdatedLocal)}";
        _storageLabel.Text = $"当前存档：{dashboard.SlotName} / 本地目录：%LOCALAPPDATA%\\DesktopPetSuite";
        _avatar.Scene = scene;

        for (var index = 0; index < _statCards.Count && index < dashboard.Stats.Count; index++)
        {
            var stat = dashboard.Stats[index];
            _statCards[index].Title = stat.Label;
            _statCards[index].Value = stat.Value;
            _statCards[index].Hint = stat.Hint;
            _statCards[index].AccentColor = AppTheme.FromHex(stat.AccentHex);
        }

        PopulateFocus(dashboard, accent);
        PopulateActions(dashboard);
        PopulateInventory(dashboard);
        PopulateShop(dashboard);
        PopulateTasks(dashboard);
        PopulateEvents(dashboard);
        PopulateSaveSlots(dashboard);
        PopulateMiniGames(dashboard);
        PopulateMetaNotes();

        StateUpdated?.Invoke(dashboard, scene);
    }

    private void PopulateFocus(PetDashboardState dashboard, Color accent)
    {
        _focusFlow.Controls.Clear();
        foreach (var focus in dashboard.DailyFocus)
        {
            _focusFlow.Controls.Add(CreateFocusItem(focus, accent, 480, 78));
        }
    }

    private void PopulateActions(PetDashboardState dashboard)
    {
        _actionFlow.Controls.Clear();
        foreach (var action in dashboard.Actions)
        {
            var button = new ActionChipButton
            {
                Text = action.Title,
                Tag = action.Description,
                MetaText = action.MetaText,
                ActionType = action.Action,
                AccentColor = AppTheme.FromHex(action.AccentHex),
                Margin = new Padding(0, 0, 12, 12)
            };
            button.Click += async (_, _) => await PerformActionAsync(action.Action);
            _actionFlow.Controls.Add(button);
        }
    }

    private void PopulateInventory(PetDashboardState dashboard)
    {
        _inventoryFlow.Controls.Clear();
        foreach (var item in dashboard.Inventory)
        {
            _inventoryFlow.Controls.Add(
                new InfoCardControl
                {
                    Width = 250,
                    Height = 116,
                    Title = item.Title,
                    Meta = $"{item.CategoryLabel} / 数量 {item.Quantity}",
                    Subtitle = item.Description,
                    AccentColor = AppTheme.FromHex(item.AccentHex),
                    Margin = new Padding(0, 0, 12, 12)
                });
        }
    }

    private void PopulateShop(PetDashboardState dashboard)
    {
        _shopFlow.Controls.Clear();
        foreach (var item in dashboard.ShopItems)
        {
            var card = new InfoCardControl
            {
                Width = 250,
                Height = 124,
                Title = item.Title,
                Meta = $"{item.CategoryLabel} / {item.CoinCost}金币 + {item.GemCost}宝石",
                Subtitle = $"{item.Description} / 每组 {item.BundleQuantity} 件",
                AccentColor = AppTheme.FromHex(item.AccentHex),
                Margin = new Padding(0, 0, 12, 12)
            };
            card.Click += async (_, _) => await BuyShopItemAsync(item.ItemId);
            _shopFlow.Controls.Add(card);
        }
    }

    private void PopulateTasks(PetDashboardState dashboard)
    {
        _tasksFlow.Controls.Clear();
        foreach (var task in dashboard.Tasks)
        {
            var accent = task.IsReadyToClaim ? AppTheme.AccentGold : task.IsClaimed ? AppTheme.AccentBlue : AppTheme.AccentTeal;
            var card = CreateFocusItem($"{task.Title} / {task.ProgressLabel} / {task.RewardLabel}\n{task.Description}", accent, 392, 86);
            if (task.IsReadyToClaim)
            {
                BindAsyncClick(card, () => PerformActionAsync(PetActionType.ClaimTaskReward));
            }

            _tasksFlow.Controls.Add(card);
        }
    }

    private void PopulateEvents(PetDashboardState dashboard)
    {
        _eventsFlow.Controls.Clear();
        foreach (var entry in dashboard.Events.Take(6))
        {
            _eventsFlow.Controls.Add(
                CreateFocusItem($"{entry.Title} / {entry.CategoryLabel} / {entry.HappenedLabel}\n{entry.Description}", AppTheme.FromHex(entry.AccentHex), 392, 92));
        }
    }

    private void PopulateSaveSlots(PetDashboardState dashboard)
    {
        _savesFlow.Controls.Clear();
        foreach (var save in dashboard.SaveSlots)
        {
            var card = CreateFocusItem(
                $"{save.SlotName} / {save.PetName} / {save.StageLabel} / {save.MoodLabel}\n{save.CoverNote} / 上次游玩 {save.LastPlayedLabel}",
                AppTheme.FromHex(save.AccentHex),
                480,
                96);
            BindAsyncClick(card, () => SwitchSaveAsync(save.SlotId));
            _savesFlow.Controls.Add(card);
        }
    }

    private void PopulateMiniGames(PetDashboardState dashboard)
    {
        _miniGamesFlow.Controls.Clear();
        foreach (var game in dashboard.MiniGames)
        {
            var card = new InfoCardControl
            {
                Width = 250,
                Height = 124,
                Title = game.Title,
                Meta = $"最高分 {game.HighScore} / 已玩 {game.SessionsPlayed} 次",
                Subtitle = $"{game.Description} / {game.RewardHint}",
                AccentColor = AppTheme.FromHex(game.AccentHex),
                Margin = new Padding(0, 0, 12, 12)
            };
            card.Click += async (_, _) => await LaunchMiniGameAsync(game.GameKey);
            _miniGamesFlow.Controls.Add(card);
        }
    }

    private void PopulateMetaNotes()
    {
        _metaFlow.Controls.Clear();
        _metaFlow.Controls.Add(CreateFocusItem("当前是纯单机版本 / 多存档位 / 每次互动后自动保存。", AppTheme.AccentTeal, 392, 74));
        _metaFlow.Controls.Add(CreateFocusItem("下一步重点 / 更丰富美术资源 / 安装体验 / 更多小游戏。", AppTheme.AccentGold, 392, 74));
        _metaFlow.Controls.Add(CreateFocusItem("未来扩展 macOS / 复用业务层 / 只替换桌面壳与渲染层。", AppTheme.AccentBlue, 392, 74));
    }

    private async Task PerformActionAsync(PetActionType action)
    {
        try
        {
            var result = await _petService.PerformActionAsync(action);
            ApplyDashboard(result.Dashboard);
            _storyLabel.Text = result.Feedback;
        }
        catch (Exception ex)
        {
            _storyLabel.Text = ex.Message;
        }
    }

    private async Task CreateSaveAsync()
    {
        ApplyDashboard(await _petService.CreateSlotAsync());
    }

    private async Task RenamePetAsync()
    {
        var result = await _petService.RenamePetAsync(_renameTextBox.Text);
        ApplyDashboard(result.Dashboard);
        _storyLabel.Text = result.Feedback;
    }

    private async Task SwitchSaveAsync(string slotId)
    {
        ApplyDashboard(await _petService.SwitchSlotAsync(slotId));
    }

    private async Task BuyShopItemAsync(string itemId)
    {
        var result = await _petService.BuyShopItemAsync(itemId);
        ApplyDashboard(result.Dashboard);
        _storyLabel.Text = result.Feedback;
    }

    private async Task LaunchMiniGameAsync(string gameKey)
    {
        if (!Enum.TryParse<MiniGameType>(gameKey, out var gameType))
        {
            return;
        }

        using var miniGame = new MiniGameForm(gameType);
        if (miniGame.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        var result = await _petService.PlayMiniGameAsync(gameType, miniGame.FinalScore);
        ApplyDashboard(result.Dashboard);
        _storyLabel.Text = result.Feedback;
    }

    private static FlowLayoutPanel CreateVerticalFlow()
    {
        return new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            AutoScroll = true,
            BackColor = Color.Transparent,
            Padding = new Padding(0, 2, 0, 0)
        };
    }

    private static FlowLayoutPanel CreateWrapFlow()
    {
        return new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            WrapContents = true,
            AutoScroll = true,
            BackColor = Color.Transparent,
            Padding = new Padding(0, 4, 0, 0)
        };
    }

    private static void BindAsyncClick(Control root, Func<Task> asyncAction)
    {
        async void Handler(object? _, EventArgs __)
        {
            await asyncAction();
        }

        AttachClick(root, Handler);
    }

    private static void AttachClick(Control control, EventHandler handler)
    {
        control.Click += handler;
        foreach (Control child in control.Controls)
        {
            AttachClick(child, handler);
        }
    }

    private static Label CreateLabel(Font font, Color color, string text)
    {
        return new Label
        {
            AutoSize = false,
            Text = text,
            Font = font,
            ForeColor = color,
            BackColor = Color.Transparent
        };
    }

    private static Label CreatePillLabel()
    {
        return new Label
        {
            AutoSize = true,
            Padding = new Padding(12, 6, 12, 6),
            Margin = new Padding(0, 0, 10, 0),
            Font = AppTheme.CreateBodyFont(8.6f, FontStyle.Bold),
            ForeColor = AppTheme.Ink,
            BackColor = Color.FromArgb(220, 248, 232, 219)
        };
    }

    private static Button CreateHeaderButton(string text)
    {
        var button = new ToolbarButton
        {
            Text = text,
            Width = text == "退出" ? 110 : 126,
            Height = 42,
            Margin = new Padding(10, 0, 0, 0),
            IsPrimary = text is "新建存档" or "改名",
            AccentColor = text switch
            {
                "退出" => AppTheme.AccentBlue,
                "刷新存档" => AppTheme.AccentTeal,
                "隐藏桌宠卡" => AppTheme.AccentGold,
                "显示桌宠卡" => AppTheme.AccentGold,
                "改名" => AppTheme.AccentTeal,
                _ => AppTheme.AccentCoral
            }
        };
        return button;
    }

    private static Control CreateSectionTitle(string title, string subtitle)
    {
        var panel = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.Transparent
        };

        var titleLabel = CreateLabel(AppTheme.CreateTitleFont(13f, FontStyle.Bold), AppTheme.Ink, title);
        titleLabel.Dock = DockStyle.Top;
        titleLabel.Height = 22;

        var subtitleLabel = CreateLabel(AppTheme.CreateBodyFont(8.6f), AppTheme.MutedInk, subtitle);
        subtitleLabel.Dock = DockStyle.Bottom;
        subtitleLabel.Height = 18;

        panel.Controls.Add(subtitleLabel);
        panel.Controls.Add(titleLabel);

        var divider = new Panel
        {
            Dock = DockStyle.Bottom,
            Height = 1,
            BackColor = Color.FromArgb(92, AppTheme.CardBorder)
        };
        panel.Controls.Add(divider);
        return panel;
    }

    private static Control CreateMetricCard(string title, Label valueLabel, string subtitle)
    {
        var card = new RoundedPanel
        {
            Dock = DockStyle.Fill,
            FillColor = Color.FromArgb(214, AppTheme.SurfaceRaised),
            BorderColor = Color.FromArgb(148, AppTheme.CardBorder),
            Padding = new Padding(14, 12, 12, 10),
            Margin = new Padding(0, 0, 8, 0),
            CornerRadius = 20,
            ShadowDepth = 0,
            ShadowOpacity = 0
        };

        var titleLabel = CreateLabel(AppTheme.CreateBodyFont(8.2f, FontStyle.Bold), AppTheme.MutedInk, title);
        titleLabel.Dock = DockStyle.Top;
        titleLabel.Height = 18;
        valueLabel.Dock = DockStyle.Top;
        valueLabel.Height = 32;

        var subtitleLabel = CreateLabel(AppTheme.CreateBodyFont(7.6f), AppTheme.MutedInk, subtitle);
        subtitleLabel.Dock = DockStyle.Fill;

        card.Controls.Add(subtitleLabel);
        card.Controls.Add(valueLabel);
        card.Controls.Add(titleLabel);
        return card;
    }

    private static RoundedPanel CreateFocusItem(string text, Color accent, int width, int height)
    {
        var container = new RoundedPanel
        {
            Width = width,
            Height = height,
            FillColor = Color.FromArgb(232, AppTheme.SurfaceRaised),
            BorderColor = Color.FromArgb(190, AppTheme.Mix(AppTheme.CardBorder, accent, 0.18f)),
            Margin = new Padding(0, 0, 0, 12),
            Padding = new Padding(18, 12, 16, 12),
            Cursor = Cursors.Hand,
            CornerRadius = 22,
            ShadowDepth = 8,
            ShadowOpacity = 10
        };

        var dot = new Panel
        {
            Width = 12,
            Height = 12,
            BackColor = Color.Transparent,
            Location = new Point(18, 16)
        };
        dot.Paint += (_, e) =>
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using var glow = new SolidBrush(AppTheme.WithAlpha(accent, 70));
            using var brush = new SolidBrush(accent);
            e.Graphics.FillEllipse(glow, -2, -2, dot.Width + 3, dot.Height + 3);
            e.Graphics.FillEllipse(brush, 0, 0, dot.Width - 1, dot.Height - 1);
        };

        var textLabel = CreateLabel(AppTheme.CreateBodyFont(8.8f), AppTheme.Ink, text);
        textLabel.Location = new Point(40, 10);
        textLabel.Size = new Size(width - 62, height - 18);

        container.Controls.Add(textLabel);
        container.Controls.Add(dot);
        return container;
    }
}
