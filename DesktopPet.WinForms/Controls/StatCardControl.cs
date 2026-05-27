using System.Drawing.Drawing2D;
using DesktopPet.WinForms.Styling;

namespace DesktopPet.WinForms.Controls;

internal sealed class StatCardControl : Control
{
    private string _title = string.Empty;
    private string _hint = string.Empty;
    private int _value;
    private Color _accentColor = AppTheme.AccentTeal;

    public StatCardControl()
    {
        SetStyle(
            ControlStyles.AllPaintingInWmPaint |
            ControlStyles.ResizeRedraw |
            ControlStyles.OptimizedDoubleBuffer |
            ControlStyles.SupportsTransparentBackColor |
            ControlStyles.UserPaint,
            true);

        Size = new Size(248, 128);
        BackColor = Color.Transparent;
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

    public string Hint
    {
        get => _hint;
        set
        {
            _hint = value;
            Invalidate();
        }
    }

    public int Value
    {
        get => _value;
        set
        {
            _value = Math.Clamp(value, 0, 100);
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
        var bounds = new Rectangle(0, 0, Width - 1, Height - 7);
        var shadowBounds = new Rectangle(5, 8, Width - 11, Height - 14);

        using var shadowPath = AppTheme.CreateRoundedPath(shadowBounds, 24);
        using var shadowBrush = new PathGradientBrush(shadowPath)
        {
            CenterColor = Color.FromArgb(18, AppTheme.ShadowInk),
            SurroundColors = [Color.FromArgb(0, AppTheme.ShadowInk)]
        };
        using var path = AppTheme.CreateRoundedPath(bounds, 22);
        using var fill = new LinearGradientBrush(bounds, AppTheme.SurfaceRaised, AppTheme.Surface, LinearGradientMode.Vertical);
        using var border = new Pen(AppTheme.Mix(AppTheme.CardBorder, AccentColor, 0.08f), 1.15f);
        using var edgeHighlight = new Pen(Color.FromArgb(64, Color.White), 1f);
        using var accentGlow = new SolidBrush(AppTheme.WithAlpha(AccentColor, 34));
        using var titleBrush = new SolidBrush(AppTheme.MutedInk);
        using var valueBrush = new SolidBrush(AppTheme.Ink);
        using var hintBrush = new SolidBrush(AppTheme.MutedInk);
        using var trackBrush = new SolidBrush(Color.FromArgb(228, 231, 234));
        using var progressBrush = new LinearGradientBrush(
            new Rectangle(18, 82, Width - 36, 10),
            AppTheme.Shade(AccentColor, 0.05f),
            AppTheme.Tint(AccentColor, 0.28f),
            LinearGradientMode.Horizontal);

        e.Graphics.FillPath(shadowBrush, shadowPath);
        e.Graphics.FillPath(fill, path);
        e.Graphics.FillEllipse(accentGlow, Width - 70, 12, 42, 42);
        e.Graphics.DrawPath(border, path);
        e.Graphics.DrawArc(edgeHighlight, 1, 1, Width - 3, 28, 180, 180);

        TextRenderer.DrawText(e.Graphics, Title, AppTheme.CreateBodyFont(8.8f, FontStyle.Bold), new Rectangle(18, 14, Width - 36, 20), titleBrush.Color);
        TextRenderer.DrawText(e.Graphics, $"{Value}%", AppTheme.CreateDisplayFont(24f), new Rectangle(18, 32, Width - 36, 34), valueBrush.Color, TextFormatFlags.Left | TextFormatFlags.VerticalCenter);

        var progressBounds = new Rectangle(18, 82, Width - 36, 10);
        using (var progressPath = AppTheme.CreateRoundedPath(progressBounds, 5))
        {
            e.Graphics.FillPath(trackBrush, progressPath);

            var width = Value <= 0 ? 0 : Math.Max(12, (int)Math.Round(progressBounds.Width * (Value / 100d)));
            if (width > 0)
            {
                using var valuePath = AppTheme.CreateRoundedPath(new Rectangle(progressBounds.X, progressBounds.Y, width, progressBounds.Height), 5);
                e.Graphics.FillPath(progressBrush, valuePath);
            }
        }

        TextRenderer.DrawText(
            e.Graphics,
            Hint,
            AppTheme.CreateBodyFont(8.4f),
            new Rectangle(18, 100, Width - 36, 22),
            hintBrush.Color,
            TextFormatFlags.Left | TextFormatFlags.EndEllipsis);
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
}
