using System;
using System.Collections.Concurrent;
using System.Threading;
using System.Threading.Tasks;
using Pinger3.DataTypes;
using Pinger3.Services.Settings;

namespace Pinger3.Services;

public sealed class SettingUpdateAggregator : ISettingUpdateNotifier, ISettingUpdatePublisher
{
    private readonly ConcurrentDictionary<string, AsyncEvent<SettingEntry>> _channels = new(StringComparer.Ordinal);

    public IDisposable Subscribe<T>(
        SettingDefinition<T> definition,
        Func<T, CancellationToken, ValueTask> handler) where T : notnull
    {
        ArgumentNullException.ThrowIfNull(definition);
        ArgumentNullException.ThrowIfNull(handler);

        var channel = _channels.GetOrAdd(definition.Key, static _ => new AsyncEvent<SettingEntry>());
        return channel.Subscribe((entry, ct) =>
            entry is SettingEntry<T> typed
                ? handler(typed.Value, ct)
                : ValueTask.CompletedTask);
    }

    public ValueTask PublishUpdateAsync<T>(
        SettingDefinition<T> definition,
        T value,
        CancellationToken ct = default) where T : notnull
    {
        ArgumentNullException.ThrowIfNull(definition);
        ArgumentNullException.ThrowIfNull(value);

        return !_channels.TryGetValue(definition.Key, out var channel)
            ? ValueTask.CompletedTask
            : channel.PublishAsync(new SettingEntry<T>(definition, value), ct);
    }
}