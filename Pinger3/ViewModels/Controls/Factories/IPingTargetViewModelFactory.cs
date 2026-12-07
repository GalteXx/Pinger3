using Pinger3.Core.Models;

namespace Pinger3.ViewModels.Controls.Factories;

public interface IPingTargetViewModelFactory
{
    IPingingTargetViewModel Create(EndpointModel endpoint);
}