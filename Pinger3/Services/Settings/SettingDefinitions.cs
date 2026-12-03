using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Linq;

namespace Pinger3.Services.Settings;

public abstract record SettingDefinition(
    string Key,
    string DisplayName,
    string? Description)
{
    public abstract Type ValueType { get; }
    public abstract object GetDefaultValue();
    public abstract bool IsDefaultValid();
    public abstract SettingEntry CreateEntry(string? rawValue);
}

public abstract record SettingDefinition<T>(
    string Key,
    string DisplayName,
    string? Description,
    T DefaultValue) : SettingDefinition(Key, DisplayName, Description)
    where T : notnull
{
    public override Type ValueType => typeof(T);

    public override object GetDefaultValue()
    {
        return DefaultValue;
    }

    public override bool IsDefaultValid()
    {
        return IsValid(DefaultValue);
    }

    public abstract string Serialize(T value);
    public abstract bool TryParse(string rawValue, [MaybeNullWhen(false)] out T value);

    public virtual bool IsValid(T value)
    {
        return true;
    }

    public T ParseOrDefaultValue(string? rawValue)
    {
        return rawValue is not null && TryParse(rawValue, out var parsed) && IsValid(parsed)
            ? parsed
            : DefaultValue;
    }

    public override SettingEntry CreateEntry(string? rawValue)
    {
        return new SettingEntry<T>(this, ParseOrDefaultValue(rawValue));
    }
}

public sealed record BoolSetting(
    string Key,
    string DisplayName,
    string? Description,
    bool DefaultValue) : SettingDefinition<bool>(Key, DisplayName, Description, DefaultValue)
{
    public override string Serialize(bool value)
    {
        return value ? bool.TrueString : bool.FalseString;
    }

    public override bool TryParse(string rawValue, out bool value)
    {
        return bool.TryParse(rawValue, out value);
    }
}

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

public sealed record ChoiceSetting(
    string Key,
    string DisplayName,
    string? Description,
    string DefaultValue,
    IReadOnlyList<string> Options) : SettingDefinition<string>(Key, DisplayName, Description, DefaultValue)
{
    public override string Serialize(string value)
    {
        return value;
    }

    public override bool TryParse(string rawValue, [MaybeNullWhen(false)] out string value)
    {
        value = rawValue;
        return true;
    }

    public override bool IsValid(string value)
    {
        return Options.Contains(value, StringComparer.Ordinal);
    }
}