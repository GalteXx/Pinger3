using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Pinger3.Services;

public class PopoutEndpointsRegistry(IPopoutEndpointsStorage storage, IPopoutEndpointsCache cache)
    : IPopoutEndpointsRegistry
{
    public bool IsPopout(string id)
    {
        return cache.IsStored(id);
    }

    public async Task AddPopoutAsync(string id, CancellationToken ct)
    {
        if (IsPopout(id))
            return;
        await storage.SaveEndpointAsync(id, ct);
        cache.AddId(id);
    }

    public async Task RemovePopoutAsync(string id, CancellationToken ct)
    {
        if (!IsPopout(id))
            return;
        await storage.RemoveEndpointAsync(id, ct);
        cache.RemoveId(id);
    }

    public IEnumerable<string> GetPopoutIds()
    {
        return cache.GetAllIds();
    }
}