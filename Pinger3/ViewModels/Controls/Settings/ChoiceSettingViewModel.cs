using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using CommunityToolkit.Mvvm.ComponentModel;
using Pinger3.Core.Settings.Definitions;

namespace Pinger3.ViewModels.Controls.Settings;

public sealed partial class ChoiceSettingViewModel : SettingItemViewModel<string>
{
    internal ChoiceSettingViewModel(
        ChoiceSetting definition,
        string committedValue,
        Action? onStateChanged = null)
        : base(definition, committedValue, onStateChanged)
    {
        Options = definition.Options;
        Value = committedValue;
    }

    public IReadOnlyList<string> Options { get; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsModified))]
    public partial string? Value { get; set; }

    public override bool IsModified => !string.Equals(Value, CommittedValue, StringComparison.Ordinal);

    internal override bool TryGetValidValue([MaybeNullWhen(false)] out string value)
    {
        if (Value is not null && Definition.IsValid(Value))
        {
            value = Value;
            return true;
        }

        value = null;
        return false;
    }

    protected override void ApplyCommittedValue(string value)
    {
        Value = value;
    }

    partial void OnValueChanged(string? value)
    {
        Error = Validate(value);
        NotifyStateChanged();
    }

    private SettingError? Validate(string? value)
    {
        if (value is null)
            return new MissingSelectionError("Please select an option.");

        if (!Definition.IsValid(value))
            return new InvalidValueError($"'{value}' is not a valid option.");

        return null;
    }
}