using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;

namespace Pinger3.Core.Settings.Definitions;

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