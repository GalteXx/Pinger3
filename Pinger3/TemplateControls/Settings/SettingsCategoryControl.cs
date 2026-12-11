using Avalonia;
using Avalonia.Controls;

namespace Pinger3.TemplateControls.Settings;

public sealed class SettingsCategoryControl : ItemsControl
{
    public static readonly StyledProperty<string> DisplayNameProperty =
        AvaloniaProperty.Register<SettingsCategoryControl, string>(nameof(DisplayName), string.Empty);

    public static readonly StyledProperty<string?> DescriptionProperty =
        AvaloniaProperty.Register<SettingsCategoryControl, string?>(nameof(Description));

    public static readonly DirectProperty<SettingsCategoryControl, bool> HasDescriptionProperty =
        AvaloniaProperty.RegisterDirect<SettingsCategoryControl, bool>(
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
