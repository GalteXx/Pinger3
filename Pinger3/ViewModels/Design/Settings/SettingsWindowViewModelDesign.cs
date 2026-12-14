using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Pinger3.Core.Settings;
using Pinger3.Core.Settings.Definitions;
using Pinger3.ViewModels.Controls.Settings;
using Pinger3.ViewModels.PageViewModels;

namespace Pinger3.ViewModels.Design.Settings;

internal sealed class SettingsWindowViewModelDesign : ObservableObject, ISettingsWindowViewModel
{
    public SettingsWindowViewModelDesign()
    {
        var sampleInterval = new TimeSpanSetting(
            "design.refreshInterval",
            "Refresh interval",
            "Delay between consecutive updates",
            TimeSpan.FromSeconds(1),
            TimeSpan.FromMilliseconds(100),
            TimeSpan.FromMinutes(5));

        Categories =
        [
            new SettingsCategoryViewModel(
                "Popout",
                "Behaviour and appearance of a popout widget",
                [
                    new BoolSettingViewModel(SettingsRegistry.Popout.ShowOnStartup, true),
                    new ChoiceSettingViewModel(
                        SettingsRegistry.Popout.EndpointStyle,
                        SettingsRegistry.Popout.EndpointStyle.DefaultValue),
                    new TimeSpanSettingViewModel(sampleInterval, TimeSpan.FromSeconds(1))
                ])
        ];
    }

    public IReadOnlyList<SettingsCategoryViewModel> Categories { get; }

    public string? SaveErrorMessage => null;

    public IAsyncRelayCommand SaveCommand { get; } = new AsyncRelayCommand(() => Task.CompletedTask);

    public IRelayCommand DiscardCommand { get; } = new RelayCommand(() => { });
}