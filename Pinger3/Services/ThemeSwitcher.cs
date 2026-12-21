using System;
using Avalonia;
using Avalonia.Styling;
using Pinger3.Core.Events;
using Pinger3.Core.Settings;
using Pinger3.Core.Storage;
using R3;

namespace Pinger3.Services;

public sealed class ThemeSwitcher : IDisposable
{
    private readonly ISettingsRepository _settingsRepository;
    private readonly IDisposable _subscription;

    public ThemeSwitcher(
        ISettingsRepository settingsRepository,
        IEventNotifier<SettingEntry> settingEvents)
    {
        _settingsRepository = settingsRepository;
        _subscription = settingEvents.Observe(SettingsRegistry.General.Theme)
            .ObserveOnUIThreadDispatcher()
            .Subscribe(ApplyTheme);
    }

    public void ApplyCurrentTheme()
    {
        ApplyTheme(_settingsRepository.Get(SettingsRegistry.General.Theme));
    }

    public void Dispose()
    {
        _subscription.Dispose();
    }

    private static void ApplyTheme(string theme)
    {
        if (Application.Current is not { } application)
            return;

        application.RequestedThemeVariant = theme switch
        {
            "System" => ThemeVariant.Default,
            "Light" => ThemeVariant.Light,
            "Dark" => ThemeVariant.Dark,
            _ => ThemeVariant.Default
        };
    }
}
