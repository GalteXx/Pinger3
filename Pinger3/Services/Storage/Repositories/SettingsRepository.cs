using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Pinger3.Services.Settings;

namespace Pinger3.Services;

public sealed class SettingsRepository(
    ISettingsStorage storage,
    ISettingsCache cache,
    ISettingUpdatePublisher updatePublisher) : ISettingsRepository
{
    public TValue Get<TValue>(SettingDefinition<TValue> setting) where TValue : notnull
    {
        ArgumentNullException.ThrowIfNull(setting);
        return cache.GetOrDefault(setting);
    }

    public async Task SetAsync<TValue>(
        SettingDefinition<TValue> setting,
        TValue value,
        CancellationToken ct = default) where TValue : notnull
    {
        ArgumentNullException.ThrowIfNull(setting);
        ArgumentNullException.ThrowIfNull(value);

        if (!setting.IsValid(value))
            throw new ArgumentOutOfRangeException(
                nameof(value),
                value,
                $"Value '{value}' is not valid for setting '{setting.Key}'.");

        if (cache.TryGetValue(setting, out var current) && EqualityComparer<TValue>.Default.Equals(current, value))
            return;

        await storage.SaveSettingAsync(setting, value, ct);
        cache.Set(setting, value);
        await updatePublisher.PublishUpdateAsync(setting, value, ct);
    }
}