using Microsoft.Extensions.DependencyInjection;
using Pinger3.Core;
using Pinger3.Pinging.Events;
using Pinger3.Pinging.Factories;

namespace Pinger3.Pinging;

public static class PingingServiceCollectionExtensions
{
    public static IServiceCollection AddPingingServices(this IServiceCollection services)
    {
        services.AddEventAggregator<PingEvent>();

        services.AddSingleton<PingScheduler>();
        services.AddSingleton<IPingScheduler>(sp => sp.GetRequiredService<PingScheduler>());
        services.AddSingleton<IPingScheduleController>(sp => sp.GetRequiredService<PingScheduler>());

        services.AddTransient<IScheduleLoader, ScheduleLoader>();

        services.AddTransient<IPingTransport, PingTransport>();
        services.AddTransient<IPingManager, PingManager>();
        services.AddTransient<AddressResolver>();
        services.AddTransient<IEndpointRuntimeFactory, EndpointRuntimeFactory>();
        services.AddTransient<EndpointUpdateResolver>();

        return services;
    }
}