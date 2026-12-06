namespace Pinger3.Models.Events;

public abstract record EndpointEvent(string EndpointId);

public sealed record EndpointUpdated(EndpointModel Model) : EndpointEvent(Model.Id);

public sealed record EndpointDeleted(string EndpointId) : EndpointEvent(EndpointId);
