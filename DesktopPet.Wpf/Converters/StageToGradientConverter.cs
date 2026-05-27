using System.Globalization;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;

namespace DesktopPet.Wpf.Converters;

internal sealed class StageToGradientConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object parameter, CultureInfo culture)
    {
        var accent = value as string ?? "#F08A5D";
        var strong = (Color)ColorConverter.ConvertFromString(accent)!;
        var soft = Color.FromArgb(255, strong.R, strong.G, strong.B);

        return new LinearGradientBrush(
            Color.FromArgb(255, 247, 251, 255),
            Color.FromArgb(255, (byte)((soft.R + 255) / 2), (byte)((soft.G + 255) / 2), (byte)((soft.B + 255) / 2)),
            new Point(0, 0),
            new Point(1, 1));
    }

    public object ConvertBack(object? value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotSupportedException();
    }
}
