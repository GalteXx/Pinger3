using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using Pinger3.Core.Settings.Definitions;

namespace Pinger3.Core.Settings;

public sealed class SettingsRegistry
{
    private readonly Dictionary<string, SettingDefinition> _definitionsByKey = new(StringComparer.Ordinal);

    public SettingsRegistry()
    {
        foreach (var definition in AllDefinitions)
        {
            if (string.IsNullOrWhiteSpace(definition.Key))
                throw new InvalidOperationException("Setting key cannot be empty or whitespace.");

            if (!_definitionsByKey.TryAdd(definition.Key, definition))
                throw new InvalidOperationException($"Duplicate setting key '{definition.Key}' in SettingsRegistry.");

            if (!definition.IsDefaultValid())
                throw new InvalidOperationException($"Default value for setting '{definition.Key}' is invalid.");
        }
    }

    public IReadOnlyList<SettingsCategory> Categories { get; } =
    [
        new(
            "General",
            "General application behaviour",
            [
                General.StayInBackground,
                General.Theme
            ]
        ),
        new(
            "PingWindow",
            "Behaviour of the main ping window",
            [
                PingWindow.RefreshDelay
            ]
        ),
        new(
            "Popout",
            "Behaviour and appearance of a popout widget",
            [
                Popout.ShowOnStartup,
                Popout.EndpointStyle,
                Popout.RefreshDelay
            ]
        )
    ];

    public IEnumerable<SettingDefinition> AllDefinitions =>
        Categories.SelectMany(category => category.Settings);

    public bool TryGetDefinition(string key, [MaybeNullWhen(false)] out SettingDefinition definition)
    {
        return _definitionsByKey.TryGetValue(key, out definition);
    }

    public static class General
    {
        public static readonly BoolSetting StayInBackground = new(
            "general.stayInBackground",
            "Stay in background",
            "Keep the application running after all windows are closed (you can always stop it via the tray icon)",
            true);

        public static readonly ChoiceSetting Theme = new(
            "general.theme",
            "Theme",
            "Application color theme",
            "System",
            ["System", "Dark", "Light"]);
    }

    public static class PingWindow
    {
        public static readonly TimeSpanSetting RefreshDelay = new(
            "pingWindow.refreshDelay",
            "Refresh delay",
            "Time between awaiting timer updates",
            TimeSpan.FromMilliseconds(50),
            TimeSpan.FromMilliseconds(30),
            TimeSpan.FromMilliseconds(300));
    }

    public static class Popout
    {
        public static readonly BoolSetting ShowOnStartup = new(
            "popout.showOnStartup",
            "Show on app start",
            "Should widget open by default when the App is launched",
            true);

        public static readonly ChoiceSetting EndpointStyle = new(
            "popout.endpointStyle",
            "Endpoint style",
            "Visual style of endpoints displayed in the popout widget",
            "Default",
            ["Default", "CompactPing", "CompactResponseTime", "ResponseTimeOnly"]);

        public static readonly TimeSpanSetting RefreshDelay = new(
            "popout.refreshDelay",
            "Refresh delay",
            "Time between awaiting timer updates",
            TimeSpan.FromMilliseconds(100),
            TimeSpan.FromMilliseconds(30),
            TimeSpan.FromMilliseconds(300));
    }
}