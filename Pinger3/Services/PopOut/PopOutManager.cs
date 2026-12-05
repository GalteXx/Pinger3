using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Pinger3.Models;

namespace Pinger3.Services.Popout;

public sealed class PopoutManager : IPopoutManager, IDisposable
{
    private readonly IPopoutEventPublisher _eventPublisher;
    private readonly IEndpointMembershipRegistry<PopoutEndpoint> _registry;
    private readonly IEndpointRepository _repository;
    private readonly List<IDisposable> _subscriptions;

    public PopoutManager(IEndpointRepository repository, IEndpointMembershipRegistry<PopoutEndpoint> registry,
        IEndpointUpdateNotifier updateNotifier, IPopoutEventPublisher eventPublisher)
    {
        _repository = repository;
        _registry = registry;
        _eventPublisher = eventPublisher;
        _subscriptions =
        [
            updateNotifier.SubscribeToDeletion(async (id, token) => await registry.RemoveAsync(id, token))
        ];
    }

    public void Dispose()
    {
        foreach (var subscription in _subscriptions)
            subscription.Dispose();
    }

    public async Task Add(string id, CancellationToken ct)
    {
        if (_registry.Contains(id))
            return;
        var endpoint = _repository.GetEndpoint(id);

        if (endpoint == null)
            return;
        await OnEndpointAdded(endpoint, ct);
    }

    public async Task Toggle(string id, CancellationToken ct)
    {
        if (IsPopout(id))
            await Remove(id, ct);
        else
            await Add(id, ct);
    }

    public IEnumerable<EndpointModel> GetEndpointModels()
    {
        return _registry.GetAllIds().Select(id => _repository.GetEndpoint(id)).OfType<EndpointModel>();
    }

    public async Task Remove(string id, CancellationToken ct)
    {
        await OnEndpointRemoved(id, ct);
    }

    public bool IsPopout(string id)
    {
        return _registry.Contains(id);
    }

    private async Task OnEndpointAdded(EndpointModel model, CancellationToken ct)
    {
        await _registry.AddAsync(model.Id, ct);
        await _eventPublisher.PublishAdditionAsync(model, ct);
    }

    private async Task OnEndpointRemoved(string id, CancellationToken ct)
    {
        await _registry.RemoveAsync(id, ct);
        await _eventPublisher.PublishRemovalAsync(id, ct);
    }
}