using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Pinger3.Core.Events;
using Pinger3.Core.Settings;

namespace Pinger3.Core;

public static class CoreServiceCollectionExtensions
{
    extension(IServiceCollection services)
    {
        public IServiceCollection AddCoreServices()
        {
            services.TryAddSingleton<SettingsRegistry>();
            return services;
        }

        public IServiceCollection AddEventAggregator<TEvent>()
        {
            services.TryAddSingleton<EventAggregator<TEvent>>();
            services.TryAddSingleton<IEventNotifier<TEvent>>(sp => sp.GetRequiredService<EventAggregator<TEvent>>());
            services.TryAddSingleton<IEventPublisher<TEvent>>(sp => sp.GetRequiredService<EventAggregator<TEvent>>());
            return services;
        }
    }
}