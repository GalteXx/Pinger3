using System.Collections.Generic;
using System.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Pinger3.ViewModels.Controls.Settings;

namespace Pinger3.ViewModels.PageViewModels;

public interface ISettingsWindowViewModel : INotifyPropertyChanged
{
    IReadOnlyList<SettingsCategoryViewModel> Categories { get; }

    string? SaveErrorMessage { get; }

    IAsyncRelayCommand SaveCommand { get; }

    IRelayCommand DiscardCommand { get; }
}