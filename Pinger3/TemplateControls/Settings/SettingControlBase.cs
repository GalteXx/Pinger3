using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Primitives;

namespace Pinger3.TemplateControls.Settings;

[PseudoClasses(":error")]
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

    public static readonly StyledProperty<string?> ErrorMessageProperty =
        AvaloniaProperty.Register<SettingControlBase, string?>(nameof(ErrorMessage));

    public static readonly DirectProperty<SettingControlBase, bool> HasErrorProperty =
        AvaloniaProperty.RegisterDirect<SettingControlBase, bool>(
            nameof(HasError),
            control => control.HasError);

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

    public string? ErrorMessage
    {
        get => GetValue(ErrorMessageProperty);
        set => SetValue(ErrorMessageProperty, value);
    }

    public bool HasError
    {
        get;
        private set => SetAndRaise(HasErrorProperty, ref field, value);
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property == DescriptionProperty)
        {
            HasDescription = !string.IsNullOrWhiteSpace(change.GetNewValue<string?>());
        }
        else if (change.Property == ErrorMessageProperty)
        {
            HasError = !string.IsNullOrWhiteSpace(change.GetNewValue<string?>());
            PseudoClasses.Set(":error", HasError);
        }
    }
}