using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Pinger3.Core.Events;
using Pinger3.Core.Models;
using Pinger3.Core.Models.Events;
using Pinger3.Core.Storage;
using Pinger3.Models.Events;
using R3;

namespace Pinger3.Services.Popout;

public sealed class PopoutManager : IPopoutManager, IDisposable
{
    private readonly IEventPublisher<PopoutEvent> _eventPublisher;
    private readonly IEndpointMembershipRegistry<PopoutEndpoint> _registry;
    private readonly IEndpointRepository _repository;
    private readonly IDisposable _subscription;

    public PopoutManager(IEndpointRepository repository, IEndpointMembershipRegistry<PopoutEndpoint> registry,
        IEventNotifier<EndpointEvent> endpointEvents, IEventPublisher<PopoutEvent> eventPublisher)
    {
        _repository = repository;
        _registry = registry;
        _eventPublisher = eventPublisher;
        _subscription = endpointEvents.Events
            .OfType<EndpointEvent, EndpointDeleted>()
            .SubscribeAwait(async (ev, token) => await _registry.RemoveAsync(ev.EndpointId, token));
    }

    public void Dispose()
    {
        _subscription.Dispose();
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
        _eventPublisher.Publish(new PopoutEndpointAdded(model));
    }

    private async Task OnEndpointRemoved(string id, CancellationToken ct)
    {
        await _registry.RemoveAsync(id, ct);
        _eventPublisher.Publish(new PopoutEndpointRemoved(id));
    }
}