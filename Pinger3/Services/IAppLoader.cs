using System.Threading;
using System.Threading.Tasks;
using R3;

namespace Pinger3.Services;

public interface IAppLoader
{
    Observable<LoadProgress> Progress { get; }
    Task<LoadStatus> LoadAsync(CancellationToken ct = default);
    void Cancel();
}