using Avalonia;
using Avalonia.Data;

namespace Pinger3.TemplateControls.Settings;

public sealed class BoolSettingControl : SettingControlBase
{
    public static readonly StyledProperty<bool> ValueProperty =
        AvaloniaProperty.Register<BoolSettingControl, bool>(
            nameof(Value),
            defaultBindingMode: BindingMode.TwoWay);

    public bool Value
    {
        get => GetValue(ValueProperty);
        set => SetValue(ValueProperty, value);
    }
}
