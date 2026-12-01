using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Pinger3.Models;

namespace Pinger3.Services.Popout;

public interface IPopoutManager
{
    Task Add(string id, CancellationToken ct);
    Task Remove(string id, CancellationToken ct);
    bool IsPopout(string id);
    Task Toggle(string id, CancellationToken ct);
    IEnumerable<EndpointModel> GetEndpointModels();
}