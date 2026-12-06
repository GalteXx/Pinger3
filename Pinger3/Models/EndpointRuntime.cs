using System;
using System.Net;

namespace Pinger3.Models;

public sealed record EndpointRuntime(string Id, IPAddress Address, TimeSpan DelayBetweenRequests);