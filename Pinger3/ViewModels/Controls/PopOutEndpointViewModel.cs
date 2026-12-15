using System;
using CommunityToolkit.Mvvm.ComponentModel;
using Pinger3.Core.Models;
using Pinger3.Pinging.Events;

namespace Pinger3.ViewModels.Controls;

public partial class PopoutEndpointViewModel(string id, string address, string name)
    : ObservableObject, IPopoutEndpointViewModel
{
    [ObservableProperty]
    public partial string Address { get; set; } = address;

    private DateTime _lastPingTime;

    [ObservableProperty]
    public partial string Name { get; set; } = name;
    [ObservableProperty]
    public partial TimeSpan? Ping { get; set; }

    private bool _pingInProgress;
    [ObservableProperty]
    public partial TimeSpan? TimeSinceLastRequest { get; set; }
    public string Id { get; } = id;


    public void UpdateFromModel(EndpointModel model)
    {
        if (model.Id != Id)
            return;
        Name = model.Name;
    }

    public void UpdateTimeSinceLastRequest()
    {
        if (_pingInProgress)
            TimeSinceLastRequest = DateTime.Now - _lastPingTime;
    }

    public void OnPingReceived(PingReceived update)
    {
        Ping = update.Ping;
        _pingInProgress = false;
        TimeSinceLastRequest = TimeSpan.Zero;
    }

    public void OnPingSent()
    {
        TimeSinceLastRequest = TimeSpan.Zero;
        _pingInProgress = true;
        _lastPingTime = DateTime.Now;
    }

    public void OnPingCancelled()
    {
        _pingInProgress = false;
        TimeSinceLastRequest = TimeSpan.FromSeconds(-1);
    }
}