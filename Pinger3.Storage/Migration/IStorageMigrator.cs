using System.Threading;
using System.Threading.Tasks;

namespace Pinger3.Storage.Migration;

public interface IStorageMigrator
{
    Task MigrateAsync(CancellationToken ct = default);
}