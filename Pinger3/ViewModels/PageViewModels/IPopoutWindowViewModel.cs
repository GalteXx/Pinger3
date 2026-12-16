using System.Collections.ObjectModel;
using System.ComponentModel;
using Pinger3.ViewModels.Controls;

namespace Pinger3.ViewModels.PageViewModels;

public interface IPopoutWindowViewModel : INotifyPropertyChanged
{
    ObservableCollection<IPopoutEndpointViewModel> PingViewModels { get; }
    double Opacity { get; set; }
    string EndpointStyle { get; }
}