using System.Threading;
using System.Threading.Tasks;

namespace Pinger3.Services;

public interface ISettingsRepository
{
    Task<string?> GetPopoutStyleAsync(CancellationToken ct);
    Task SetPopoutStyleAsync(string value, CancellationToken ct);

    Task<bool?> GetPopoutOpenOnStartupAsync(CancellationToken ct);
    Task SetPopoutOpenOnStartupAsync(bool value, CancellationToken ct);

    Task<double?> GetPopoutOpacityAsync(CancellationToken ct);
    Task SetPopoutOpacityAsync(double value, CancellationToken ct);

    Task<bool?> GetPopoutTopmostAsync(CancellationToken ct);
    Task SetPopoutTopmostAsync(bool value, CancellationToken ct);

    Task<bool?> GetPopoutClickthroughAsync(CancellationToken ct);
    Task SetPopoutClickthroughAsync(bool value, CancellationToken ct);
}