using System;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using Pinger3.Models;

namespace Pinger3.Services.Pinging;

public sealed class PingScheduler(IPingTransport transport, IPingUpdatePublisher updatePublisher) : IPingScheduler
{
    private readonly EndpointSchedule _schedule = new();
    private readonly TimeSpan _tick = TimeSpan.FromMilliseconds(100);
    private int _running;

    public Task RunAsync(CancellationToken ct)
    {
        return Interlocked.CompareExchange(ref _running, 1, 0) != 0
            ? throw new InvalidOperationException("PingScheduler is already running.")
            : Task.Run(() => RunLoopAsync(ct), CancellationToken.None);
    }

    public void AddToSchedule(EndpointRuntime endpoint)
    {
        _schedule.Add(endpoint);
    }

    public void RemoveFromSchedule(string endpointId)
    {
        _schedule.Remove(endpointId);
    }

    public void UpdateInSchedule(string id, ResolvedEndpointUpdate update)
    {
        _schedule.Update(id, update);
    }

    private async Task RunLoopAsync(CancellationToken ct)
    {
        try
        {
            using var timer = new PeriodicTimer(_tick);
            DispatchDueEndpoints(ct);
            while (await timer.WaitForNextTickAsync(ct).ConfigureAwait(false))
                DispatchDueEndpoints(ct);
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested)
        {
        }
        finally
        {
            Volatile.Write(ref _running, 0);
        }
    }

    private void DispatchDueEndpoints(CancellationToken ct)
    {
        foreach (var ping in _schedule.AcquireDue(DateTimeOffset.UtcNow))
            _ = SendPingAsync(ping, ct);
    }

    private async Task SendPingAsync(EndpointSchedule.DuePing ping, CancellationToken ct)
    {
        try
        {
            await updatePublisher.PublishPingSentAsync(ping.Target.Id, ct).ConfigureAwait(false);
            var result = await transport.PingAsync(ping.Target, ct).ConfigureAwait(false);

            if (!ct.IsCancellationRequested && _schedule.IsCurrent(ping))
                await updatePublisher.PublishPingUpdateAsync(new PingUpdated(ping.Target.Id, result), ct)
                    .ConfigureAwait(false);
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested)
        {
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"Unhandled exception while pinging '{ping.Target.Id}': {ex}");
        }
        finally
        {
            _schedule.Complete(ping, DateTimeOffset.UtcNow);
        }
    }
}