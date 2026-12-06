using System;
using Pinger3.Services.Settings;
using R3;

namespace Pinger3.Services.Events;

public static class SettingEventExtensions
{
    public static Observable<T> Observe<T>(
        this IEventNotifier<SettingEntry> notifier,
        SettingDefinition<T> definition) where T : notnull
    {
        ArgumentNullException.ThrowIfNull(notifier);
        ArgumentNullException.ThrowIfNull(definition);

        return notifier.Events
            .Where(entry => string.Equals(entry.Key, definition.Key, StringComparison.Ordinal))
            .OfType<SettingEntry, SettingEntry<T>>()
            .Select(static entry => entry.Value);
    }
}
