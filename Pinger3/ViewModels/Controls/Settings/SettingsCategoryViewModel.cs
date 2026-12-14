using System.Collections.Generic;

namespace Pinger3.ViewModels.Controls.Settings;

public sealed class SettingsCategoryViewModel
{
    internal SettingsCategoryViewModel(
        string displayName,
        string? description,
        IReadOnlyList<SettingItemViewModel> settings)
    {
        DisplayName = displayName;
        Description = description;
        Settings = settings;
    }

    public string DisplayName { get; }

    public string? Description { get; }

    public IReadOnlyList<SettingItemViewModel> Settings { get; }
}