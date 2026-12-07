using Pinger3.Core.Models;

namespace Pinger3.Models.Events;

public abstract record PopoutEvent(string EndpointId);

public sealed record PopoutEndpointAdded(EndpointModel Model) : PopoutEvent(Model.Id);

public sealed record PopoutEndpointRemoved(string EndpointId) : PopoutEvent(EndpointId);