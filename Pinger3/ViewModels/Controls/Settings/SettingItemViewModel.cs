using System;
using CommunityToolkit.Mvvm.ComponentModel;
using Pinger3.Core.Settings;
using Pinger3.Core.Settings.Definitions;

namespace Pinger3.ViewModels.Controls.Settings;

public abstract partial class SettingItemViewModel : ObservableObject
{
    private readonly Action? _onStateChanged;

    private protected SettingItemViewModel(SettingDefinition definition, Action? onStateChanged)
    {
        Key = definition.Key;
        DisplayName = definition.DisplayName;
        Description = definition.Description;
        _onStateChanged = onStateChanged;
    }

    public string Key { get; }

    public string DisplayName { get; }

    public string? Description { get; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ErrorMessage))]
    public partial SettingError? Error { get; protected set; }

    public string? ErrorMessage => Error?.Message;

    public abstract bool IsModified { get; }

    internal abstract void Discard();

    internal abstract void ApplyExternalEntry(SettingEntry entry);

    partial void OnErrorChanged(SettingError? value)
    {
        NotifyStateChanged();
    }

    protected void NotifyStateChanged()
    {
        _onStateChanged?.Invoke();
    }
}