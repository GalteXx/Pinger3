using System;
using CommunityToolkit.Mvvm.ComponentModel;
using Pinger3.Core.Settings.Definitions;

namespace Pinger3.ViewModels.Controls.Settings;

public sealed partial class BoolSettingViewModel : SettingItemViewModel<bool>
{
    internal BoolSettingViewModel(
        BoolSetting definition,
        bool committedValue,
        Action? onStateChanged = null)
        : base(definition, committedValue, onStateChanged)
    {
        Value = committedValue;
    }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsModified))]
    public partial bool Value { get; set; }

    public override bool IsModified => Value != CommittedValue;

    internal override bool TryGetValidValue(out bool value)
    {
        value = Value;
        return true;
    }

    protected override void ApplyCommittedValue(bool value)
    {
        Value = value;
    }

    partial void OnValueChanged(bool value)
    {
        Error = null;
        NotifyStateChanged();
    }
}