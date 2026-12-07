using R3;

namespace Pinger3.Core.Events;

public interface IEventNotifier<TEvent>
{
    Observable<TEvent> Events { get; }
}