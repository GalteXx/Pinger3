using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Pinger3.Models;

namespace Pinger3.Services;

public sealed class EndpointRepository(
    IEntityStorage<EndpointModel> storage,
    ICreatableEntityStorage<EndpointModel, NewEndpoint> creatableStorage,
    IEntityCache<EndpointModel> cache,
    IEndpointUpdatePublisher updatePublisher) : IEndpointRepository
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
        await updatePublisher.PublishUpdateAsync(model, ct);
        return model;
    }

    public async Task EditEndpointAsync(EndpointModel endpoint, CancellationToken ct)
    {
        await storage.UpsertAsync(endpoint, ct);
        cache.Upsert(endpoint);
        await updatePublisher.PublishUpdateAsync(endpoint, ct);
    }

    public async Task DeleteEndpointAsync(string id, CancellationToken ct)
    {
        await storage.DeleteAsync(id, ct);
        cache.Remove(id);
        await updatePublisher.PublishDeletionAsync(id, ct);
    }

    public EndpointModel? GetEndpoint(string id)
    {
        return cache.GetOrDefault(id);
    }
}