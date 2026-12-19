using System;
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Pinger3.ViewModels.PageViewModels;

namespace Pinger3.ViewModels.Design;

internal sealed class LoadingWindowViewModelDesign : ObservableObject, ILoadingWindowViewModel
{
    public LoadingWindowViewModelDesign()
    {
        CompletedSteps = new ReadOnlyObservableCollection<string>(
            new ObservableCollection<string>
            {
                "Updating Data Storage",
                "Loading Application Data"
            });
    }

    public ReadOnlyObservableCollection<string> CompletedSteps { get; }

    public string? CurrentStep => "Loading Ping Schedule";

    public string? ErrorDetails => null;

    public bool HasError => false;

    public string ActionButtonText => "Cancel";

    public IRelayCommand CancelCommand { get; } = new RelayCommand(() => { });

    public IRelayCommand OpenGitHubIssuesCommand { get; } = new RelayCommand(() => { });

    public event EventHandler? CloseRequested
    {
        add { }
        remove { }
    }

    public event EventHandler? OpenGitHubIssuesRequested
    {
        add { }
        remove { }
    }
}