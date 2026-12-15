using System;
using System.ComponentModel;
using Pinger3.Core.Models;
using Pinger3.Pinging.Events;
using Pinger3.ViewModels.Controls;

namespace Pinger3.ViewModels.Design;

public class PingingTargetViewModelDesign : IPingingTargetViewModel, IPopoutEndpointViewModel
{
    public static PingingTargetViewModelDesign Instance => new();

    public string Id => "-1";
    public string Address => "192.168.2.1";

    public string Name => "Mockup Server";

    public TimeSpan? Ping { get; } = TimeSpan.FromMilliseconds(Random.Shared.Next(1, 120));
    public TimeSpan? TimeSinceLastRequest { get; } = TimeSpan.FromMilliseconds(Random.Shared.Next(1, 100));

    public bool IsActive
    {
        get => Random.Shared.Next(0, 2) == 0;
        set { }
    }

    public bool IsPopout
    {
        get => Random.Shared.Next() % 2 == 0;
        set { }
    }

    public void UpdateFromModel(EndpointModel endpointModel)
    {
        throw new NotImplementedException();
    }

    public void UpdateTimeSinceLastRequest()
    {
        throw new NotImplementedException();
    }

    public void OnPingReceived(PingReceived update)
    {
        throw new NotImplementedException();
    }

    public void OnPingSent()
    {
        throw new NotImplementedException();
    }

    public void OnPingCancelled()
    {
        throw new NotImplementedException();
    }

    public TimeSpan DelayBetweenRequests =>
        TimeSpan.FromMilliseconds(Random.Shared.Next(30, (int)TimeSpan.FromHours(2).TotalMilliseconds));
#pragma warning disable CS0067 // The event is never used
    public event PropertyChangedEventHandler? PropertyChanged;
}