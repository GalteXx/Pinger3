using System;
using System.Globalization;

namespace Pinger3.Core.Settings.Definitions;

public sealed record TimeSpanSetting(
    string Key,
    string DisplayName,
    string? Description,
    TimeSpan DefaultValue,
    TimeSpan Min,
    TimeSpan Max) : SettingDefinition<TimeSpan>(Key, DisplayName, Description, DefaultValue)
{
    public override string Serialize(TimeSpan value)
    {
        return value.ToString("c", CultureInfo.InvariantCulture);
    }

    public override bool TryParse(string rawValue, out TimeSpan value)
    {
        return TimeSpan.TryParseExact(rawValue, "c", CultureInfo.InvariantCulture, out value) ||
               TimeSpan.TryParse(rawValue, CultureInfo.InvariantCulture, out value);
    }

    public override bool IsValid(TimeSpan value)
    {
        return value >= Min && value <= Max;
    }
}