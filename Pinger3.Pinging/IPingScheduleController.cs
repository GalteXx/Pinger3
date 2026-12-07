using Pinger3.Pinging.Models;

namespace Pinger3.Pinging;

internal interface IPingScheduleController
{
    void AddToSchedule(EndpointRuntime endpoint);
    void RemoveFromSchedule(string endpointId);
    void UpdateInSchedule(string id, ResolvedEndpointUpdate update);
}