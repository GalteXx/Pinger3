using System.Threading;
using System.Threading.Tasks;

namespace Pinger3.Pinging;

public interface IPingScheduler
{
    Task RunAsync(CancellationToken ct);
}