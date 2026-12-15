using Avalonia.Controls;
using Pinger3.ViewModels.PageViewModels;

namespace Pinger3.Views;

public sealed partial class SettingsWindow : Window
{
    public SettingsWindow()
    {
        InitializeComponent();
    }

    public SettingsWindow(ISettingsWindowViewModel viewModel)
    {
        DataContext = viewModel;
        InitializeComponent();
    }
}