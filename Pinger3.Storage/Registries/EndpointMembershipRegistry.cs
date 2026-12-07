using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Pinger3.Core.Storage;
using Pinger3.Storage.Cache;

namespace Pinger3.Storage.Registries;

internal sealed class EndpointMembershipRegistry<TMembership>(
    IEntityStorage<TMembership> storage,
    IEntityCache<TMembership> cache) : IEndpointMembershipRegistry<TMembership>
    where TMembership : IEndpointMembership<TMembership>
{
    public bool Contains(string endpointId)
    {
        return cache.Contains(endpointId);
    }

    public async Task AddAsync(string endpointId, CancellationToken ct)
    {
        if (Contains(endpointId))
            return;

        var membership = TMembership.Create(endpointId);
        await storage.UpsertAsync(membership, ct);
        cache.Upsert(membership);
    }

    public async Task RemoveAsync(string endpointId, CancellationToken ct)
    {
        if (!Contains(endpointId))
            return;

        await storage.DeleteAsync(endpointId, ct);
        cache.Remove(endpointId);
    }

    public IEnumerable<string> GetAllIds()
    {
        return cache.GetAllKeys();
    }
}