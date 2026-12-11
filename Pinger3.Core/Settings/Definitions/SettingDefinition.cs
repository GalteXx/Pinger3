using System;
using System.Diagnostics.CodeAnalysis;

namespace Pinger3.Core.Settings.Definitions;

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