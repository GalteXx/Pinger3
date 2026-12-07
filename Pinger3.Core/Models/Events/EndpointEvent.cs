namespace Pinger3.Core.Models.Events;

public abstract record EndpointEvent(string EndpointId);

public sealed record EndpointUpdated(EndpointModel Model) : EndpointEvent(Model.Id);

public sealed record EndpointDeleted(string EndpointId) : EndpointEvent(EndpointId);