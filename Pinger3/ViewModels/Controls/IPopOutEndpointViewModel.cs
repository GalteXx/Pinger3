using System;
using System.ComponentModel;
using Pinger3.Core.Models;
using Pinger3.Pinging.Events;

namespace Pinger3.ViewModels.Controls;

public interface IPopoutEndpointViewModel : INotifyPropertyChanged
{
    string Id { get; }

    string Name { get; }

    TimeSpan? Ping { get; }

    string Address { get; }

    TimeSpan? TimeSinceLastRequest { get; }

    void UpdateFromModel(EndpointModel model);
    void UpdateTimeSinceLastRequest();
    void OnPingReceived(PingReceived update);
    void OnPingSent();
    void OnPingCancelled();
}