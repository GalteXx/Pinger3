using System;
using System.Net;

namespace Pinger3.Pinging.Models;

internal sealed record EndpointRuntime(string Id, IPAddress Address, TimeSpan DelayBetweenRequests);