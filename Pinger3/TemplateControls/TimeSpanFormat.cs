using System;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Text;

namespace Pinger3.TemplateControls;

[TypeConverter(typeof(TimeSpanFormatTypeConverter))]
public sealed record TimeSpanFormat
{
    public TimeSpanFormat(TimeSpanUnit largestUnit, TimeSpanUnit smallestUnit)
    {
        if (largestUnit < smallestUnit)
            throw new ArgumentOutOfRangeException(
                nameof(largestUnit),
                $"Largest unit ({largestUnit}) cannot be smaller than smallest unit ({smallestUnit}).");

        LargestUnit = largestUnit;
        SmallestUnit = smallestUnit;
    }

    public TimeSpanUnit LargestUnit { get; }

    public TimeSpanUnit SmallestUnit { get; }

    public static TimeSpanFormat HoursToMilliseconds { get; } = new(TimeSpanUnit.Hours, TimeSpanUnit.Milliseconds);

    public static TimeSpanFormat HoursToSeconds { get; } = new(TimeSpanUnit.Hours, TimeSpanUnit.Seconds);

    public static TimeSpanFormat HoursToMinutes { get; } = new(TimeSpanUnit.Hours, TimeSpanUnit.Minutes);

    public static TimeSpanFormat MinutesToMilliseconds { get; } = new(TimeSpanUnit.Minutes, TimeSpanUnit.Milliseconds);

    public static TimeSpanFormat MinutesToSeconds { get; } = new(TimeSpanUnit.Minutes, TimeSpanUnit.Seconds);

    public static TimeSpanFormat SecondsToMilliseconds { get; } = new(TimeSpanUnit.Seconds, TimeSpanUnit.Milliseconds);

    public static TimeSpanFormat MillisecondsOnly { get; } = new(TimeSpanUnit.Milliseconds, TimeSpanUnit.Milliseconds);

    public long SmallestUnitTicks => GetTicksPerUnit(SmallestUnit);

    public long LargestUnitTicks => GetTicksPerUnit(LargestUnit);

    public bool Contains(TimeSpanUnit unit)
    {
        return unit <= LargestUnit && unit >= SmallestUnit;
    }

    public static TimeSpanFormat InferFromMaximum(TimeSpan? maximum)
    {
        if (maximum is not { } max || max >= TimeSpan.FromHours(1))
            return HoursToMilliseconds;
        if (max >= TimeSpan.FromMinutes(1))
            return MinutesToMilliseconds;
        if (max >= TimeSpan.FromSeconds(1))
            return SecondsToMilliseconds;

        return MillisecondsOnly;
    }

    public static long GetTicksPerUnit(TimeSpanUnit unit)
    {
        return unit switch
        {
            TimeSpanUnit.Hours => TimeSpan.TicksPerHour,
            TimeSpanUnit.Minutes => TimeSpan.TicksPerMinute,
            TimeSpanUnit.Seconds => TimeSpan.TicksPerSecond,
            TimeSpanUnit.Milliseconds => TimeSpan.TicksPerMillisecond,
            _ => throw new ArgumentOutOfRangeException(nameof(unit), unit, null)
        };
    }

    public static bool TryParse(string? text, [MaybeNullWhen(false)] out TimeSpanFormat format)
    {
        format = null;
        if (string.IsNullOrWhiteSpace(text))
            return false;

        var span = text.AsSpan().Trim();
        if (span.StartsWith('.'))
        {
            var remainder = span[1..];
            if (remainder.Equals("ms", StringComparison.OrdinalIgnoreCase) ||
                remainder.Equals("fff", StringComparison.OrdinalIgnoreCase))
            {
                format = MillisecondsOnly;
                return true;
            }

            return false;
        }

        var index = 0;
        if (!TryReadToken(span, ref index, out var firstUnit))
            return false;

        var lastUnit = firstUnit;
        while (index < span.Length)
        {
            if (lastUnit == TimeSpanUnit.Milliseconds)
                return false;

            var expectedNextUnit = lastUnit - 1;
            var expectedSeparator = expectedNextUnit == TimeSpanUnit.Milliseconds ? '.' : ':';
            if (span[index] != expectedSeparator)
                return false;

            index++;
            if (!TryReadToken(span, ref index, out var nextUnit) || nextUnit != expectedNextUnit)
                return false;

            lastUnit = nextUnit;
        }

        format = new TimeSpanFormat(firstUnit, lastUnit);
        return true;
    }

    public override string ToString()
    {
        var sb = new StringBuilder(12);
        if (Contains(TimeSpanUnit.Hours))
            sb.Append("hh");

        if (Contains(TimeSpanUnit.Minutes))
        {
            if (sb.Length > 0) sb.Append(':');
            sb.Append("mm");
        }

        if (Contains(TimeSpanUnit.Seconds))
        {
            if (sb.Length > 0) sb.Append(':');
            sb.Append("ss");
        }

        if (Contains(TimeSpanUnit.Milliseconds))
            sb.Append(".ms");

        return sb.ToString();
    }

    private static bool TryReadToken(ReadOnlySpan<char> span, ref int index, out TimeSpanUnit unit)
    {
        unit = default;
        if (index >= span.Length)
            return false;

        var start = index;
        while (index < span.Length && char.IsLetter(span[index]))
            index++;

        var token = span[start..index];
        if (token.Equals("hh", StringComparison.OrdinalIgnoreCase) ||
            token.Equals("h", StringComparison.OrdinalIgnoreCase))
        {
            unit = TimeSpanUnit.Hours;
            return true;
        }

        if (token.Equals("mm", StringComparison.OrdinalIgnoreCase) ||
            token.Equals("m", StringComparison.OrdinalIgnoreCase))
        {
            unit = TimeSpanUnit.Minutes;
            return true;
        }

        if (token.Equals("ss", StringComparison.OrdinalIgnoreCase) ||
            token.Equals("s", StringComparison.OrdinalIgnoreCase))
        {
            unit = TimeSpanUnit.Seconds;
            return true;
        }

        if (token.Equals("ms", StringComparison.OrdinalIgnoreCase) ||
            token.Equals("fff", StringComparison.OrdinalIgnoreCase))
        {
            unit = TimeSpanUnit.Milliseconds;
            return true;
        }

        return false;
    }
}