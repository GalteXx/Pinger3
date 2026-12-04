using System.Threading;
using System.Threading.Tasks;

namespace Pinger3.Services;

public interface IEntityCacheLoader
{
    Task LoadAsync(CancellationToken ct);
}
