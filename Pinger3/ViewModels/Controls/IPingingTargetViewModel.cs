using System;
using System.ComponentModel;
using Pinger3.Core.Models;
using Pinger3.Pinging.Events;

namespace Pinger3.ViewModels.Controls;

public interface IPingingTargetViewModel : INotifyPropertyChanged
{
    string Id { get; }
    string Address { get; }
    string Name { get; }
    TimeSpan? Ping { get; }
    TimeSpan? TimeSinceLastRequest { get; }
    TimeSpan DelayBetweenRequests { get; }
    bool IsActive { get; set; }
    bool IsPopout { get; set; }

    void UpdateFromModel(EndpointModel endpointModel);
    void UpdateTimeSinceLastRequest();
    void OnPingReceived(PingReceived update);
    void OnPingSent();
    void OnPingCancelled();
}