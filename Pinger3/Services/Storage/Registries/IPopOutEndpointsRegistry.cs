using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Pinger3.Services;

public interface IPopoutEndpointsRegistry // I have considered making generic MembershipRegistry, but decided not to
{
    bool IsPopout(string id);
    Task AddPopoutAsync(string id, CancellationToken ct);
    Task RemovePopoutAsync(string id, CancellationToken ct);
    IEnumerable<string> GetPopoutIds();
}