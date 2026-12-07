using System.Threading;
using System.Threading.Tasks;
using Pinger3.Core.Models;
using Pinger3.Core.Storage;
using Pinger3.Pinging.Factories;

namespace Pinger3.Pinging;

internal sealed class ScheduleLoader(
    IEndpointMembershipRegistry<ActiveEndpoint> registry,
    IEndpointRepository endpointRepository,
    IPingScheduleController scheduler,
    IEndpointRuntimeFactory factory) : IScheduleLoader
{
    public async Task LoadScheduleAsync(CancellationToken ct)
    {
        foreach (var id in registry.GetAllIds())
        {
            ct.ThrowIfCancellationRequested();
            var endpointModel = endpointRepository.GetEndpoint(id);
            if (endpointModel == null) continue;
            var runtime = await factory.CreateRuntimeAsync(endpointModel, ct);
            scheduler.AddToSchedule(runtime);
        }
    }
}