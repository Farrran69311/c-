using System.Drawing.Drawing2D;
using DesktopPet.WinForms.Styling;

namespace DesktopPet.WinForms.Controls;

internal sealed class RoundedPanel : Panel
{
    private int _cornerRadius = 26;
    private Color _fillColor = Color.FromArgb(236, AppTheme.Card);
    private Color _borderColor = AppTheme.CardBorder;
    private int _shadowDepth = 12;
    private int _shadowOpacity = 18;
    private bool _showHighlight = true;

    public RoundedPanel()
    {
        SetStyle(
            ControlStyles.AllPaintingInWmPaint |
            ControlStyles.ResizeRedraw |
            ControlStyles.OptimizedDoubleBuffer |
            ControlStyles.UserPaint,
            true);

        BackColor = Color.Transparent;
        Padding = new Padding(24);
    }

    public int CornerRadius
    {
        get => _cornerRadius;
        set
        {
            _cornerRadius = Math.Max(0, value);
            Invalidate();
            UpdateRegion();
        }
    }

    public Color FillColor
    {
        get => _fillColor;
        set
        {
            _fillColor = value;
            Invalidate();
        }
    }

    public Color BorderColor
    {
        get => _borderColor;
        set
        {
            _borderColor = value;
            Invalidate();
        }
    }

    public int ShadowDepth
    {
        get => _shadowDepth;
        set
        {
            _shadowDepth = Math.Max(0, value);
            Invalidate();
        }
    }

    public int ShadowOpacity
    {
        get => _shadowOpacity;
        set
        {
            _shadowOpacity = Math.Clamp(value, 0, 255);
            Invalidate();
        }
    }

    public bool ShowHighlight
    {
        get => _showHighlight;
        set
        {
            _showHighlight = value;
            Invalidate();
        }
    }

    protected override void OnResize(EventArgs eventargs)
    {
        base.OnResize(eventargs);
        UpdateRegion();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        PaintParentSurface(e);

        var shadowOffsetY = Math.Max(2, ShadowDepth / 3);
        var shadowBounds = new Rectangle(4, shadowOffsetY + 2, Width - 9, Height - shadowOffsetY - 7);
        if (ShadowDepth > 0 && shadowBounds.Width > 0 && shadowBounds.Height > 0)
        {
            using var shadowPath = AppTheme.CreateRoundedPath(shadowBounds, Math.Max(0, CornerRadius - 2));
            using var shadowBrush = new PathGradientBrush(shadowPath)
            {
                CenterColor = Color.FromArgb(ShadowOpacity, AppTheme.ShadowInk),
                SurroundColors = [Color.FromArgb(0, AppTheme.ShadowInk)]
            };
            e.Graphics.FillPath(shadowBrush, shadowPath);
        }

        var bounds = new Rectangle(0, 0, Width - 1, Height - shadowOffsetY - 1);

        using var path = AppTheme.CreateRoundedPath(bounds, CornerRadius);
        using var fill = new SolidBrush(FillColor);
        using var border = new Pen(BorderColor, 1.2f);
        using var highlight = new Pen(Color.FromArgb(70, Color.White), 1f);

        e.Graphics.FillPath(fill, path);
        e.Graphics.DrawPath(border, path);

        if (ShowHighlight)
        {
            var highlightBounds = new Rectangle(bounds.X + 1, bounds.Y + 1, bounds.Width - 2, Math.Max(18, bounds.Height / 3));
            using var clipPath = AppTheme.CreateRoundedPath(bounds, CornerRadius);
            var previousClip = e.Graphics.Clip;
            e.Graphics.SetClip(clipPath);
            e.Graphics.DrawArc(highlight, highlightBounds, 180, 180);
            e.Graphics.Clip = previousClip;
        }

        base.OnPaint(e);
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

    private void UpdateRegion()
    {
        if (Width <= 0 || Height <= 0)
        {
            return;
        }

        using var path = AppTheme.CreateRoundedPath(new Rectangle(0, 0, Width, Height), CornerRadius);
        Region = new Region(path);
    }
}
