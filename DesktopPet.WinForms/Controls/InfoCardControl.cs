using System.Drawing.Drawing2D;
using DesktopPet.WinForms.Styling;

namespace DesktopPet.WinForms.Controls;

internal sealed class InfoCardControl : Control
{
    private string _title = string.Empty;
    private string _subtitle = string.Empty;
    private string _meta = string.Empty;
    private Color _accentColor = AppTheme.AccentGold;
    private bool _hovered;
    private bool _pressed;

    public InfoCardControl()
    {
        SetStyle(
            ControlStyles.AllPaintingInWmPaint |
            ControlStyles.ResizeRedraw |
            ControlStyles.OptimizedDoubleBuffer |
            ControlStyles.SupportsTransparentBackColor |
            ControlStyles.UserPaint,
            true);

        Size = new Size(260, 116);
        BackColor = Color.Transparent;
        Cursor = Cursors.Hand;
    }

    public string Title
    {
        get => _title;
        set
        {
            _title = value;
            Invalidate();
        }
    }

    public string Subtitle
    {
        get => _subtitle;
        set
        {
            _subtitle = value;
            Invalidate();
        }
    }

    public string Meta
    {
        get => _meta;
        set
        {
            _meta = value;
            Invalidate();
        }
    }

    public Color AccentColor
    {
        get => _accentColor;
        set
        {
            _accentColor = value;
            Invalidate();
        }
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        PaintParentSurface(e);
        var lift = _pressed ? 1 : 0;
        var bounds = new Rectangle(0, 0, Width - 1, Height - 9);
        var surfaceBounds = new Rectangle(bounds.X, bounds.Y + lift, bounds.Width, bounds.Height);
        var shadowBounds = new Rectangle(6, 10, Width - 13, Height - 17);
        var fillStart = AppTheme.Mix(AppTheme.SurfaceRaised, AppTheme.Tint(AccentColor, 0.86f), _hovered ? 0.58f : 0.42f);
        var fillEnd = AppTheme.Mix(AppTheme.Surface, AppTheme.Tint(AccentColor, 0.93f), _hovered ? 0.84f : 0.68f);

        using var shadowPath = AppTheme.CreateRoundedPath(shadowBounds, 24);
        using var shadowBrush = new PathGradientBrush(shadowPath)
        {
            CenterColor = Color.FromArgb(_pressed ? 10 : 22, AppTheme.ShadowInk),
            SurroundColors = [Color.FromArgb(0, AppTheme.ShadowInk)]
        };
        using var path = AppTheme.CreateRoundedPath(surfaceBounds, 24);
        using var fill = new LinearGradientBrush(surfaceBounds, fillStart, fillEnd, LinearGradientMode.Vertical);
        using var border = new Pen(AppTheme.Mix(AppTheme.Tint(AccentColor, 0.62f), AccentColor, _hovered ? 0.22f : 0.08f), 1.15f);
        using var highlight = new Pen(Color.FromArgb(_hovered ? 82 : 52, Color.White), 1f);
        using var accentField = new SolidBrush(AppTheme.WithAlpha(AccentColor, _hovered ? 42 : 28));
        using var accentBrush = new SolidBrush(AccentColor);
        using var titleBrush = new SolidBrush(AppTheme.Ink);
        using var subtitleBrush = new SolidBrush(AppTheme.MutedInk);
        using var metaBrush = new SolidBrush(AppTheme.Shade(AccentColor, 0.12f));

        e.Graphics.FillPath(shadowBrush, shadowPath);
        e.Graphics.FillPath(fill, path);
        e.Graphics.FillEllipse(accentField, surfaceBounds.Right - 78, surfaceBounds.Y + 10, 48, 48);
        e.Graphics.DrawPath(border, path);
        e.Graphics.DrawArc(highlight, surfaceBounds.X + 1, surfaceBounds.Y + 1, surfaceBounds.Width - 2, 26, 180, 180);
        e.Graphics.FillEllipse(accentBrush, 18, 18 + lift, 10, 10);

        TextRenderer.DrawText(
            e.Graphics,
            Title,
            AppTheme.CreateBodyFont(10.2f, FontStyle.Bold),
            new Rectangle(36, 12 + lift, Width - 62, 24),
            titleBrush.Color,
            TextFormatFlags.Left | TextFormatFlags.EndEllipsis);
        TextRenderer.DrawText(
            e.Graphics,
            Meta,
            AppTheme.CreateBodyFont(8.6f, FontStyle.Bold),
            new Rectangle(36, 38 + lift, Width - 62, 18),
            metaBrush.Color,
            TextFormatFlags.Left | TextFormatFlags.EndEllipsis);
        TextRenderer.DrawText(
            e.Graphics,
            Subtitle,
            AppTheme.CreateBodyFont(8.6f),
            new Rectangle(18, 62 + lift, Width - 36, 42),
            subtitleBrush.Color,
            TextFormatFlags.WordBreak | TextFormatFlags.EndEllipsis);
    }

    private void PaintParentSurface(PaintEventArgs e)
    {
        if (Parent is null)
        {
            return;
        }

        var state = e.Graphics.Save();
        e.Graphics.TranslateTransform(-Left, -Top);
        var parentBounds = new Rectangle(Point.Empty, Parent.Size);
        using var args = new PaintEventArgs(e.Graphics, parentBounds);
        InvokePaintBackground(Parent, args);
        InvokePaint(Parent, args);
        e.Graphics.Restore(state);
    }

    protected override void OnMouseEnter(EventArgs e)
    {
        _hovered = true;
        Invalidate();
        base.OnMouseEnter(e);
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        _hovered = false;
        _pressed = false;
        Invalidate();
        base.OnMouseLeave(e);
    }

    protected override void OnMouseDown(MouseEventArgs e)
    {
        if (e.Button == MouseButtons.Left)
        {
            _pressed = true;
            Invalidate();
        }

        base.OnMouseDown(e);
    }

    protected override void OnMouseUp(MouseEventArgs e)
    {
        _pressed = false;
        Invalidate();
        base.OnMouseUp(e);
    }
}
