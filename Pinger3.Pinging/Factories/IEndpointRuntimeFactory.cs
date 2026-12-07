using System.Threading;
using System.Threading.Tasks;
using Pinger3.Core.Models;
using Pinger3.Pinging.Models;

namespace Pinger3.Pinging.Factories;

internal interface IEndpointRuntimeFactory
{
    Task<EndpointRuntime> CreateRuntimeAsync(EndpointModel model, CancellationToken ct);
}