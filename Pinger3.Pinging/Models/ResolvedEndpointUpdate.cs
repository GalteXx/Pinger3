using System;
using System.Net;

namespace Pinger3.Pinging.Models;

internal sealed record ResolvedEndpointUpdate(IPAddress Address, TimeSpan DelayBetweenRequests);