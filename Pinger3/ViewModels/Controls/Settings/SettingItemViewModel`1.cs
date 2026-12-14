using System;
using System.Diagnostics.CodeAnalysis;
using Pinger3.Core.Settings;
using Pinger3.Core.Settings.Definitions;

namespace Pinger3.ViewModels.Controls.Settings;

public abstract class SettingItemViewModel<TValue> : SettingItemViewModel
    where TValue : notnull
{
    private protected SettingItemViewModel(
        SettingDefinition<TValue> definition,
        TValue committedValue,
        Action? onStateChanged)
        : base(definition, onStateChanged)
    {
        Definition = definition;
        CommittedValue = committedValue;
    }

    protected SettingDefinition<TValue> Definition { get; }

    protected TValue CommittedValue { get; private set; }

    internal abstract bool TryGetValidValue([MaybeNullWhen(false)] out TValue value);

    internal void MarkCommitted(TValue value)
    {
        CommittedValue = value;
        Error = null;
        OnPropertyChanged(nameof(IsModified));
        NotifyStateChanged();
    }

    internal sealed override void Discard()
    {
        Error = null;
        ApplyCommittedValue(CommittedValue);
        OnPropertyChanged(nameof(IsModified));
        NotifyStateChanged();
    }

    internal sealed override void ApplyExternalEntry(SettingEntry entry)
    {
        if (entry is not SettingEntry<TValue> typed)
            return;

        var wasUnmodified = !IsModified && Error is null;
        CommittedValue = typed.Value;

        if (wasUnmodified)
            ApplyCommittedValue(typed.Value);

        OnPropertyChanged(nameof(IsModified));
        NotifyStateChanged();
    }

    protected abstract void ApplyCommittedValue(TValue value);
}