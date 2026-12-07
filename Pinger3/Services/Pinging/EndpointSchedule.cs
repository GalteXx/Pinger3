using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Pinger3.Models;

namespace Pinger3.Services.Pinging;

internal sealed class EndpointSchedule
{
    private readonly Dictionary<string, ScheduledEndpoint> _endpoints = new(StringComparer.Ordinal);
    private readonly Lock _gate = new();

    public void Add(EndpointRuntime endpoint)
    {
        lock (_gate)
        {
            _endpoints[endpoint.Id] = new ScheduledEndpoint(endpoint);
        }
    }

    public bool Remove(string endpointId, out bool wasInFlight)
    {
        lock (_gate)
        {
            if (_endpoints.Remove(endpointId, out var removed))
            {
                wasInFlight = removed.InFlight;
                return true;
            }

            wasInFlight = false;
            return false;
        }
    }

    public void Update(string id, ResolvedEndpointUpdate update)
    {
        lock (_gate)
        {
            if (_endpoints.TryGetValue(id, out var entry))
                entry.Target = new EndpointRuntime(id, update.Address, update.DelayBetweenRequests);
        }
    }

    public IReadOnlyList<DuePing> AcquireDue(DateTimeOffset now)
    {
        List<DuePing>? due = null;

        lock (_gate)
        {
            foreach (var entry in
                     _endpoints.Values.Where(entry => !entry.InFlight)
                         .Where(entry =>
                             entry.LastPinged is null ||
                             now - entry.LastPinged.Value >= entry.Target.DelayBetweenRequests))
            {
                entry.InFlight = true;
                due ??= [];
                due.Add(new DuePing(entry, entry.Target));
            }
        }

        return due is null ? Array.Empty<DuePing>() : due;
    }

    public bool IsCurrent(DuePing ping)
    {
        lock (_gate)
        {
            return _endpoints.TryGetValue(ping.Target.Id, out var current) && ReferenceEquals(current, ping.Entry);
        }
    }

    public void Complete(DuePing ping, DateTimeOffset completedAt)
    {
        lock (_gate)
        {
            ping.Entry.LastPinged = completedAt;
            ping.Entry.InFlight = false;
        }
    }

    internal sealed record DuePing(ScheduledEndpoint Entry, EndpointRuntime Target);

    internal sealed class ScheduledEndpoint(EndpointRuntime target)
    {
        public EndpointRuntime Target { get; set; } = target;
        public DateTimeOffset? LastPinged { get; set; }
        public bool InFlight { get; set; }
    }
}