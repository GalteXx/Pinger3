using System;
using System.Threading;
using R3;

namespace Pinger3.Core.Events;

internal sealed class EventAggregator<TEvent> : IEventNotifier<TEvent>, IEventPublisher<TEvent>, IDisposable
{
    private readonly Lock _gate = new();
    private readonly Subject<TEvent> _subject = new();
    private bool _disposed;

    public void Dispose()
    {
        lock (_gate)
        {
            if (_disposed)
                return;

            _disposed = true;
            _subject.Dispose();
        }
    }

    public Observable<TEvent> Events => _subject;

    public void Publish(TEvent @event)
    {
        lock (_gate)
        {
            if (!_disposed)
                _subject.OnNext(@event);
        }
    }
}