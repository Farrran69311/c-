using System.Drawing.Drawing2D;
using System.Globalization;

namespace DesktopPet.WinForms.Styling;

internal static class AppTheme
{
    public static readonly Color PageTop = Color.FromArgb(255, 250, 243);
    public static readonly Color PageBottom = Color.FromArgb(255, 234, 218);
    public static readonly Color Ink = Color.FromArgb(39, 47, 60);
    public static readonly Color MutedInk = Color.FromArgb(109, 118, 132);
    public static readonly Color Card = Color.FromArgb(253, 250, 246);
    public static readonly Color CardBorder = Color.FromArgb(227, 214, 203);
    public static readonly Color Surface = Color.FromArgb(247, 241, 235);
    public static readonly Color SurfaceRaised = Color.FromArgb(255, 253, 249);
    public static readonly Color ShadowInk = Color.FromArgb(84, 75, 71);
    public static readonly Color AccentCoral = FromHex("#F08A5D");
    public static readonly Color AccentTeal = FromHex("#2DAA9E");
    public static readonly Color AccentGold = FromHex("#F6B94C");
    public static readonly Color AccentBlue = FromHex("#6C8EAD");

    public static Font CreateTitleFont(float size, FontStyle style = FontStyle.Bold)
    {
        return new Font("Microsoft YaHei UI", size, style, GraphicsUnit.Point);
    }

    public static Font CreateDisplayFont(float size, FontStyle style = FontStyle.Bold)
    {
        return new Font("Bahnschrift SemiBold", size, style, GraphicsUnit.Point);
    }

    public static Font CreateBodyFont(float size, FontStyle style = FontStyle.Regular)
    {
        return new Font("Microsoft YaHei UI", size, style, GraphicsUnit.Point);
    }

    public static Color FromHex(string hex)
    {
        return ColorTranslator.FromHtml(hex);
    }

    public static Color Tint(Color color, float amount)
    {
        amount = Math.Clamp(amount, 0f, 1f);
        var r = (int)Math.Round(color.R + ((255 - color.R) * amount));
        var g = (int)Math.Round(color.G + ((255 - color.G) * amount));
        var b = (int)Math.Round(color.B + ((255 - color.B) * amount));
        return Color.FromArgb(r, g, b);
    }

    public static Color Shade(Color color, float amount)
    {
        amount = Math.Clamp(amount, 0f, 1f);
        var r = (int)Math.Round(color.R * (1f - amount));
        var g = (int)Math.Round(color.G * (1f - amount));
        var b = (int)Math.Round(color.B * (1f - amount));
        return Color.FromArgb(r, g, b);
    }

    public static Color Mix(Color from, Color to, float amount)
    {
        amount = Math.Clamp(amount, 0f, 1f);
        var inverse = 1f - amount;
        var a = (int)Math.Round((from.A * inverse) + (to.A * amount));
        var r = (int)Math.Round((from.R * inverse) + (to.R * amount));
        var g = (int)Math.Round((from.G * inverse) + (to.G * amount));
        var b = (int)Math.Round((from.B * inverse) + (to.B * amount));
        return Color.FromArgb(a, r, g, b);
    }

    public static Color WithAlpha(Color color, int alpha)
    {
        return Color.FromArgb(Math.Clamp(alpha, 0, 255), color);
    }

    public static GraphicsPath CreateRoundedPath(Rectangle bounds, int radius)
    {
        var diameter = radius * 2;
        var path = new GraphicsPath();

        if (radius <= 0)
        {
            path.AddRectangle(bounds);
            path.CloseFigure();
            return path;
        }

        path.AddArc(bounds.Left, bounds.Top, diameter, diameter, 180, 90);
        path.AddArc(bounds.Right - diameter, bounds.Top, diameter, diameter, 270, 90);
        path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0, 90);
        path.AddArc(bounds.Left, bounds.Bottom - diameter, diameter, diameter, 90, 90);
        path.CloseFigure();

        return path;
    }

    public static string FormatTime(DateTimeOffset value)
    {
        return value.ToString("MM-dd HH:mm", CultureInfo.InvariantCulture);
    }
}
