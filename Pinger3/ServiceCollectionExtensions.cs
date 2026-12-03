using Microsoft.Extensions.DependencyInjection;
using Pinger3.Services;
using Pinger3.Services.Migration;
using Pinger3.Services.Pinging;
using Pinger3.Services.Popout;
using Pinger3.Services.Popout.Factories;
using Pinger3.Services.Settings;
using Pinger3.ViewModels.Controls;
using Pinger3.ViewModels.Controls.Factories;
using Pinger3.ViewModels.PageViewModels;
using Pinger3.Views;

namespace Pinger3;

public static class ServiceCollectionExtensions
{
    public static void AddCommonServices(this IServiceCollection collection)
    {
        collection.AddSingleton<IWindowService, WindowService>();
        collection.AddSingleton<TrayIconService>();

        AddCacheServices(collection);
        AddStorageServices(collection);
        AddPingServices(collection);
        AddPopoutServices(collection);

        AddViewModels(collection);
        AddWindows(collection);
    }

    private static void AddPopoutServices(IServiceCollection collection)
    {
        collection.AddTransient<IPopoutEndpointsStorage, SqliteStorageGateway>();
        collection.AddTransient<IPopoutManager, PopoutManager>();
        collection.AddSingleton<PopoutEventAggregator>();
        collection.AddSingleton<IPopoutEventNotifier>(sp => sp.GetRequiredService<PopoutEventAggregator>());
        collection.AddSingleton<IPopoutEventPublisher>(sp => sp.GetRequiredService<PopoutEventAggregator>());
    }

    private static void AddCacheServices(IServiceCollection collection)
    {
        collection.AddSingleton<IPopoutEndpointsCache, EndpointsMembershipCache>();
        collection.AddSingleton<IActiveEndpointsCache, EndpointsMembershipCache>();
        collection.AddSingleton<IEndpointsCache, EndpointsCache>();
        collection.AddSingleton<ISettingsCache, SettingsCache>();

        collection.AddTransient<IPopoutEndpointsRegistry, PopoutEndpointsRegistry>();
        collection.AddTransient<IActiveEndpointsRegistry, ActiveEndpointRegistry>();

        collection.AddTransient<ICacheLoader, CacheLoader>();
    }

    private static void AddStorageServices(IServiceCollection collection)
    {
        collection.AddTransient<SqliteConnectionFactory>();
        collection.AddTransient<EndpointModelFactory>();

        collection.AddTransient<PersistentDataMigrator>();

        collection.AddSingleton<SettingsRegistry>();

        collection.AddTransient<IEndpointsStorage, EndpointStorage>();
        collection.AddTransient<IStorageGateway, SqliteStorageGateway>();
        collection.AddTransient<IEndpointRepository, EndpointRepository>();

        collection.AddTransient<ISettingsStorageGateway, SqliteStorageGateway>();
        collection.AddTransient<ISettingsStorage, SettingsStorage>();
        collection.AddTransient<ISettingsRepository, SettingsRepository>();

        collection.AddSingleton<EndpointUpdateAggregator>();
        collection.AddTransient<IEndpointUpdateNotifier>(sp => sp.GetRequiredService<EndpointUpdateAggregator>());
        collection.AddTransient<IEndpointUpdatePublisher>(sp => sp.GetRequiredService<EndpointUpdateAggregator>());

        collection.AddSingleton<SettingUpdateAggregator>();
        collection.AddSingleton<ISettingUpdateNotifier>(sp => sp.GetRequiredService<SettingUpdateAggregator>());
        collection.AddSingleton<ISettingUpdatePublisher>(sp => sp.GetRequiredService<SettingUpdateAggregator>());
    }

    private static void AddPingServices(IServiceCollection collection)
    {
        collection.AddSingleton<PingUpdateAggregator>();
        collection.AddSingleton<IPingUpdateNotifier>(sp => sp.GetRequiredService<PingUpdateAggregator>());
        collection.AddSingleton<IPingUpdatePublisher>(sp => sp.GetRequiredService<PingUpdateAggregator>());

        collection.AddSingleton<IPingScheduler, PingScheduler>();

        collection.AddTransient<ScheduleLoader>();

        collection.AddTransient<IActiveEndpointsStorage, SqliteStorageGateway>();
        collection.AddTransient<IPingTransport, PingTransport>();
        collection.AddTransient<IPingManager, PingManager>();
        collection.AddTransient<AddressResolver>();
        collection.AddTransient<IEndpointRuntimeFactory, EndpointRuntimeFactory>();
        collection.AddTransient<EndpointUpdateResolver>();
    }

    private static void AddViewModels(IServiceCollection collection)
    {
        collection.AddTransient<IPingTargetViewModelFactory, PingTargetViewModelFactory>();
        collection.AddTransient<PopoutEndpointViewModelFactory>();

        collection.AddSingleton<INavigationViewModel, NavigationViewModel>();
        collection.AddTransient<IPopoutWindowViewModel, PopoutWindowViewModel>();
        collection.AddTransient<IMainWindowViewModel, MainWindowViewModel>();
        collection.AddScoped<IEndpointEditorViewModel, EndpointEditorViewModel>();
    }

    private static void AddWindows(IServiceCollection collection)
    {
        collection.AddSingleton(sp => new PopoutWindow(sp.GetRequiredService<IPopoutWindowViewModel>()));
        collection.AddTransient(sp => new MainWindow(sp.GetRequiredService<IMainWindowViewModel>()));
        collection.AddScoped(sp => new EndpointEditorWindow(sp.GetRequiredService<IEndpointEditorViewModel>()));
    }
}