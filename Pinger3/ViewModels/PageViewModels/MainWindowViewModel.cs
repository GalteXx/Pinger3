using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Avalonia.Threading;
using CommunityToolkit.Mvvm.Input;
using Pinger3.Core.Events;
using Pinger3.Core.Models;
using Pinger3.Core.Models.Events;
using Pinger3.Core.Settings;
using Pinger3.Core.Storage;
using Pinger3.Pinging;
using Pinger3.Pinging.Events;
using Pinger3.Services;
using Pinger3.Services.Popout;
using Pinger3.ViewModels.Controls;
using Pinger3.ViewModels.Controls.Factories;
using R3;

namespace Pinger3.ViewModels.PageViewModels;

public sealed partial class MainWindowViewModel : ViewModelBase, IMainWindowViewModel, IDisposable
{
    private readonly IEndpointRepository _endpointRepository;
    private readonly IPingTargetViewModelFactory _factory;
    private readonly IPingManager _pingManager;
    private readonly IPopoutManager _popoutManager;
    private readonly IDisposable _subscriptions;

    private readonly DispatcherTimer _timespanUpdateTimer;
    private readonly IWindowService _windowService;

    public MainWindowViewModel(IEndpointRepository endpointRepository, IPingTargetViewModelFactory factory,
        IPingManager pingManager, IPopoutManager popoutManager, ISettingsRepository settingsRepository,
        IEventNotifier<SettingEntry> settingEvents, IEventNotifier<EndpointEvent> endpointEvents,
        IEventNotifier<PingEvent> pingEvents, IWindowService windowService)
    {
        _endpointRepository = endpointRepository;
        _factory = factory;
        _pingManager = pingManager;
        _popoutManager = popoutManager;
        _windowService = windowService;
        _timespanUpdateTimer = new DispatcherTimer(DispatcherPriority.Normal)
        {
            Interval = settingsRepository.Get(SettingsRegistry.PingWindow.RefreshDelay),
            IsEnabled = true
        };
        _timespanUpdateTimer.Tick += UpdateEndpointViewModelTimeSpans;
        _timespanUpdateTimer.Start();

        foreach (var endpoint in _endpointRepository.GetEndpoints()) Endpoints.Add(factory.Create(endpoint));

        _subscriptions = Disposable.Combine(
            settingEvents.Observe(SettingsRegistry.PingWindow.RefreshDelay)
                .ObserveOnUIThreadDispatcher()
                .Subscribe(delay => _timespanUpdateTimer.Interval = delay),
            endpointEvents.Events
                .ObserveOnUIThreadDispatcher()
                .Subscribe(OnEndpointEvent),
            pingEvents.Events
                .ObserveOnUIThreadDispatcher()
                .Subscribe(OnPingEvent));
    }

    public void Dispose()
    {
        _timespanUpdateTimer.Stop();
        _subscriptions.Dispose();
    }

    // TODO: get an observable Dictionary
    public ObservableCollection<IPingingTargetViewModel> Endpoints { get; } = [];

    private void OnEndpointEvent(EndpointEvent ev)
    {
        switch (ev)
        {
            case EndpointUpdated(var model):
                UpdateViewModel(model);
                break;
            case EndpointDeleted(var id):
                DeleteViewModel(id);
                break;
        }
    }

    private void OnPingEvent(PingEvent ev)
    {
        var vm = Endpoints.FirstOrDefault(x => x.Id == ev.EndpointId);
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

    private void DeleteViewModel(string id)
    {
        var endpoint = Endpoints.FirstOrDefault(vm => vm.Id == id);
        if (endpoint != null)
            Endpoints.Remove(endpoint);
    }

    private void UpdateEndpointViewModelTimeSpans(object? sender, EventArgs e)
    {
        foreach (var endpoint in Endpoints) endpoint.UpdateTimeSinceLastRequest();
    }

    private void UpdateViewModel(EndpointModel model)
    {
        var vm = Endpoints.FirstOrDefault(vm => vm.Id == model.Id);
        if (vm == null)
        {
            Endpoints.Add(_factory.Create(model));
            return;
        }

        vm.UpdateFromModel(model);
    }

    public void OnMainWindowLoaded()
    {
        OnPropertyChanged(nameof(Endpoints));
    }

    [RelayCommand]
    private async Task DeleteEndpoint(string id, CancellationToken ct)
    {
        await _endpointRepository.DeleteEndpointAsync(id, ct);
    }

    [RelayCommand]
    private void EditEndpoint(string id)
    {
        var model = _endpointRepository.GetEndpoint(id) ??
                    throw new InvalidOperationException("Edited endpoint not found");
        _windowService.ShowEndpointEditorWindow(model);
    }

    [RelayCommand]
    private async Task CreateNewEndpoint(CancellationToken ct)
    {
        await _endpointRepository.CreateNewEndpointAsync(ct);
    }

    [RelayCommand]
    private async Task TogglePopout(string id, CancellationToken ct)
    {
        await _popoutManager.Toggle(id, ct);
    }

    [RelayCommand]
    private async Task TogglePinging(string id, CancellationToken ct)
    {
        await _pingManager.ToggleEndpointPingingAsync(id, ct);
        var vm = Endpoints.FirstOrDefault(vm => vm.Id == id);
        vm?.IsActive = _pingManager.IsRunning(id);
    }
}