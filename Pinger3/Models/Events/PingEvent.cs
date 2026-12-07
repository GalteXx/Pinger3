using System;

namespace Pinger3.Models.Events;

public abstract record PingEvent(string EndpointId);

public sealed record PingSent(string EndpointId) : PingEvent(EndpointId);

public sealed record PingReceived(string EndpointId, TimeSpan Ping) : PingEvent(EndpointId);

public sealed record PingCancelled(string EndpointId) : PingEvent(EndpointId);
