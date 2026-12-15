using System;
using System.Globalization;
using Avalonia.Data;
using Avalonia.Data.Converters;

namespace Pinger3.Converters;

internal sealed class TimespanToStringConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        return value switch
        {
            null => string.Empty,
            TimeSpan timeSpan when timeSpan == TimeSpan.MaxValue => "Timeout",
            TimeSpan timeSpan when timeSpan < TimeSpan.Zero => "N/A",
            TimeSpan timeSpan => TimeSpanToLargestUnitConverter.Format(timeSpan),
            _ => BindingNotification.UnsetValue
        };
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}