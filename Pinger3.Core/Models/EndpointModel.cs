using System;
using Pinger3.Core.Storage;

namespace Pinger3.Core.Models;

public sealed record EndpointModel(string Id, string Name, string Address, TimeSpan DelayBetweenRequests)
    : IKeyedEntity
{
    public string Key => Id;
}

public sealed record NewEndpoint(string Name, string Address, TimeSpan DelayBetweenRequests);