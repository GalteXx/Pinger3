using System;
using Pinger3.Services;

namespace Pinger3.Models;

public sealed record EndpointModel(string Id, string Name, string Address, TimeSpan DelayBetweenRequests)
    : IKeyedEntity
{
    public string Key => Id;
}

public sealed record NewEndpoint(string Name, string Address, TimeSpan DelayBetweenRequests);