using System.Threading;
using System.Threading.Tasks;
using Pinger3.Core.Settings.Definitions;

namespace Pinger3.Core.Storage;

public interface ISettingsRepository
{
    TValue Get<TValue>(SettingDefinition<TValue> setting) where TValue : notnull;

    Task SetAsync<TValue>(SettingDefinition<TValue> setting, TValue value, CancellationToken ct = default)
        where TValue : notnull;
}