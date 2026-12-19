using System;
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.Input;

namespace Pinger3.ViewModels.PageViewModels;

public interface ILoadingWindowViewModel
{
    ReadOnlyObservableCollection<string> CompletedSteps { get; }
    string? CurrentStep { get; }
    string? ErrorDetails { get; }
    bool HasError { get; }
    string ActionButtonText { get; }
    IRelayCommand CancelCommand { get; }

    event EventHandler? CloseRequested;
}