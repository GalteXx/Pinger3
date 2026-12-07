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
using Microsoft.Extensions.DependencyInjection;
using Pinger3.Core.Settings;
using Pinger3.Core.Storage;
using Pinger3.Pinging;
using Pinger3.Services;
using Pinger3.Storage.Cache;
using Pinger3.Storage.Migration;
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

            var startTask = StartAsync(services, shutdownCts.Token);
            startTask.ContinueWith(t =>
            {
                if (t.IsCanceled)
                    desktop.Shutdown();
                else if (t.IsFaulted)
                    throw new Exception($"Unhandled exception in StartAsync: {t.Exception?.Flatten()}");
            }, TaskScheduler.Default);
        }

        base.OnFrameworkInitializationCompleted();
    }

    private static async Task StartAsync(ServiceProvider services, CancellationToken ct)
    {
        var migrator = services.GetRequiredService<IStorageMigrator>();
        await migrator.MigrateAsync(ct);

        // TODO: Loading screen with closing option

        var cacheLoader = services.GetRequiredService<ICacheLoader>();
        await cacheLoader.LoadApplicationCacheAsync(ct);
        var scheduleLoader = services.GetRequiredService<IScheduleLoader>();
        await scheduleLoader.LoadScheduleAsync(ct);

        var windowService = services.GetRequiredService<IWindowService>();
        windowService.ShowWindow<MainWindow>();

        var settingsRepository = services.GetRequiredService<ISettingsRepository>();
        if (settingsRepository.Get(SettingsRegistry.Popout.ShowOnStartup))
            windowService.ShowPopoutWidget();

        services.GetRequiredService<TrayIconService>().Show();

        var schedulerTask = services.GetRequiredService<IPingScheduler>().RunAsync(ct);
        _ = schedulerTask.ContinueWith(
            t => { Debug.WriteLine($"Unhandled exception in PingScheduler: {t.Exception?.Flatten()}"); },
            TaskContinuationOptions.OnlyOnFaulted);
    }

    private void DisableAvaloniaDataAnnotationValidation()
    {
        // Get an array of plugins to remove
        var dataValidationPluginsToRemove =
            BindingPlugins.DataValidators.OfType<DataAnnotationsValidationPlugin>().ToArray();

        // remove each entry found
        foreach (var plugin in dataValidationPluginsToRemove) BindingPlugins.DataValidators.Remove(plugin);
    }
}