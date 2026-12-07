using System.Threading;
using System.Threading.Tasks;

namespace Pinger3.Storage.Cache;

internal interface IEntityCacheLoader
{
    Task LoadAsync(CancellationToken ct);
}