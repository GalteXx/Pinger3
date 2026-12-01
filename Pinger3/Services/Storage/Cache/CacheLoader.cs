using System.Threading;
using System.Threading.Tasks;

namespace Pinger3.Services;

public class CacheLoader(
    IPopoutEndpointsCache popoutEndpointsCache,
    IActiveEndpointsCache activeEndpointsCache,
    IEndpointsCache endpointsCache,
    IPopoutEndpointsStorage popoutEndpointsStorage,
    IActiveEndpointsStorage activeEndpointsStorage,
    IEndpointsStorage storage) : ICacheLoader
{
    public async Task LoadApplicationCacheAsync(CancellationToken ct)
    {
        await LoadEndpointsCacheAsync(ct);
        await LoadPopoutCacheAsync(ct);
        await LoadActiveEndpointsCacheAsync(ct);
    }

    private async Task LoadEndpointsCacheAsync(CancellationToken ct)
    {
        await foreach (var endpoint in storage.GetEndpointsAsync(ct))
            endpointsCache.AddOrUpdateValue(endpoint);
    }

    private async Task LoadPopoutCacheAsync(CancellationToken ct)
    {
        await foreach (var popoutId in popoutEndpointsStorage.GetAllEndpointsAsync(ct))
            popoutEndpointsCache.AddId(popoutId);
    }

    private async Task LoadActiveEndpointsCacheAsync(CancellationToken ct)
    {
        await foreach (var activePopoutId in activeEndpointsStorage.GetEndpointsAsync(ct))
            activeEndpointsCache.AddId(activePopoutId);
    }
}