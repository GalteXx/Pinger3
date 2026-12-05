using Microsoft.Extensions.DependencyInjection;
using Pinger3.Models;
using Pinger3.Services;
using Pinger3.Services.Migration;
using Pinger3.Services.Pinging;
using Pinger3.Services.Popout;
using Pinger3.Services.Popout.Factories;
using Pinger3.Services.Settings;
using Pinger3.Services.Storage.Sqlite;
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

        AddStorageServices(collection);
        AddPingServices(collection);
        AddPopoutServices(collection);

        AddViewModels(collection);
        AddWindows(collection);
    }

    private static void AddPopoutServices(IServiceCollection collection)
    {
        collection.AddTransient<IPopoutManager, PopoutManager>();
        collection.AddSingleton<PopoutEventAggregator>();
        collection.AddSingleton<IPopoutEventNotifier>(sp => sp.GetRequiredService<PopoutEventAggregator>());
        collection.AddSingleton<IPopoutEventPublisher>(sp => sp.GetRequiredService<PopoutEventAggregator>());
    }

    private static void AddStorageServices(IServiceCollection collection)
    {
        collection.AddTransient<SqliteConnectionFactory>();
        collection.AddTransient<SqliteExecutor>();
        collection.AddTransient<PersistentDataMigrator>();
        collection.AddTransient<ICacheLoader, CacheLoader>();

        collection.AddSingleton<SettingsRegistry>();

        collection.AddSqliteCreatableEntity<EndpointModel, NewEndpoint, EndpointSqliteDescriptor>();
        collection.AddSqliteMembership<ActiveEndpoint>("active_endpoint");
        collection.AddSqliteMembership<PopoutEndpoint>("popout_endpoint");
        collection.AddSqliteEntity<SettingEntry, SettingSqliteDescriptor>();

        collection.AddTransient<IEndpointRepository, EndpointRepository>();
        collection.AddTransient<ISettingsRepository, SettingsRepository>();

        collection.AddSingleton<EndpointUpdateAggregator>();
        collection.AddTransient<IEndpointUpdateNotifier>(sp => sp.GetRequiredService<EndpointUpdateAggregator>());
        collection.AddTransient<IEndpointUpdatePublisher>(sp => sp.GetRequiredService<EndpointUpdateAggregator>());

        collection.AddSingleton<SettingUpdateAggregator>();
        collection.AddSingleton<ISettingUpdateNotifier>(sp => sp.GetRequiredService<SettingUpdateAggregator>());
        collection.AddSingleton<ISettingUpdatePublisher>(sp => sp.GetRequiredService<SettingUpdateAggregator>());
    }

    private static IServiceCollection AddSqliteEntity<TEntity, TDescriptor>(this IServiceCollection collection)
        where TEntity : class, IKeyedEntity
        where TDescriptor : class, ISqliteEntityDescriptor<TEntity>
    {
        collection.AddSingleton<IEntityCache<TEntity>, InMemoryEntityCache<TEntity>>();
        collection.AddTransient<ISqliteEntityDescriptor<TEntity>, TDescriptor>();
        collection.AddTransient<IEntityStorage<TEntity>, SqliteEntityStorage<TEntity>>();
        collection.AddTransient<IEntityCacheLoader, EntityCacheLoader<TEntity>>();
        return collection;
    }

    private static IServiceCollection AddSqliteCreatableEntity<TEntity, TDraft, TDescriptor>(
        this IServiceCollection collection)
        where TEntity : class, IKeyedEntity
        where TDescriptor : class, ISqliteCreatableDescriptor<TEntity, TDraft>
    {
        collection.AddSqliteEntity<TEntity, TDescriptor>();
        collection.AddTransient<ISqliteCreatableDescriptor<TEntity, TDraft>, TDescriptor>();
        collection
            .AddTransient<ICreatableEntityStorage<TEntity, TDraft>, SqliteCreatableEntityStorage<TEntity, TDraft>>();
        return collection;
    }

    private static IServiceCollection AddSqliteMembership<TMembership>(
        this IServiceCollection collection,
        string tableName)
        where TMembership : class, IEndpointMembership<TMembership>
    {
        collection.AddSingleton<IEntityCache<TMembership>, InMemoryEntityCache<TMembership>>();
        collection.AddSingleton<ISqliteEntityDescriptor<TMembership>>(_ =>
            new EndpointMembershipSqliteDescriptor<TMembership>(tableName));
        collection.AddTransient<IEntityStorage<TMembership>, SqliteEntityStorage<TMembership>>();
        collection.AddTransient<IEntityCacheLoader, EntityCacheLoader<TMembership>>();
        collection.AddTransient<IEndpointMembershipRegistry<TMembership>, EndpointMembershipRegistry<TMembership>>();
        return collection;
    }

    private static void AddPingServices(IServiceCollection collection)
    {
        collection.AddSingleton<PingUpdateAggregator>();
        collection.AddSingleton<IPingUpdateNotifier>(sp => sp.GetRequiredService<PingUpdateAggregator>());
        collection.AddSingleton<IPingUpdatePublisher>(sp => sp.GetRequiredService<PingUpdateAggregator>());

        collection.AddSingleton<IPingScheduler, PingScheduler>();

        collection.AddTransient<ScheduleLoader>();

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