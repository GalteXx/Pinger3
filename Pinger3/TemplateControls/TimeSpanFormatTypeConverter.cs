using System;
using System.ComponentModel;
using System.Globalization;

namespace Pinger3.TemplateControls;

public sealed class TimeSpanFormatTypeConverter : TypeConverter
{
    public override bool CanConvertFrom(ITypeDescriptorContext? context, Type sourceType)
    {
        return sourceType == typeof(string) || base.CanConvertFrom(context, sourceType);
    }

    public override object? ConvertFrom(ITypeDescriptorContext? context, CultureInfo? culture, object value)
    {
        if (value is string text)
            return TimeSpanFormat.TryParse(text, out var format) ? format : null;

        return base.ConvertFrom(context, culture, value);
    }

    public override bool CanConvertTo(ITypeDescriptorContext? context, Type? destinationType)
    {
        return destinationType == typeof(string) || base.CanConvertTo(context, destinationType);
    }

    public override object? ConvertTo(
        ITypeDescriptorContext? context,
        CultureInfo? culture,
        object? value,
        Type destinationType)
    {
        if (destinationType == typeof(string))
            return value is TimeSpanFormat format ? format.ToString() : string.Empty;

        return base.ConvertTo(context, culture, value, destinationType);
    }
}
