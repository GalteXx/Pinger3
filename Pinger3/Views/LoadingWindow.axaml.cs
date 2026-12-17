using System;
using System.Diagnostics;
using Avalonia.Controls;
using Pinger3.ViewModels.PageViewModels;

namespace Pinger3.Views;

public partial class LoadingWindow : Window
{
    private const string GitHubIssuesUrl = "https://github.com/GalteXx/Pinger3/issues";

    public LoadingWindow()
    {
        InitializeComponent();
    }

    public LoadingWindow(ILoadingWindowViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
        viewModel.CloseRequested += (_, _) => Close();
        viewModel.OpenGitHubIssuesRequested += OnOpenGitHubIssuesRequested;
    }

    private async void OnOpenGitHubIssuesRequested(object? sender, EventArgs e)
    {
        if (!Uri.TryCreate(GitHubIssuesUrl, UriKind.Absolute, out var uri))
            return;

        try
        {
            await Launcher.LaunchUriAsync(uri);
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"Failed to open GitHub issues URL: {ex}");
        }
    }
}
