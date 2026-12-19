using System;
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Pinger3.Services;
using R3;

namespace Pinger3.ViewModels.PageViewModels;

public sealed partial class LoadingWindowViewModel : ObservableObject, ILoadingWindowViewModel, IDisposable
{
    private readonly IAppLoader _appLoader;
    private readonly ObservableCollection<string> _completedSteps = [];
    private readonly IDisposable _progressSubscription;

    public LoadingWindowViewModel(IAppLoader appLoader)
    {
        _appLoader = appLoader;
        CompletedSteps = new ReadOnlyObservableCollection<string>(_completedSteps);
        _progressSubscription = appLoader.Progress
            .ObserveOnUIThreadDispatcher()
            .Subscribe(OnProgress);
    }

    public void Dispose()
    {
        _progressSubscription.Dispose();
    }

    public ReadOnlyObservableCollection<string> CompletedSteps { get; }

    [ObservableProperty] public partial string? CurrentStep { get; private set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasError))]
    [NotifyPropertyChangedFor(nameof(ActionButtonText))]
    public partial string? ErrorDetails { get; private set; }

    public bool HasError => ErrorDetails is not null;

    public string ActionButtonText => HasError ? "Close" : "Cancel";

    public event EventHandler? CloseRequested;


    private void OnProgress(LoadProgress progress)
    {
        switch (progress.Status)
        {
            case LoadStatus.InProgress:
                if (CurrentStep is not null)
                    _completedSteps.Add(CurrentStep);
                CurrentStep = progress.Message;
                break;
            case LoadStatus.Success:
            case LoadStatus.Cancelled:
                CloseRequested?.Invoke(this, EventArgs.Empty);
                break;
            case LoadStatus.Faulted:
                ErrorDetails = progress.Message;
                break;
            default:
                throw new ArgumentOutOfRangeException();
        }
    }

    [RelayCommand]
    private void Cancel()
    {
        if (HasError)
            CloseRequested?.Invoke(this, EventArgs.Empty);
        else
            _appLoader.Cancel();
    }
}