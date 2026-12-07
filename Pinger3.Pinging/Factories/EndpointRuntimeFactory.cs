using System.Linq;
using System.Net;
using System.Threading;
using System.Threading.Tasks;
using Pinger3.Core.Models;
using Pinger3.Pinging.Models;

namespace Pinger3.Pinging.Factories;

internal sealed class EndpointRuntimeFactory(AddressResolver resolver) : IEndpointRuntimeFactory
{
    public async Task<EndpointRuntime> CreateRuntimeAsync(EndpointModel model, CancellationToken ct)
    {
        var address = (await resolver.ResolveAddressesAsync(model, ct)).FirstOrDefault() ?? IPAddress.None;

        return new EndpointRuntime(model.Id, address, model.DelayBetweenRequests);
    }
}