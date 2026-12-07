using System;
using System.Threading;
using System.Threading.Tasks;
using Pinger3.Pinging.Models;

namespace Pinger3.Pinging;

internal interface IPingTransport
{
    Task<TimeSpan> PingAsync(EndpointRuntime endpoint, CancellationToken ct);
}