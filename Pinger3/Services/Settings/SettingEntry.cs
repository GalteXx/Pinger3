namespace Pinger3.Services.Settings;

public abstract record SettingEntry(SettingDefinition Definition);

public sealed record SettingEntry<T>(SettingDefinition<T> TypedDefinition, T Value)
    : SettingEntry(TypedDefinition) where T : notnull;