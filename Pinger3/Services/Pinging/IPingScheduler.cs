using System.Threading;
using System.Threading.Tasks;
using Pinger3.Models;

namespace Pinger3.Services.Pinging;

public interface IPingScheduler
{
    Task RunAsync(CancellationToken ct);
    void AddToSchedule(EndpointRuntime endpoint);
    void RemoveFromSchedule(string endpointId);
    void UpdateInSchedule(string id, ResolvedEndpointUpdate update);
}
