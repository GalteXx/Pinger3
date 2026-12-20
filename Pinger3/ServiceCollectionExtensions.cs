using Microsoft.Extensions.DependencyInjection;
using Pinger3.Core;
using Pinger3.Models.Events;
using Pinger3.Pinging;
using Pinger3.Services;
using Pinger3.Services.Popout;
using Pinger3.Storage;
using Pinger3.ViewModels.Controls.Factories;
using Pinger3.ViewModels.PageViewModels;
using Pinger3.Views;

namespace Pinger3;

public static class ServiceCollectionExtensions
{
    extension(IServiceCollection serviceCollection)
    {
        public void AddCommonServices()
        {
            serviceCollection.AddCoreServices();
            serviceCollection.AddStorageServices();
            serviceCollection.AddPingingServices();

            serviceCollection.AddSingleton<IWindowService, WindowService>();
            serviceCollection.AddSingleton<TrayIconService>();
            serviceCollection.AddSingleton<ThemeSwitcher>();
            serviceCollection.AddScoped<IAppLoader, AppLoader>();

            serviceCollection.AddPopoutServices();
            serviceCollection.AddViewModels();
            serviceCollection.AddWindows();
        }

        private void AddPopoutServices()
        {
            serviceCollection.AddTransient<IPopoutManager, PopoutManager>();
            serviceCollection.AddEventAggregator<PopoutEvent>();
        }

        private void AddViewModels()
        {
            serviceCollection.AddTransient<IPingTargetViewModelFactory, PingTargetViewModelFactory>();
            serviceCollection.AddTransient<PopoutEndpointViewModelFactory>();

            serviceCollection.AddTransient<IPopoutWindowViewModel, PopoutWindowViewModel>();
            serviceCollection.AddTransient<IMainWindowViewModel, MainWindowViewModel>();
            serviceCollection.AddScoped<IEndpointEditorViewModel, EndpointEditorViewModel>();
            serviceCollection.AddScoped<ISettingsWindowViewModel, SettingsWindowViewModel>();
            serviceCollection.AddScoped<ILoadingWindowViewModel, LoadingWindowViewModel>();
        }

        private void AddWindows()
        {
            serviceCollection.AddSingleton(sp => new PopoutWindow(sp.GetRequiredService<IPopoutWindowViewModel>()));
            serviceCollection.AddTransient(sp => new MainWindow(sp.GetRequiredService<IMainWindowViewModel>()));
            serviceCollection.AddScoped(sp =>
                new EndpointEditorWindow(sp.GetRequiredService<IEndpointEditorViewModel>()));
            serviceCollection.AddScoped(sp =>
                new SettingsWindow(sp.GetRequiredService<ISettingsWindowViewModel>()));
            serviceCollection.AddScoped(sp =>
                new LoadingWindow(sp.GetRequiredService<ILoadingWindowViewModel>()));
        }
    }
}