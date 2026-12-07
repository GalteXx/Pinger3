namespace Pinger3.Core.Events;

public interface IEventPublisher<in TEvent>
{
    void Publish(TEvent @event);
}