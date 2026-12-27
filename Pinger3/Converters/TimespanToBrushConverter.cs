using System;
using System.Globalization;
using Avalonia.Data;
using Avalonia.Data.Converters;
using Avalonia.Media;

namespace Pinger3.Converters;

internal class TimespanToBrushConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (targetType != typeof(IBrush))
            return BindingNotification.UnsetValue;

        if (value is null)
            return new SolidColorBrush(Colors.Gray);

        if (value is not TimeSpan timeSpan)
            return BindingNotification.UnsetValue;


        if (timeSpan < TimeSpan.Zero)
            return new SolidColorBrush(Colors.Gray);

        // TODO: Add setting for color timings

        var color = TimeSpanToColor(timeSpan);

        return new SolidColorBrush(color);
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }

    private static Color TimeSpanToColor(TimeSpan timeSpan)
    {
        var clamValue = Math.Clamp(timeSpan.TotalMilliseconds / 100, 0, 1);

        byte r, g, b = 0;

        if (clamValue < 0.5)
        {
            var t = clamValue / 0.5;
            r = (byte)(255 * t);
            g = 255;
        }
        else
        {
            var t = (clamValue - 0.5) / 0.5;
            r = 255;
            g = (byte)(255 * (1 - t));
        }

        return Color.FromRgb(r, g, b);
    }
}