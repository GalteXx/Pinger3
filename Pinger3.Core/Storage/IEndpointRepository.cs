using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Pinger3.Core.Models;

namespace Pinger3.Core.Storage;

public interface IEndpointRepository
{
    Task<EndpointModel> CreateNewEndpointAsync(CancellationToken ct);
    EndpointModel? GetEndpoint(string id);
    Task EditEndpointAsync(EndpointModel endpoint, CancellationToken ct);
    IEnumerable<EndpointModel> GetEndpoints();
    Task DeleteEndpointAsync(string id, CancellationToken ct);
}