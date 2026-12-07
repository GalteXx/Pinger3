using System.Threading;
using System.Threading.Tasks;

namespace Pinger3.Storage.Cache;

public interface ICacheLoader
{
    Task LoadApplicationCacheAsync(CancellationToken ct);
}