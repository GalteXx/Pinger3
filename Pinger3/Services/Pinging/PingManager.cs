using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Pinger3.Models;

namespace Pinger3.Services.Pinging;

public sealed class PingManager : IPingManager, IDisposable
{
    private readonly IEndpointMembershipRegistry<ActiveEndpoint> _activeEndpointsRegistry;
    private readonly IEndpointRuntimeFactory _factory;
    private readonly IEndpointRepository _repository;
    private readonly IPingScheduler _scheduler;

    private readonly List<IDisposable> _subscriptions;
    private readonly EndpointUpdateResolver _updateResolver;

    public PingManager(IPingScheduler scheduler, IEndpointRuntimeFactory factory, IEndpointRepository repository,
        EndpointUpdateResolver updateResolver, IEndpointUpdateNotifier updateNotifier,
        IEndpointMembershipRegistry<ActiveEndpoint> activeEndpointsRegistry)
    {
        _scheduler = scheduler;
        _factory = factory;
        _repository = repository;
        _updateResolver = updateResolver;
        _activeEndpointsRegistry = activeEndpointsRegistry;
        _subscriptions =
        [
            updateNotifier.SubscribeToUpdate(async (model, ct) => await OnPingModelUpdated(model, ct)),
            updateNotifier.SubscribeToDeletion(async (id, ct) => await OnPingModelRemovedAsync(id, ct))
        ];
    }

    public void Dispose()
    {
        foreach (var subscription in _subscriptions)
            subscription.Dispose();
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
        await _activeEndpointsRegistry.RemoveAsync(id, ct);
        _scheduler.RemoveFromSchedule(id);
    }

    public bool IsRunning(string id)
    {
        return _activeEndpointsRegistry.Contains(id);
    }

    private async Task OnPingModelUpdated(EndpointModel model, CancellationToken ct)
    {
        if (!_activeEndpointsRegistry.Contains(model.Id))
            return;

        var update = await _updateResolver.ResolveAsync(model, ct);
        if (update is null)
            return;
        _scheduler.UpdateInSchedule(model.Id, update);
    }

    private async Task OnPingModelRemovedAsync(string id, CancellationToken ct)
    {
        if (!_activeEndpointsRegistry.Contains(id))
            return;

        await _activeEndpointsRegistry.RemoveAsync(id, ct);
        _scheduler.RemoveFromSchedule(id);
    }
}