using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Pinger3.Storage.Cache;

internal sealed class CacheLoader(IEnumerable<IEntityCacheLoader> loaders) : ICacheLoader
{
    public async Task LoadApplicationCacheAsync(CancellationToken ct)
    {
        foreach (var loader in loaders)
            await loader.LoadAsync(ct);
    }
}