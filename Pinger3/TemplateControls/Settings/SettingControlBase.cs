using Avalonia;
using Avalonia.Controls.Primitives;

namespace Pinger3.TemplateControls.Settings;

public abstract class SettingControlBase : TemplatedControl
{
    public static readonly StyledProperty<string> DisplayNameProperty =
        AvaloniaProperty.Register<SettingControlBase, string>(nameof(DisplayName), string.Empty);

    public static readonly StyledProperty<string?> DescriptionProperty =
        AvaloniaProperty.Register<SettingControlBase, string?>(nameof(Description));

    public static readonly DirectProperty<SettingControlBase, bool> HasDescriptionProperty =
        AvaloniaProperty.RegisterDirect<SettingControlBase, bool>(
            nameof(HasDescription),
            control => control.HasDescription);

    public string DisplayName
    {
        get => GetValue(DisplayNameProperty);
        set => SetValue(DisplayNameProperty, value);
    }

    public string? Description
    {
        get => GetValue(DescriptionProperty);
        set => SetValue(DescriptionProperty, value);
    }

    public bool HasDescription
    {
        get;
        private set => SetAndRaise(HasDescriptionProperty, ref field, value);
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property == DescriptionProperty)
            HasDescription = !string.IsNullOrWhiteSpace(change.GetNewValue<string?>());
    }
}
