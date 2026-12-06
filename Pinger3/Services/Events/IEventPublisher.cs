namespace Pinger3.Services.Events;

public interface IEventPublisher<in TEvent>
{
    void Publish(TEvent @event);
}
