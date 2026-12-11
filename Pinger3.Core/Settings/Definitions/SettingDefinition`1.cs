using System;
using System.Diagnostics.CodeAnalysis;

namespace Pinger3.Core.Settings.Definitions;

public abstract record SettingDefinition<T>(string Key, string DisplayName, string? Description, T DefaultValue)
    : SettingDefinition(Key, DisplayName, Description) where T : notnull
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