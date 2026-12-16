using System;
using System.Collections.Generic;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Microsoft.Extensions.DependencyInjection;
using Pinger3.Core.Models;
using Pinger3.Core.Settings;
using Pinger3.Core.Storage;
using Pinger3.ViewModels.PageViewModels;
using Pinger3.Views;

namespace Pinger3.Services;

public sealed class WindowService(
    IServiceProvider serviceProvider,
    ISettingsRepository settingsRepository) : IWindowService
{
    private readonly HashSet<Window> _openWindows = [];

    public void ShowWindow<T>() where T : Window
    {
        var scope = serviceProvider.CreateScope();
        var window = scope.ServiceProvider.GetRequiredService<T>();

        TrackAndShow(window, scope);
    }

    public void ShowEndpointEditorWindow(EndpointModel endpointModel)
    {
        var scope = serviceProvider.CreateScope();
        scope.ServiceProvider.GetRequiredService<IEndpointEditorViewModel>().SetEndpointModel(endpointModel);

        var window = scope.ServiceProvider.GetRequiredService<EndpointEditorWindow>();
        TrackAndShow(window, scope);
    }

    public void ShowPopoutWidget()
    {
        var window = serviceProvider.GetRequiredService<PopoutWindow>();
        window.Show();
    }

    public void TogglePopoutWidgetVisibility()
    {
        var window = serviceProvider.GetRequiredService<PopoutWindow>();
        window.IsVisible = !window.IsVisible;
    }

    private void TrackAndShow(Window window, IServiceScope scope)
    {
        _openWindows.Add(window);
        var isAppShuttingDown = false;
        window.Closing += (_, e) =>
            isAppShuttingDown = e.CloseReason is WindowCloseReason.ApplicationShutdown or WindowCloseReason.OSShutdown;
        window.Closed += (_, _) =>
        {
            _openWindows.Remove(window);
            scope.Dispose();
            if (!isAppShuttingDown)
                ShutdownIfNoWindowsRemain();
        };
        window.Show();
    }

    private void ShutdownIfNoWindowsRemain()
    {
        if (_openWindows.Count > 0 || settingsRepository.Get(SettingsRegistry.General.StayInBackground))
            return;

        (Application.Current?.ApplicationLifetime as IClassicDesktopStyleApplicationLifetime)?.Shutdown();
    }
}