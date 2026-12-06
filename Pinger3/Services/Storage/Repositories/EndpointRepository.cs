using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Pinger3.Models;
using Pinger3.Models.Events;
using Pinger3.Services.Events;

namespace Pinger3.Services;

public sealed class EndpointRepository(
    IEntityStorage<EndpointModel> storage,
    ICreatableEntityStorage<EndpointModel, NewEndpoint> creatableStorage,
    IEntityCache<EndpointModel> cache,
    IEventPublisher<EndpointEvent> eventPublisher) : IEndpointRepository
{
    private static readonly NewEndpoint DefaultEndpoint = new("New Endpoint", "localhost", TimeSpan.FromSeconds(15));

    public IEnumerable<EndpointModel> GetEndpoints()
    {
        return cache.GetAll();
    }

    public async Task<EndpointModel> CreateNewEndpointAsync(CancellationToken ct)
    {
        var model = await creatableStorage.CreateAsync(DefaultEndpoint, ct);
        cache.Upsert(model);
        eventPublisher.Publish(new EndpointUpdated(model));
        return model;
    }

    public async Task EditEndpointAsync(EndpointModel endpoint, CancellationToken ct)
    {
        await storage.UpsertAsync(endpoint, ct);
        cache.Upsert(endpoint);
        eventPublisher.Publish(new EndpointUpdated(endpoint));
    }

    public async Task DeleteEndpointAsync(string id, CancellationToken ct)
    {
        await storage.DeleteAsync(id, ct);
        cache.Remove(id);
        eventPublisher.Publish(new EndpointDeleted(id));
    }

    public EndpointModel? GetEndpoint(string id)
    {
        return cache.GetOrDefault(id);
    }
}