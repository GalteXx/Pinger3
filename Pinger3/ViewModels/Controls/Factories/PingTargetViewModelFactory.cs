using Pinger3.Core.Models;
using Pinger3.Pinging;
using Pinger3.Services.Popout;

namespace Pinger3.ViewModels.Controls.Factories;

public sealed class PingTargetViewModelFactory(IPingManager pingManager, IPopoutManager popout)
    : IPingTargetViewModelFactory
{
    public IPingingTargetViewModel Create(EndpointModel endpoint)
    {
        return new PingingTargetViewModel(endpoint,
            pingManager.IsRunning(endpoint.Id),
            popout.IsPopout(endpoint.Id));
    }
}