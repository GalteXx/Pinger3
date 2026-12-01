using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using Avalonia.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using Pinger3.Services;
using Pinger3.Services.Pinging;
using Pinger3.Services.Popout;
using Pinger3.Services.Popout.Factories;
using Pinger3.ViewModels.Controls;

namespace Pinger3.ViewModels.PageViewModels;

public sealed partial class PopoutWindowViewModel : ObservableObject, IPopoutWindowViewModel, IDisposable
{
    private readonly List<IDisposable> _subscriptions;

    //TODO: BindStyles
    [ObservableProperty] private bool _clickThrough;
    [ObservableProperty] private double _opacity = 1;
    [ObservableProperty] private string _selectedStyleClassName = "CompactResponseTime";


    public PopoutWindowViewModel(IPopoutManager popoutManager, PopoutEndpointViewModelFactory factory,
        IPingUpdateNotifier pingUpdateNotifier, IEndpointUpdateNotifier updateNotifier,
        IPopoutEventNotifier popoutEventNotifier)
    {
        foreach (var model in popoutManager.GetEndpointModels()) PingViewModels.Add(factory.Create(model));
        var timeUpdater = new DispatcherTimer(DispatcherPriority.Normal)
        {
            Interval = TimeSpan.FromMilliseconds(100)
        };
        timeUpdater.Tick += (s, e) =>
        {
            foreach (var viewModel in PingViewModels)
                viewModel.UpdateTimeSinceLastRequest();
        };
        timeUpdater.Start();
        _subscriptions =
        [
            updateNotifier.SubscribeToUpdate((model, _) =>
            {
                GetValueOrDefault(model.Id)?.UpdateFromModel(model);
                return ValueTask.CompletedTask;
            }),
            updateNotifier.SubscribeToDeletion((id, ct) =>
            {
                PingViewModels.Remove(PingViewModels.FirstOrDefault(p => p.Id == id)!);
                return ValueTask.CompletedTask;
            }),
            pingUpdateNotifier.SubscribeToPingSent((id, _) =>
            {
                GetValueOrDefault(id)?.OnPingSent();
                return ValueTask.CompletedTask;
            }),
            pingUpdateNotifier.SubscribeToPingUpdated((pingUpdated, _) =>
            {
                GetValueOrDefault(pingUpdated.Id)?.OnPingReceived(pingUpdated);
                return ValueTask.CompletedTask;
            }),
            popoutEventNotifier.SubscribeToAddition ((model, _) =>
            {
                PingViewModels.Add(factory.Create(model));
                return  ValueTask.CompletedTask;
            }),
            popoutEventNotifier.SubscribeToRemoval((id, _) =>
            {
                PingViewModels.Remove(PingViewModels.FirstOrDefault(p => p.Id == id)!);
                return ValueTask.CompletedTask;
            })
        ];
    }

    public void Dispose()
    {
        foreach (var subscription in _subscriptions)
            subscription.Dispose();
    }

    public ObservableCollection<IPopoutEndpointViewModel> PingViewModels { get; } = [];

    private IPopoutEndpointViewModel? GetValueOrDefault(string id)
    {
        return PingViewModels.FirstOrDefault(vm => vm.Id == id);
    }

    partial void OnOpacityChanging(double value)
    {
        if (value is < 0 or > 1)
            throw new ArgumentOutOfRangeException(nameof(value), $"{value} is not in [0;1] range");
    }
}