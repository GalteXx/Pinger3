using Microsoft.Extensions.DependencyInjection;
using Pinger3.Core;
using Pinger3.Core.Models;
using Pinger3.Core.Models.Events;
using Pinger3.Core.Settings;
using Pinger3.Core.Storage;
using Pinger3.Storage.Cache;
using Pinger3.Storage.Migration;
using Pinger3.Storage.Registries;
using Pinger3.Storage.Repositories;
using Pinger3.Storage.Sqlite;

namespace Pinger3.Storage;

public static class StorageServiceCollectionExtensions
{
    extension(IServiceCollection services)
    {
        public IServiceCollection AddStorageServices()
        {
            services.AddCoreServices();

            services.AddTransient<SqliteConnectionFactory>();
            services.AddTransient<SqliteExecutor>();
            services.AddTransient<IStorageMigrator, PersistentDataMigrator>();
            services.AddTransient<ICacheLoader, CacheLoader>();

            services.AddSqliteCreatableEntity<EndpointModel, NewEndpoint, EndpointSqliteDescriptor>();
            services.AddSqliteMembership<ActiveEndpoint>("active_endpoint");
            services.AddSqliteMembership<PopoutEndpoint>("popout_endpoint");
            services.AddSqliteEntity<SettingEntry, SettingSqliteDescriptor>();

            services.AddTransient<IEndpointRepository, EndpointRepository>();
            services.AddTransient<ISettingsRepository, SettingsRepository>();

            services.AddEventAggregator<EndpointEvent>();
            services.AddEventAggregator<SettingEntry>();

            return services;
        }

        private IServiceCollection AddSqliteEntity<TEntity, TDescriptor>()
            where TEntity : class, IKeyedEntity
            where TDescriptor : class, ISqliteEntityDescriptor<TEntity>
        {
            services.AddSingleton<IEntityCache<TEntity>, InMemoryEntityCache<TEntity>>();
            services.AddTransient<ISqliteEntityDescriptor<TEntity>, TDescriptor>();
            services.AddTransient<IEntityStorage<TEntity>, SqliteEntityStorage<TEntity>>();
            services.AddTransient<IEntityCacheLoader, EntityCacheLoader<TEntity>>();
            return services;
        }

        private IServiceCollection AddSqliteCreatableEntity<TEntity, TDraft, TDescriptor>()
            where TEntity : class, IKeyedEntity
            where TDescriptor : class, ISqliteCreatableDescriptor<TEntity, TDraft>
        {
            services.AddSqliteEntity<TEntity, TDescriptor>();
            services.AddTransient<ISqliteCreatableDescriptor<TEntity, TDraft>, TDescriptor>();
            services
                .AddTransient<ICreatableEntityStorage<TEntity, TDraft>,
                    SqliteCreatableEntityStorage<TEntity, TDraft>>();
            return services;
        }

        private IServiceCollection AddSqliteMembership<TMembership>(string tableName)
            where TMembership : class, IEndpointMembership<TMembership>
        {
            services.AddSingleton<IEntityCache<TMembership>, InMemoryEntityCache<TMembership>>();
            services.AddSingleton<ISqliteEntityDescriptor<TMembership>>(_ =>
                new EndpointMembershipSqliteDescriptor<TMembership>(tableName));
            services.AddTransient<IEntityStorage<TMembership>, SqliteEntityStorage<TMembership>>();
            services.AddTransient<IEntityCacheLoader, EntityCacheLoader<TMembership>>();
            services.AddTransient<IEndpointMembershipRegistry<TMembership>, EndpointMembershipRegistry<TMembership>>();
            return services;
        }
    }
}