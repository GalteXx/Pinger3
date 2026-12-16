using System;
using System.Collections.ObjectModel;
using System.Linq;
using Avalonia.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using Pinger3.Core.Events;
using Pinger3.Core.Models.Events;
using Pinger3.Core.Settings;
using Pinger3.Core.Storage;
using Pinger3.Models.Events;
using Pinger3.Pinging.Events;
using Pinger3.Services.Popout;
using Pinger3.ViewModels.Controls;
using Pinger3.ViewModels.Controls.Factories;
using R3;

namespace Pinger3.ViewModels.PageViewModels;

public sealed partial class PopoutWindowViewModel : ObservableObject, IPopoutWindowViewModel, IDisposable
{
    private readonly PopoutEndpointViewModelFactory _factory;
    private readonly IDisposable _subscriptions;
    private readonly DispatcherTimer _timeUpdater;

    public PopoutWindowViewModel(IPopoutManager popoutManager, PopoutEndpointViewModelFactory factory,
        ISettingsRepository settingsRepository, IEventNotifier<SettingEntry> settingEvents,
        IEventNotifier<PingEvent> pingEvents, IEventNotifier<EndpointEvent> endpointEvents,
        IEventNotifier<PopoutEvent> popoutEvents)
    {
        _factory = factory;
        EndpointStyle = settingsRepository.Get(SettingsRegistry.Popout.EndpointStyle);
        foreach (var model in popoutManager.GetEndpointModels()) PingViewModels.Add(factory.Create(model));
        _timeUpdater = new DispatcherTimer(DispatcherPriority.Normal)
        {
            Interval = settingsRepository.Get(SettingsRegistry.Popout.RefreshDelay)
        };
        _timeUpdater.Tick += (_, _) =>
        {
            foreach (var viewModel in PingViewModels)
                viewModel.UpdateTimeSinceLastRequest();
        };
        _timeUpdater.Start();

        _subscriptions = Disposable.Combine(
            settingEvents.Observe(SettingsRegistry.Popout.EndpointStyle)
                .ObserveOnUIThreadDispatcher()
                .Subscribe(style => EndpointStyle = style),
            settingEvents.Observe(SettingsRegistry.Popout.RefreshDelay)
                .ObserveOnUIThreadDispatcher()
                .Subscribe(delay => _timeUpdater.Interval = delay),
            endpointEvents.Events
                .ObserveOnUIThreadDispatcher()
                .Subscribe(OnEndpointEvent),
            pingEvents.Events
                .ObserveOnUIThreadDispatcher()
                .Subscribe(OnPingEvent),
            popoutEvents.Events
                .ObserveOnUIThreadDispatcher()
                .Subscribe(OnPopoutEvent));
    }

    public void Dispose()
    {
        _timeUpdater.Stop();
        _subscriptions.Dispose();
    }

    [ObservableProperty] public partial string EndpointStyle { get; set; }

    [ObservableProperty] public partial double Opacity { get; set; } = 1;

    public ObservableCollection<IPopoutEndpointViewModel> PingViewModels { get; } = [];

    private void OnEndpointEvent(EndpointEvent ev)
    {
        switch (ev)
        {
            case EndpointUpdated(var model):
                GetValueOrDefault(model.Id)?.UpdateFromModel(model);
                break;
            case EndpointDeleted(var id):
                RemoveViewModel(id);
                break;
        }
    }

    private void OnPingEvent(PingEvent ev)
    {
        var vm = GetValueOrDefault(ev.EndpointId);
        if (vm is null)
            return;

        switch (ev)
        {
            case PingSent:
                vm.OnPingSent();
                break;
            case PingReceived received:
                vm.OnPingReceived(received);
                break;
            case PingCancelled:
                vm.OnPingCancelled();
                break;
        }
    }

    private void OnPopoutEvent(PopoutEvent ev)
    {
        switch (ev)
        {
            case PopoutEndpointAdded(var model):
                PingViewModels.Add(_factory.Create(model));
                break;
            case PopoutEndpointRemoved(var id):
                RemoveViewModel(id);
                break;
        }
    }

    private void RemoveViewModel(string id)
    {
        var vm = GetValueOrDefault(id);
        if (vm is not null)
            PingViewModels.Remove(vm);
    }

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