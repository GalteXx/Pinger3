using System;
using System.Threading;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Pinger3.Core.Models;
using Pinger3.Core.Storage;

namespace Pinger3.ViewModels.PageViewModels;

public partial class EndpointEditorViewModel(IEndpointRepository endpointRepository)
    : ObservableObject, IEndpointEditorViewModel
{
    [ObservableProperty] private string _endpointAddress = string.Empty;
    private string _endpointId = string.Empty;

    [ObservableProperty] private string _endpointName = string.Empty;

    [ObservableProperty] private TimeSpan _endpointRequestDelay = TimeSpan.Zero;

    public string EndpointId
    {
        get => _endpointId;
        private set => SetProperty(ref _endpointId, value);
    }

    public void SetEndpointModel(EndpointModel model)
    {
        EndpointId = model.Id;
        EndpointName = model.Name;
        EndpointAddress = model.Address;
        EndpointRequestDelay = model.DelayBetweenRequests;
    }

    public event EventHandler? OperationFinished;

    [RelayCommand]
    private async Task EditEndpoint(CancellationToken ct)
    {
        var model = new EndpointModel(EndpointId, EndpointName, EndpointAddress, EndpointRequestDelay);
        await endpointRepository.EditEndpointAsync(model, ct);
        OnOperationFinished();
    }

    [RelayCommand]
    private async Task DeleteEndpoint(CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(EndpointId))
            return;
        await endpointRepository.DeleteEndpointAsync(EndpointId, ct);
        OnOperationFinished();
    }

    private void OnOperationFinished()
    {
        OperationFinished?.Invoke(this, EventArgs.Empty);
    }
}