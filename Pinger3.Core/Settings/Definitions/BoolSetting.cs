namespace Pinger3.Core.Settings.Definitions;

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