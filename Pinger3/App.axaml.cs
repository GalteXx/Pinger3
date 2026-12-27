using System;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Data.Core.Plugins;
using Avalonia.Markup.Xaml;
using Avalonia.Threading;
using Microsoft.Extensions.DependencyInjection;
using Pinger3.Core.Settings;
using Pinger3.Core.Storage;
using Pinger3.Pinging;
using Pinger3.Services;
using Pinger3.Views;

namespace Pinger3;

public class App : Application
{
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            DisableAvaloniaDataAnnotationValidation();
            desktop.ShutdownMode = ShutdownMode.OnExplicitShutdown;

            var collection = new ServiceCollection();
            collection.AddCommonServices();
            var services = collection.BuildServiceProvider();
            var shutdownCts = new CancellationTokenSource();
            desktop.ShutdownRequested += (_, _) => shutdownCts.Cancel();
            desktop.Exit += (_, _) =>
            {
                shutdownCts.Cancel();
                services.Dispose();
                shutdownCts.Dispose();
            };

            Dispatcher.UIThread.Post(
                () => _ = StartApplicationAsync(desktop, services, shutdownCts.Token),
                DispatcherPriority.Background);
        }

        base.OnFrameworkInitializationCompleted();
    }

    private static async Task StartApplicationAsync(IClassicDesktopStyleApplicationLifetime desktop,
        ServiceProvider services, CancellationToken ct)
    {
        try
        {
            using var loadingScope = services.CreateScope();
            var loader = loadingScope.ServiceProvider.GetRequiredService<IAppLoader>();
            var loadingWindow = loadingScope.ServiceProvider.GetRequiredService<LoadingWindow>();

            var windowClosed = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);

            void OnLoadingWindowClosed(object? sender, EventArgs e)
            {
                loader.Cancel();
                windowClosed.TrySetResult();
            }

            loadingWindow.Closed += OnLoadingWindowClosed;
            try
            {
                loadingWindow.Show();
                var status = await Task.Run(() => loader.LoadAsync(ct), ct);

                switch (status)
                {
                    case LoadStatus.Success:
                        LaunchMainApplication(services, ct);
                        loadingWindow.Close();
                        break;
                    case LoadStatus.Cancelled:
                        loadingWindow.Close();
                        desktop.Shutdown();
                        break;
                    case LoadStatus.Faulted:
                        await windowClosed.Task.WaitAsync(ct);
                        desktop.Shutdown();
                        break;
                    default:
                        throw new ArgumentOutOfRangeException(nameof(status), status, null);
                }
            }
            finally
            {
                loadingWindow.Closed -= OnLoadingWindowClosed;
            }
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested)
        {
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"Unhandled exception during startup: {ex}");
            desktop.Shutdown();
        }
    }

    private static void LaunchMainApplication(ServiceProvider services, CancellationToken ct)
    {
        services.GetRequiredService<ThemeSwitcher>().ApplyCurrentTheme();

        var windowService = services.GetRequiredService<IWindowService>();
        windowService.ShowWindow<MainWindow>();

        var settingsRepository = services.GetRequiredService<ISettingsRepository>();
        if (settingsRepository.Get(SettingsRegistry.Popout.ShowOnStartup))
            windowService.ShowPopoutWidget();

        services.GetRequiredService<TrayIconService>().Show();

        var schedulerTask = services.GetRequiredService<IPingScheduler>().RunAsync(ct);
        _ = schedulerTask.ContinueWith(
            static t => Debug.WriteLine($"Unhandled exception in PingScheduler: {t.Exception?.Flatten()}"),
            TaskContinuationOptions.OnlyOnFaulted);
    }

    private static void DisableAvaloniaDataAnnotationValidation()
    {
        // Get an array of plugins to remove
        var dataValidationPluginsToRemove =
            BindingPlugins.DataValidators.OfType<DataAnnotationsValidationPlugin>().ToArray();

        // remove each entry found
        foreach (var plugin in dataValidationPluginsToRemove) BindingPlugins.DataValidators.Remove(plugin);
    }
}