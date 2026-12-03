using System;
using System.Collections.Generic;

namespace Pinger3.Services.Settings;

public class SettingsRegistry
{
    public IReadOnlyList<SettingsCategory> Categories { get; } =
    [
        new SettingsCategory(
            "Popout",
            "Behaviour and appearance of a popout widget",
            [
                new BoolSetting(
                    "showOnStartup",
                    "Show on app start",
                    "Should widget open by default when is launched",
                    true
                ),
            ]
        )
    ];
}

public record SettingsCategory(
    string DisplayName,
    string Description,
    IReadOnlyList<SettingDefinition> Settings
);

public abstract record SettingDefinition(
    string Key,
    string DisplayName,
    string? Description)
{
    public abstract Type ValueType { get; }
    public abstract object? GetDefaultValue();
}

public abstract record SettingDefinition<T>(
    string Key,
    string DisplayName,
    string? Description,
    T DefaultValue) : SettingDefinition(Key, DisplayName, Description)
{
    public override Type ValueType => typeof(T);
    public override object? GetDefaultValue() => DefaultValue;
}

public record BoolSetting(
    string Key,
    string DisplayName,
    string? Description,
    bool DefaultValue) : SettingDefinition<bool>(Key, DisplayName, Description, DefaultValue);

public record TimeSpanSetting(
    string Key,
    string DisplayName,
    string? Description,
    TimeSpan DefaultValue,
    TimeSpan Min,
    TimeSpan Max) : SettingDefinition<TimeSpan>(Key, DisplayName, Description, DefaultValue);

public record ChoiceSetting(
    string Key,
    string DisplayName,
    string? Description,
    string DefaultValue,
    IReadOnlyList<string> Options) : SettingDefinition<string>(Key, DisplayName, Description, DefaultValue);