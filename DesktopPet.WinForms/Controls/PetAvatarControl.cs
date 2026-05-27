using System.Drawing.Drawing2D;
using DesktopPet.Presentation.Abstractions.Scenes;
using DesktopPet.WinForms.Styling;

namespace DesktopPet.WinForms.Controls;

internal sealed class PetAvatarControl : Control
{
    private readonly System.Windows.Forms.Timer _animationTimer;
    private float _phase;
    private DesktopPetSceneFrame _scene = new("bob", "soft", "#F08A5D", string.Empty, true, false, 0.3f);

    public PetAvatarControl()
    {
        SetStyle(
            ControlStyles.AllPaintingInWmPaint |
            ControlStyles.ResizeRedraw |
            ControlStyles.OptimizedDoubleBuffer |
            ControlStyles.SupportsTransparentBackColor |
            ControlStyles.UserPaint,
            true);

        DoubleBuffered = true;
        BackColor = Color.Transparent;
        Size = new Size(320, 320);

        _animationTimer = new System.Windows.Forms.Timer { Interval = 90 };
        _animationTimer.Tick += (_, _) =>
        {
            _phase += 0.22f;
            Invalidate();
        };
        _animationTimer.Start();
    }

    public DesktopPetSceneFrame Scene
    {
        get => _scene;
        set
        {
            _scene = value;
            Invalidate();
        }
    }

    public bool RenderBubble { get; set; } = true;

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _animationTimer.Dispose();
        }

        base.Dispose(disposing);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);

        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        e.Graphics.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

        var accent = AppTheme.FromHex(Scene.AccentHex);
        var lightAccent = AppTheme.Tint(accent, 0.52f);
        var bob = (float)Math.Sin(_phase) * (Scene.BounceStrength * 9f);
        var centerX = Width / 2f;
        var centerY = Height / 2f + 12f + bob;
        var bodyRect = new RectangleF(centerX - 74f, centerY - 60f, 148f, 144f);

        using var auraPath = new GraphicsPath();
        auraPath.AddEllipse(centerX - 116f, centerY - 126f, 232f, 232f);
        using var aura = new PathGradientBrush(auraPath)
        {
            CenterColor = Color.FromArgb(120, lightAccent),
            SurroundColors = [Color.FromArgb(0, lightAccent)]
        };

        e.Graphics.FillEllipse(aura, centerX - 116f, centerY - 126f, 232f, 232f);

        using var shadow = new SolidBrush(Color.FromArgb(38, 58, 64, 74));
        e.Graphics.FillEllipse(shadow, centerX - 68f, centerY + 70f, 136f, 24f);

        DrawSparkles(e.Graphics, accent, centerX, centerY);
        DrawPet(e.Graphics, accent, lightAccent, bodyRect, bob);

        if (RenderBubble && !string.IsNullOrWhiteSpace(Scene.BubbleText) && Width >= 260)
        {
            DrawBubble(e.Graphics);
        }
    }

    private void DrawSparkles(Graphics graphics, Color accent, float centerX, float centerY)
    {
        if (!Scene.ShowSparkles)
        {
            return;
        }

        using var brush = new SolidBrush(AppTheme.Tint(accent, 0.1f));
        var sparkles =
            new[]
            {
                new PointF(centerX - 94f, centerY - 68f),
                new PointF(centerX + 76f, centerY - 52f),
                new PointF(centerX + 92f, centerY + 10f)
            };

        foreach (var point in sparkles)
        {
            using var star = new GraphicsPath();
            star.AddPolygon(
            [
                new PointF(point.X, point.Y - 7),
                new PointF(point.X + 3, point.Y - 2),
                new PointF(point.X + 8, point.Y),
                new PointF(point.X + 3, point.Y + 2),
                new PointF(point.X, point.Y + 7),
                new PointF(point.X - 3, point.Y + 2),
                new PointF(point.X - 8, point.Y),
                new PointF(point.X - 3, point.Y - 2)
            ]);
            graphics.FillPath(brush, star);
        }
    }

    private void DrawPet(Graphics graphics, Color accent, Color lightAccent, RectangleF bodyRect, float bob)
    {
        using var accentBrush = new SolidBrush(accent);
        using var earBrush = new SolidBrush(AppTheme.Tint(accent, 0.2f));
        using var bellyBrush = new SolidBrush(Color.FromArgb(88, Color.White));
        using var outline = new Pen(AppTheme.Tint(accent, 0.1f), 2f);
        using var cheekBrush = new SolidBrush(Color.FromArgb(95, 255, 173, 173));
        using var eyeBrush = new SolidBrush(Color.FromArgb(45, 52, 64));
        using var mouthPen = new Pen(Color.FromArgb(70, 76, 92), 3f)
        {
            StartCap = LineCap.Round,
            EndCap = LineCap.Round
        };

        var leftEar = new RectangleF(bodyRect.Left + 12f, bodyRect.Top - 24f, 36f, 46f);
        var rightEar = new RectangleF(bodyRect.Right - 48f, bodyRect.Top - 24f, 36f, 46f);
        graphics.FillEllipse(earBrush, leftEar);
        graphics.FillEllipse(earBrush, rightEar);

        graphics.FillEllipse(accentBrush, bodyRect);
        graphics.DrawEllipse(outline, bodyRect.X, bodyRect.Y, bodyRect.Width, bodyRect.Height);

        var bellyRect = new RectangleF(bodyRect.Left + 26f, bodyRect.Top + 34f, bodyRect.Width - 52f, bodyRect.Height - 52f);
        graphics.FillEllipse(bellyBrush, bellyRect);

        graphics.FillEllipse(cheekBrush, bodyRect.Left + 26f, bodyRect.Top + 72f, 18f, 10f);
        graphics.FillEllipse(cheekBrush, bodyRect.Right - 44f, bodyRect.Top + 72f, 18f, 10f);

        var eyeY = bodyRect.Top + 66f + (Scene.IsSleeping ? 5f : 0f);
        var leftEyeX = bodyRect.Left + 49f;
        var rightEyeX = bodyRect.Right - 64f;

        if (Scene.ExpressionKey == "sleepy")
        {
            graphics.DrawArc(mouthPen, leftEyeX, eyeY, 14, 8, 0, -180);
            graphics.DrawArc(mouthPen, rightEyeX, eyeY, 14, 8, 0, -180);
        }
        else if (Scene.ExpressionKey == "panic")
        {
            graphics.FillEllipse(eyeBrush, leftEyeX, eyeY, 12, 16);
            graphics.FillEllipse(eyeBrush, rightEyeX, eyeY, 12, 16);
        }
        else
        {
            graphics.FillEllipse(eyeBrush, leftEyeX, eyeY, 10, 14);
            graphics.FillEllipse(eyeBrush, rightEyeX, eyeY, 10, 14);

            using var highlightBrush = new SolidBrush(Color.FromArgb(180, Color.White));
            graphics.FillEllipse(highlightBrush, leftEyeX + 3, eyeY + 2, 3, 3);
            graphics.FillEllipse(highlightBrush, rightEyeX + 3, eyeY + 2, 3, 3);
        }

        var mouthRect = new RectangleF(bodyRect.Left + 52f, bodyRect.Top + 84f, 44f, 26f);
        if (Scene.ExpressionKey == "sad")
        {
            graphics.DrawArc(mouthPen, mouthRect.X, mouthRect.Y + 10f, mouthRect.Width, mouthRect.Height, 20, 140);
        }
        else if (Scene.ExpressionKey == "panic")
        {
            graphics.DrawEllipse(mouthPen, bodyRect.Left + 66f, bodyRect.Top + 88f, 18f, 20f);
        }
        else
        {
            graphics.DrawArc(mouthPen, mouthRect.X, mouthRect.Y, mouthRect.Width, mouthRect.Height, 20, -140);
        }

        using var pawBrush = new SolidBrush(AppTheme.Tint(lightAccent, 0.15f));
        graphics.FillEllipse(pawBrush, bodyRect.Left + 28f, bodyRect.Bottom - 20f + bob * 0.15f, 28f, 16f);
        graphics.FillEllipse(pawBrush, bodyRect.Right - 56f, bodyRect.Bottom - 20f + bob * 0.15f, 28f, 16f);
    }

    private void DrawBubble(Graphics graphics)
    {
        var bubbleBounds = new Rectangle(Width - 196, 10, 174, 70);
        using var path = AppTheme.CreateRoundedPath(bubbleBounds, 18);
        using var fill = new SolidBrush(Color.FromArgb(236, 255, 253, 250));
        using var border = new Pen(Color.FromArgb(228, AppTheme.CardBorder), 1f);
        using var textBrush = new SolidBrush(AppTheme.MutedInk);

        graphics.FillPath(fill, path);
        graphics.DrawPath(border, path);

        graphics.FillPolygon(
            fill,
            new Point[]
            {
                new(Width - 54, 80),
                new(Width - 78, 62),
                new(Width - 90, 80)
            });
        graphics.DrawLine(border, Width - 78, 62, Width - 54, 80);
        graphics.DrawLine(border, Width - 78, 62, Width - 90, 80);

        TextRenderer.DrawText(
            graphics,
            Scene.BubbleText,
            AppTheme.CreateBodyFont(8.6f),
            new Rectangle(bubbleBounds.X + 12, bubbleBounds.Y + 10, bubbleBounds.Width - 24, bubbleBounds.Height - 20),
            textBrush.Color,
            TextFormatFlags.WordBreak | TextFormatFlags.EndEllipsis);
    }
}
