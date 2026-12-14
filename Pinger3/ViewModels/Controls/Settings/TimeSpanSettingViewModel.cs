using System;
using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using Pinger3.Core.Settings.Definitions;

namespace Pinger3.ViewModels.Controls.Settings;

public sealed partial class TimeSpanSettingViewModel : SettingItemViewModel<TimeSpan>
{
    internal TimeSpanSettingViewModel(
        TimeSpanSetting definition,
        TimeSpan committedValue,
        Action? onStateChanged = null)
        : base(definition, committedValue, onStateChanged)
    {
        Min = definition.Min;
        Max = definition.Max;
        Value = committedValue;
    }

    public TimeSpan Min { get; }

    public TimeSpan Max { get; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsModified))]
    public partial TimeSpan Value { get; set; }

    public override bool IsModified => Value != CommittedValue;

    internal override bool TryGetValidValue(out TimeSpan value)
    {
        if (Definition.IsValid(Value))
        {
            value = Value;
            return true;
        }

        value = default;
        return false;
    }

    protected override void ApplyCommittedValue(TimeSpan value)
    {
        Value = value;
    }

    partial void OnValueChanged(TimeSpan value)
    {
        Error = Definition.IsValid(value)
            ? null
            : new OutOfRangeError($"Value must be between {FormatTimeSpan(Min)} and {FormatTimeSpan(Max)}.");
        NotifyStateChanged();
    }

    private static string FormatTimeSpan(TimeSpan value)
    {
        return value.Days > 0
            ? value.ToString(@"d\.hh\:mm\:ss\.fff", CultureInfo.InvariantCulture)
            : value.ToString(@"hh\:mm\:ss\.fff", CultureInfo.InvariantCulture);
    }
}