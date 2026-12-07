using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Pinger3.Core.Storage;

public interface IEndpointMembershipRegistry<TMembership>
    where TMembership : IEndpointMembership<TMembership>
{
    bool Contains(string endpointId);
    Task AddAsync(string endpointId, CancellationToken ct);
    Task RemoveAsync(string endpointId, CancellationToken ct);
    IEnumerable<string> GetAllIds();
}