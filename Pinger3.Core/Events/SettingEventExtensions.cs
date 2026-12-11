using System;
using Pinger3.Core.Settings;
using Pinger3.Core.Settings.Definitions;
using R3;

namespace Pinger3.Core.Events;

public static class SettingEventExtensions
{
    public static Observable<T> Observe<T>(this IEventNotifier<SettingEntry> notifier, SettingDefinition<T> definition)
        where T : notnull
    {
        return notifier.Events
            .Where(entry => string.Equals(entry.Key, definition.Key, StringComparison.Ordinal))
            .OfType<SettingEntry, SettingEntry<T>>()
            .Select(static entry => entry.Value);
    }
}