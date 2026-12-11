using Pinger3.Core.Settings.Definitions;
using Pinger3.Core.Storage;

namespace Pinger3.Core.Settings;

public abstract record SettingEntry(SettingDefinition Definition) : IKeyedEntity
{
    public string Key => Definition.Key;

    public abstract string SerializeValue();
}

public sealed record SettingEntry<T>(SettingDefinition<T> TypedDefinition, T Value)
    : SettingEntry(TypedDefinition) where T : notnull
{
    public override string SerializeValue()
    {
        return TypedDefinition.Serialize(Value);
    }
}