using Pinger3.Models;
using Pinger3.ViewModels.Controls;

namespace Pinger3.Services.Popout.Factories;

public class PopoutEndpointViewModelFactory
{
    public IPopoutEndpointViewModel Create(EndpointModel model)
    {
        return new PopoutEndpointViewModel(model.Id, model.Address, model.Name);
    }
}