using R3;

namespace Pinger3.Services.Events;

public interface IEventNotifier<TEvent>
{
    Observable<TEvent> Events { get; }
}
