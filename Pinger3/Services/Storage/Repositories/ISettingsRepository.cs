using System.Threading;
using System.Threading.Tasks;
using Pinger3.Services.Settings;

namespace Pinger3.Services;

public interface ISettingsRepository
{
    TValue Get<TValue>(SettingDefinition<TValue> setting) where TValue : notnull;

    Task SetAsync<TValue>(SettingDefinition<TValue> setting, TValue value, CancellationToken ct = default)
        where TValue : notnull;
}