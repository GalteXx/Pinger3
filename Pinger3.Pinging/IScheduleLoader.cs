using System.Threading;
using System.Threading.Tasks;

namespace Pinger3.Pinging;

public interface IScheduleLoader
{
    Task LoadScheduleAsync(CancellationToken ct);
}