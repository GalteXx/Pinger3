using System.Net;
using System.Threading;
using System.Threading.Tasks;
using Pinger3.Core.Models;

namespace Pinger3.Pinging;

internal sealed class AddressResolver
{
    public async Task<IPAddress[]> ResolveAddressesAsync(EndpointModel model, CancellationToken ct)
    {
        try
        {
            return await Dns.GetHostAddressesAsync(model.Address, ct);
        }
        catch
        {
            // TODO: propagate dns resolution failure to UI
            return [IPAddress.None];
        }
    }
}