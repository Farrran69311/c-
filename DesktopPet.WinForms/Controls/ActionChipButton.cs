using System.Drawing.Drawing2D;
using DesktopPet.Core.Enums;
using DesktopPet.WinForms.Styling;

namespace DesktopPet.WinForms.Controls;

internal sealed class ActionChipButton : Button
{
    private string _metaText = string.Empty;
    private Color _accentColor = AppTheme.AccentCoral;
    private bool _hovered;
    private bool _pressed;

    public ActionChipButton()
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
        Height = 102;
        Width = 272;
        Font = AppTheme.CreateTitleFont(11f, FontStyle.Bold);
        ForeColor = AppTheme.Ink;
        TextAlign = ContentAlignment.MiddleLeft;
        BackColor = Color.Transparent;
    }

    public PetActionType ActionType { get; set; }

    public string MetaText
    {
        get => _metaText;
        set
        {
            _metaText = value;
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

    protected override void OnPaint(PaintEventArgs pevent)
    {
        pevent.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        PaintParentSurface(pevent);

        var contentShift = _pressed ? 2 : 0;
        var bounds = new Rectangle(0, 0, Width - 1, Height - 9);
        var surfaceBounds = new Rectangle(bounds.X, bounds.Y + contentShift, bounds.Width, bounds.Height);
        var shadowBounds = new Rectangle(6, 10, Width - 13, Height - 17);
        var fillStart = AppTheme.Mix(AppTheme.SurfaceRaised, AppTheme.Tint(AccentColor, 0.78f), _hovered ? 0.72f : 0.54f);
        var fillEnd = AppTheme.Mix(AppTheme.Surface, AppTheme.Tint(AccentColor, 0.9f), _hovered ? 0.88f : 0.68f);
        var borderColor = AppTheme.Mix(AppTheme.Tint(AccentColor, 0.48f), AccentColor, _hovered ? 0.35f : 0.12f);
        var accentGlow = AppTheme.WithAlpha(AccentColor, _hovered ? 92 : 58);

        using var shadowPath = AppTheme.CreateRoundedPath(shadowBounds, 28);
        using var shadowBrush = new PathGradientBrush(shadowPath)
        {
            CenterColor = Color.FromArgb(_pressed ? 12 : 28, AppTheme.ShadowInk),
            SurroundColors = [Color.FromArgb(0, AppTheme.ShadowInk)]
        };
        using var path = AppTheme.CreateRoundedPath(surfaceBounds, 26);
        using var fill = new LinearGradientBrush(surfaceBounds, fillStart, fillEnd, LinearGradientMode.Vertical);
        using var glow = new SolidBrush(accentGlow);
        using var border = new Pen(borderColor, 1.35f);
        using var highlight = new Pen(Color.FromArgb(_hovered ? 88 : 54, Color.White), 1f);
        using var accent = new SolidBrush(AccentColor);
        using var titleBrush = new SolidBrush(AppTheme.Ink);
        using var subtitleBrush = new SolidBrush(AppTheme.MutedInk);
        using var metaBrush = new SolidBrush(AppTheme.Shade(AccentColor, 0.1f));

        pevent.Graphics.FillPath(shadowBrush, shadowPath);
        pevent.Graphics.FillPath(fill, path);
        pevent.Graphics.FillEllipse(glow, surfaceBounds.Right - 64, surfaceBounds.Y + 12, 38, 38);
        pevent.Graphics.DrawPath(border, path);
        pevent.Graphics.DrawArc(highlight, surfaceBounds.X + 1, surfaceBounds.Y + 1, surfaceBounds.Width - 2, 30, 180, 180);
        pevent.Graphics.FillEllipse(accent, 20, 20 + contentShift, 12, 12);

        var titleRect = new Rectangle(42, 12 + contentShift, Width - 76, 30);
        var metaRect = new Rectangle(42, 40 + contentShift, Width - 76, 20);
        var subtitleRect = new Rectangle(20, 62 + contentShift, Width - 40, 28);

        TextRenderer.DrawText(pevent.Graphics, Text, Font, titleRect, titleBrush.Color, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
        TextRenderer.DrawText(pevent.Graphics, MetaText, AppTheme.CreateBodyFont(9f, FontStyle.Bold), metaRect, metaBrush.Color, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
        TextRenderer.DrawText(pevent.Graphics, Tag?.ToString() ?? string.Empty, AppTheme.CreateBodyFont(8.6f), subtitleRect, subtitleBrush.Color, TextFormatFlags.WordBreak | TextFormatFlags.EndEllipsis);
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
