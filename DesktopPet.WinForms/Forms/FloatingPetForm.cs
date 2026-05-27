using System.Drawing.Drawing2D;
using DesktopPet.Application.Models;
using DesktopPet.Presentation.Abstractions.Scenes;
using DesktopPet.WinForms.Controls;
using DesktopPet.WinForms.Styling;

namespace DesktopPet.WinForms.Forms;

internal sealed class FloatingPetForm : Form
{
    private readonly PetAvatarControl _avatar;
    private readonly Label _nameLabel;
    private readonly Label _hintLabel;
    private Point _dragOrigin;
    private Point _windowOrigin;
    private bool _dragging;

    public FloatingPetForm()
    {
        SetStyle(
            ControlStyles.AllPaintingInWmPaint |
            ControlStyles.OptimizedDoubleBuffer |
            ControlStyles.ResizeRedraw |
            ControlStyles.UserPaint,
            true);

        AutoScaleMode = AutoScaleMode.Dpi;
        FormBorderStyle = FormBorderStyle.None;
        StartPosition = FormStartPosition.Manual;
        ShowInTaskbar = false;
        TopMost = true;
        Width = 286;
        Height = 376;
        Padding = new Padding(18, 16, 18, 20);
        BackColor = AppTheme.PageBottom;

        _avatar = new PetAvatarControl
        {
            Dock = DockStyle.Top,
            Height = 224,
            Margin = new Padding(0),
            RenderBubble = false
        };

        _nameLabel = new Label
        {
            Dock = DockStyle.Top,
            Height = 34,
            Font = AppTheme.CreateTitleFont(12f, FontStyle.Bold),
            ForeColor = AppTheme.Ink,
            BackColor = Color.Transparent,
            TextAlign = ContentAlignment.MiddleCenter,
            Text = "柚子"
        };

        _hintLabel = new Label
        {
            Dock = DockStyle.Fill,
            Font = AppTheme.CreateBodyFont(8.8f),
            ForeColor = AppTheme.MutedInk,
            BackColor = Color.Transparent,
            TextAlign = ContentAlignment.TopCenter,
            Padding = new Padding(18, 8, 18, 0),
            Text = "双击打开养成面板"
        };

        Controls.Add(_hintLabel);
        Controls.Add(_nameLabel);
        Controls.Add(_avatar);

        RegisterDrag(this);
        RegisterDrag(_avatar);
        RegisterDrag(_nameLabel);
        RegisterDrag(_hintLabel);

        DoubleClick += (_, _) => DashboardRequested?.Invoke();
        Shown += (_, _) => PositionNearBottomRight();
    }

    public bool AllowClose { get; set; }

    public event Action? DashboardRequested;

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

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);

        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        var bounds = new Rectangle(10, 10, Width - 20, Height - 20);

        using var shadowPath = AppTheme.CreateRoundedPath(new Rectangle(bounds.X + 6, bounds.Y + 10, bounds.Width - 4, bounds.Height - 4), 34);
        using var shadowBrush = new PathGradientBrush(shadowPath)
        {
            CenterColor = Color.FromArgb(34, AppTheme.ShadowInk),
            SurroundColors = [Color.FromArgb(0, AppTheme.ShadowInk)]
        };
        e.Graphics.FillPath(shadowBrush, shadowPath);

        using var cardPath = AppTheme.CreateRoundedPath(bounds, 34);
        using var cardFill = new LinearGradientBrush(bounds, Color.FromArgb(248, 252, 249, 244), Color.FromArgb(248, 255, 239, 232), LinearGradientMode.Vertical);
        using var border = new Pen(AppTheme.CardBorder, 1.1f);
        e.Graphics.FillPath(cardFill, cardPath);
        e.Graphics.DrawPath(border, cardPath);

        using var glow = new SolidBrush(Color.FromArgb(34, AppTheme.AccentGold));
        e.Graphics.FillEllipse(glow, 24, 24, 120, 72);
    }

    public void UpdateScene(PetDashboardState dashboard, DesktopPetSceneFrame scene)
    {
        _avatar.Scene = scene;
        _nameLabel.Text = $"{dashboard.Name} / {dashboard.MoodLabel}";
        _hintLabel.Text = dashboard.StatusHeadline;
    }

    private void PositionNearBottomRight()
    {
        var screen = Screen.PrimaryScreen?.WorkingArea ?? new Rectangle(0, 0, 1920, 1080);
        Location = new Point(screen.Right - Width - 28, screen.Bottom - Height - 36);
        UpdateWindowRegion();
    }

    protected override void OnResize(EventArgs e)
    {
        base.OnResize(e);
        UpdateWindowRegion();
    }

    private void RegisterDrag(Control control)
    {
        control.MouseDown += (_, e) =>
        {
            if (e.Button != MouseButtons.Left)
            {
                return;
            }

            _dragging = true;
            _dragOrigin = Control.MousePosition;
            _windowOrigin = Location;
        };

        control.MouseMove += (_, _) =>
        {
            if (!_dragging)
            {
                return;
            }

            var current = Control.MousePosition;
            var offset = new Size(current.X - _dragOrigin.X, current.Y - _dragOrigin.Y);
            Location = new Point(_windowOrigin.X + offset.Width, _windowOrigin.Y + offset.Height);
        };

        control.MouseUp += (_, e) =>
        {
            if (e.Button == MouseButtons.Left)
            {
                _dragging = false;
            }
        };
    }

    private void UpdateWindowRegion()
    {
        if (Width <= 0 || Height <= 0)
        {
            return;
        }

        using var path = AppTheme.CreateRoundedPath(new Rectangle(4, 4, Width - 8, Height - 8), 34);
        Region = new Region(path);
    }
}
