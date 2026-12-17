using System;
using Avalonia;
using Avalonia.Data;
using Pinger3.Converters;

namespace Pinger3.TemplateControls.Settings;

public sealed class TimeSpanSettingControl : SettingControlBase
{
    public static readonly StyledProperty<TimeSpan> ValueProperty =
        AvaloniaProperty.Register<TimeSpanSettingControl, TimeSpan>(
            nameof(Value),
            defaultBindingMode: BindingMode.TwoWay);

    public static readonly StyledProperty<TimeSpan?> MinProperty =
        AvaloniaProperty.Register<TimeSpanSettingControl, TimeSpan?>(nameof(Min));

    public static readonly StyledProperty<TimeSpan?> MaxProperty =
        AvaloniaProperty.Register<TimeSpanSettingControl, TimeSpan?>(nameof(Max));

    public static readonly StyledProperty<TimeSpanFormat?> FormatProperty =
        AvaloniaProperty.Register<TimeSpanSettingControl, TimeSpanFormat?>(nameof(Format));

    public static readonly DirectProperty<TimeSpanSettingControl, string?> RangeTextProperty =
        AvaloniaProperty.RegisterDirect<TimeSpanSettingControl, string?>(
            nameof(RangeText),
            control => control.RangeText);

    public static readonly DirectProperty<TimeSpanSettingControl, bool> HasRangeTextProperty =
        AvaloniaProperty.RegisterDirect<TimeSpanSettingControl, bool>(
            nameof(HasRangeText),
            control => control.HasRangeText);

    public TimeSpan Value
    {
        get => GetValue(ValueProperty);
        set => SetValue(ValueProperty, value);
    }

    public TimeSpan? Min
    {
        get => GetValue(MinProperty);
        set => SetValue(MinProperty, value);
    }

    public TimeSpan? Max
    {
        get => GetValue(MaxProperty);
        set => SetValue(MaxProperty, value);
    }

    public TimeSpanFormat? Format
    {
        get => GetValue(FormatProperty);
        set => SetValue(FormatProperty, value);
    }

    public string? RangeText
    {
        get;
        private set => SetAndRaise(RangeTextProperty, ref field, value);
    }

    public bool HasRangeText
    {
        get;
        private set => SetAndRaise(HasRangeTextProperty, ref field, value);
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property == MinProperty || change.Property == MaxProperty)
            UpdateRangeText();
    }

    private void UpdateRangeText()
    {
        RangeText = (Min, Max) switch
        {
            ({ } min, { } max) =>
                $"Range: {TimeSpanToLargestUnitConverter.Format(min)} – {TimeSpanToLargestUnitConverter.Format(max)}",
            ({ } min, null) => $"Min: {TimeSpanToLargestUnitConverter.Format(min)}",
            (null, { } max) => $"Max: {TimeSpanToLargestUnitConverter.Format(max)}",
            _ => null
        };
        HasRangeText = RangeText is not null;
    }
}