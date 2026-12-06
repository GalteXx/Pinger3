using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Pinger3.Services.Events;
using Pinger3.Services.Settings;

namespace Pinger3.Services;

public sealed class SettingsRepository(
    IEntityStorage<SettingEntry> storage,
    IEntityCache<SettingEntry> cache,
    IEventPublisher<SettingEntry> eventPublisher) : ISettingsRepository
{
    public TValue Get<TValue>(SettingDefinition<TValue> setting) where TValue : notnull
    {
        ArgumentNullException.ThrowIfNull(setting);

        return cache.TryGet(setting.Key, out var entry) && entry is SettingEntry<TValue> typed
            ? typed.Value
            : setting.DefaultValue;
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

        if (EqualityComparer<TValue>.Default.Equals(Get(setting), value))
            return;

        var entry = new SettingEntry<TValue>(setting, value);
        await storage.UpsertAsync(entry, ct);
        cache.Upsert(entry);
        eventPublisher.Publish(entry);
    }
}