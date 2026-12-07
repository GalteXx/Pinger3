using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Pinger3.Core.Events;
using Pinger3.Core.Models;
using Pinger3.Core.Models.Events;
using Pinger3.Core.Storage;
using Pinger3.Pinging.Factories;
using R3;

namespace Pinger3.Pinging;

internal sealed class PingManager : IPingManager, IDisposable
{
    private readonly IEndpointMembershipRegistry<ActiveEndpoint> _activeEndpointsRegistry;
    private readonly IEndpointRuntimeFactory _factory;
    private readonly Dictionary<string, CancellationTokenSource> _inFlightUpdates = new(StringComparer.Ordinal);
    private readonly IEndpointRepository _repository;
    private readonly IPingScheduleController _scheduler;
    private readonly IDisposable _subscription;
    private readonly Lock _updateGate = new();
    private readonly EndpointUpdateResolver _updateResolver;

    public PingManager(IPingScheduleController scheduler, IEndpointRuntimeFactory factory,
        IEndpointRepository repository, EndpointUpdateResolver updateResolver,
        IEventNotifier<EndpointEvent> endpointEvents,
        IEndpointMembershipRegistry<ActiveEndpoint> activeEndpointsRegistry)
    {
        _scheduler = scheduler;
        _factory = factory;
        _repository = repository;
        _updateResolver = updateResolver;
        _activeEndpointsRegistry = activeEndpointsRegistry;
        _subscription = endpointEvents.Events
            .SubscribeAwait(OnEndpointEventAsync, AwaitOperation.Parallel);
    }

    public void Dispose()
    {
        _subscription.Dispose();
    }

    public async Task ToggleEndpointPingingAsync(string id, CancellationToken ct)
    {
        if (!IsRunning(id))
            await AddEndpointAsync(id, ct);
        else
            await RemoveEndpoint(id, ct);
    }

    public async Task AddEndpointAsync(string id, CancellationToken ct)
    {
        var model = _repository.GetEndpoint(id);
        if (model == null)
            return;
        var runtime = await _factory.CreateRuntimeAsync(model, ct);
        await _activeEndpointsRegistry.AddAsync(id, ct);
        _scheduler.AddToSchedule(runtime);
    }

    public async Task RemoveEndpoint(string id, CancellationToken ct)
    {
        CancelInFlightUpdate(id);
        await _activeEndpointsRegistry.RemoveAsync(id, ct);
        _scheduler.RemoveFromSchedule(id);
    }

    public bool IsRunning(string id)
    {
        return _activeEndpointsRegistry.Contains(id);
    }

    private ValueTask OnEndpointEventAsync(EndpointEvent ev, CancellationToken ct)
    {
        return ev switch
        {
            EndpointUpdated(var model) => OnPingModelUpdatedAsync(model, ct),
            EndpointDeleted(var id) => OnPingModelRemovedAsync(id, ct),
            _ => ValueTask.CompletedTask
        };
    }

    private async ValueTask OnPingModelUpdatedAsync(EndpointModel model, CancellationToken ct)
    {
        if (!_activeEndpointsRegistry.Contains(model.Id))
            return;

        var linkedCts = ReplaceInFlightUpdate(model.Id, ct);
        try
        {
            var update = await _updateResolver.ResolveAsync(model, linkedCts.Token);
            if (update is null || linkedCts.IsCancellationRequested || !_activeEndpointsRegistry.Contains(model.Id))
                return;

            _scheduler.UpdateInSchedule(model.Id, update);
        }
        catch (OperationCanceledException) when (linkedCts.IsCancellationRequested)
        {
        }
        finally
        {
            CompleteInFlightUpdate(model.Id, linkedCts);
        }
    }

    private async ValueTask OnPingModelRemovedAsync(string id, CancellationToken ct)
    {
        CancelInFlightUpdate(id);

        if (!_activeEndpointsRegistry.Contains(id))
            return;

        await _activeEndpointsRegistry.RemoveAsync(id, ct);
        _scheduler.RemoveFromSchedule(id);
    }

    private CancellationTokenSource ReplaceInFlightUpdate(string id, CancellationToken ct)
    {
        var next = CancellationTokenSource.CreateLinkedTokenSource(ct);
        lock (_updateGate)
        {
            if (_inFlightUpdates.TryGetValue(id, out var previous))
                previous.Cancel();

            _inFlightUpdates[id] = next;
        }

        return next;
    }

    private void CancelInFlightUpdate(string id)
    {
        lock (_updateGate)
        {
            if (_inFlightUpdates.Remove(id, out var current))
                current.Cancel();
        }
    }

    private void CompleteInFlightUpdate(string id, CancellationTokenSource cts)
    {
        lock (_updateGate)
        {
            if (_inFlightUpdates.TryGetValue(id, out var current) && ReferenceEquals(current, cts))
                _inFlightUpdates.Remove(id);

            cts.Dispose();
        }
    }
}