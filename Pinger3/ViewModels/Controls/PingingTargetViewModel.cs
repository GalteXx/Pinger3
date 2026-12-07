using System;
using CommunityToolkit.Mvvm.ComponentModel;
using Pinger3.Core.Models;
using Pinger3.Pinging.Events;

namespace Pinger3.ViewModels.Controls;

public partial class PingingTargetViewModel : ObservableObject, IPingingTargetViewModel
{
    private DateTime _lastPingTime = DateTime.Now;

    private bool _pingInProgress;

    public PingingTargetViewModel(EndpointModel model, bool isActive, bool isPopout)
    {
        Id = model.Id;
        Name = model.Name;
        Address = model.Address;
        DelayBetweenRequests = model.DelayBetweenRequests;
        IsActive = isActive;
        IsPopout = isPopout;
    }

    [ObservableProperty] public partial string Address { get; private set; }

    [ObservableProperty] public partial TimeSpan DelayBetweenRequests { get; private set; }

    [ObservableProperty] public partial string Id { get; private set; }

    [ObservableProperty] public partial bool IsActive { get; set; }

    [ObservableProperty] public partial bool IsPopout { get; set; }

    [ObservableProperty] public partial string Name { get; private set; }

    [ObservableProperty] public partial TimeSpan Ping { get; private set; } = TimeSpan.FromSeconds(-1);

    [ObservableProperty] public partial TimeSpan TimeSinceLastRequest { get; private set; } = TimeSpan.FromSeconds(-1);

    public void UpdateFromModel(EndpointModel endpointModel)
    {
        if (Id != endpointModel.Id)
            return;
        Name = endpointModel.Name;
        Address = endpointModel.Address;
        DelayBetweenRequests = endpointModel.DelayBetweenRequests;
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
    }

    public void OnPingSent()
    {
        TimeSinceLastRequest = TimeSpan.Zero;
        _lastPingTime = DateTime.Now;
        _pingInProgress = true;
    }

    public void OnPingCancelled()
    {
        _pingInProgress = false;
        TimeSinceLastRequest = TimeSpan.FromSeconds(-1);
    }
}