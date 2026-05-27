using System.Drawing.Drawing2D;
using DesktopPet.WinForms.Styling;

namespace DesktopPet.WinForms.Controls;

internal sealed class ToolbarButton : Button
{
    private bool _hovered;
    private bool _pressed;

    public ToolbarButton()
    {
        SetStyle(
            ControlStyles.AllPaintingInWmPaint |
            ControlStyles.ResizeRedraw |
            ControlStyles.OptimizedDoubleBuffer |
            ControlStyles.SupportsTransparentBackColor |
            ControlStyles.UserPaint,
            true);

        FlatStyle = FlatStyle.Flat;
        FlatAppearance.BorderSize = 0;
        Cursor = Cursors.Hand;
        BackColor = Color.Transparent;
        ForeColor = AppTheme.Ink;
        Width = 126;
        Height = 42;
        Font = AppTheme.CreateBodyFont(9f, FontStyle.Bold);
    }

    public bool IsPrimary { get; set; }

    public Color AccentColor { get; set; } = AppTheme.AccentCoral;

    protected override void OnPaint(PaintEventArgs e)
    {
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        PaintParentSurface(e);

        var lift = _pressed ? 1 : 0;
        var bounds = new Rectangle(0, 0, Width - 1, Height - 7);
        var surfaceBounds = new Rectangle(bounds.X, bounds.Y + lift, bounds.Width, bounds.Height);
        var shadowBounds = new Rectangle(4, 7, Width - 9, Height - 13);

        var fillStart = IsPrimary
            ? AppTheme.Mix(AppTheme.Tint(AccentColor, 0.78f), AppTheme.SurfaceRaised, _hovered ? 0.22f : 0.34f)
            : AppTheme.Mix(AppTheme.SurfaceRaised, AppTheme.PageTop, _hovered ? 0.16f : 0.08f);
        var fillEnd = IsPrimary
            ? AppTheme.Mix(AppTheme.Tint(AccentColor, 0.9f), AppTheme.Surface, _hovered ? 0.2f : 0.32f)
            : AppTheme.Mix(AppTheme.Surface, AppTheme.PageBottom, _hovered ? 0.18f : 0.1f);
        var borderColor = IsPrimary
            ? AppTheme.Mix(AppTheme.Tint(AccentColor, 0.45f), AccentColor, _hovered ? 0.34f : 0.12f)
            : AppTheme.Mix(AppTheme.CardBorder, AppTheme.AccentGold, _hovered ? 0.16f : 0.04f);

        using var shadowPath = AppTheme.CreateRoundedPath(shadowBounds, 18);
        using var shadowBrush = new PathGradientBrush(shadowPath)
        {
            CenterColor = Color.FromArgb(_pressed ? 8 : 18, AppTheme.ShadowInk),
            SurroundColors = [Color.FromArgb(0, AppTheme.ShadowInk)]
        };
        using var path = AppTheme.CreateRoundedPath(surfaceBounds, 18);
        using var fill = new LinearGradientBrush(surfaceBounds, fillStart, fillEnd, LinearGradientMode.Vertical);
        using var border = new Pen(borderColor, 1.15f);
        using var highlight = new Pen(Color.FromArgb(_hovered ? 76 : 48, Color.White), 1f);
        using var textBrush = new SolidBrush(IsPrimary ? AppTheme.Shade(AccentColor, 0.45f) : AppTheme.Ink);

        e.Graphics.FillPath(shadowBrush, shadowPath);
        e.Graphics.FillPath(fill, path);
        e.Graphics.DrawPath(border, path);
        e.Graphics.DrawArc(highlight, surfaceBounds.X + 1, surfaceBounds.Y + 1, surfaceBounds.Width - 2, 22, 180, 180);

        TextRenderer.DrawText(
            e.Graphics,
            Text,
            Font,
            new Rectangle(0, 0 + lift, Width, Height - 8),
            textBrush.Color,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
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

    protected override void OnMouseDown(MouseEventArgs mevent)
    {
        if (mevent.Button == MouseButtons.Left)
        {
            _pressed = true;
            Invalidate();
        }

        base.OnMouseDown(mevent);
    }

    protected override void OnMouseUp(MouseEventArgs mevent)
    {
        _pressed = false;
        Invalidate();
        base.OnMouseUp(mevent);
    }
}
