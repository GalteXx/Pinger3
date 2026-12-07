using Pinger3.Core.Storage;

namespace Pinger3.Core.Models;

public sealed record ActiveEndpoint(string EndpointId) : IEndpointMembership<ActiveEndpoint>
{
    public string Key => EndpointId;

    public static ActiveEndpoint Create(string endpointId)
    {
        return new ActiveEndpoint(endpointId);
    }
}

public sealed record PopoutEndpoint(string EndpointId) : IEndpointMembership<PopoutEndpoint>
{
    public string Key => EndpointId;

    public static PopoutEndpoint Create(string endpointId)
    {
        return new PopoutEndpoint(endpointId);
    }
}