using System.Collections.Generic;
using Avalonia;
using Avalonia.Data;

namespace Pinger3.TemplateControls.Settings;

public sealed class ChoiceSettingControl : SettingControlBase
{
    public static readonly StyledProperty<string?> ValueProperty =
        AvaloniaProperty.Register<ChoiceSettingControl, string?>(
            nameof(Value),
            defaultBindingMode: BindingMode.TwoWay);

    public static readonly StyledProperty<IEnumerable<string>?> OptionsProperty =
        AvaloniaProperty.Register<ChoiceSettingControl, IEnumerable<string>?>(nameof(Options));

    public string? Value
    {
        get => GetValue(ValueProperty);
        set => SetValue(ValueProperty, value);
    }

    public IEnumerable<string>? Options
    {
        get => GetValue(OptionsProperty);
        set => SetValue(OptionsProperty, value);
    }
}
