using System;
using System.Globalization;
using Avalonia.Data;
using Avalonia.Data.Converters;

namespace Pinger3.Converters;

internal sealed class TimeSpanToLargestUnitConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        return value is TimeSpan span ? Format(span) : BindingNotification.UnsetValue;
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }

    internal static string Format(TimeSpan span)
    {
        var prefix = span < TimeSpan.Zero ? "-" : string.Empty;
        var days = Math.Abs(span.Days);
        var hours = Math.Abs(span.Hours);
        var minutes = Math.Abs(span.Minutes);
        var seconds = Math.Abs(span.Seconds);
        var milliseconds = Math.Abs(span.Milliseconds);

        var ms = milliseconds == 0 ? "0" : milliseconds.ToString("D3", CultureInfo.InvariantCulture);

        if (days > 0)
            return string.Create(CultureInfo.InvariantCulture,
                $"{prefix}{days} {hours:D2}:{minutes:D2}:{seconds:D2}.{ms}");
        if (hours > 0)
            return string.Create(CultureInfo.InvariantCulture, $"{prefix}{hours}:{minutes:D2}:{seconds:D2}.{ms}");
        if (minutes > 0)
            return string.Create(CultureInfo.InvariantCulture, $"{prefix}{minutes}:{seconds:D2}.{ms}");

        return string.Create(CultureInfo.InvariantCulture, $"{prefix}{seconds}.{ms}");
    }
}