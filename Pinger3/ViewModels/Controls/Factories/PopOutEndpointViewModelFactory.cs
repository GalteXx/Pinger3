using Pinger3.Core.Models;

namespace Pinger3.ViewModels.Controls.Factories;

public class PopoutEndpointViewModelFactory
{
    public IPopoutEndpointViewModel Create(EndpointModel model)
    {
        return new PopoutEndpointViewModel(model.Id, model.Address, model.Name);
    }
}