using System.Collections.ObjectModel;
using System.ComponentModel;
using Pinger3.Core.Settings;
using Pinger3.ViewModels.Controls;
using Pinger3.ViewModels.PageViewModels;

namespace Pinger3.ViewModels.Design;

internal sealed class PopoutWindowViewModelDesign : IPopoutWindowViewModel
{
    public bool ClickThrough
    {
        get => false;
        set { }
    }

    public ObservableCollection<IPopoutEndpointViewModel> PingViewModels =>
    [
        new PingingTargetViewModelDesign(),
        new PingingTargetViewModelDesign(),
        new PingingTargetViewModelDesign(),
        new PingingTargetViewModelDesign()
    ];

    public double Opacity
    {
        get => 1;
        set { }
    }

    public string EndpointStyle => SettingsRegistry.Popout.EndpointStyle.DefaultValue;

    public event PropertyChangedEventHandler? PropertyChanged
    {
        add { }
        remove { }
    }
}