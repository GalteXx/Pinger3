using System;
using Avalonia;
using Avalonia.Controls.Primitives;

namespace Pinger3.TemplateControls;

public class PingDisplay : TemplatedControl
{
    public static readonly StyledProperty<TimeSpan> PingProperty =
        AvaloniaProperty.Register<PingDisplay, TimeSpan>(nameof(Ping));

    public static readonly StyledProperty<TimeSpan> ResponseWaitingTimeProperty =
        AvaloniaProperty.Register<PingDisplay, TimeSpan>(nameof(ResponseWaitingTime));

    public static readonly StyledProperty<string> AddressProperty =
        AvaloniaProperty.Register<PingDisplay, string>(nameof(Address));

    public static readonly StyledProperty<string> AddressNameProperty =
        AvaloniaProperty.Register<PingDisplay, string>(nameof(AddressName));

    public static readonly StyledProperty<string?> StyleClassesProperty =
        AvaloniaProperty.Register<PingDisplay, string?>(nameof(StyleClasses));

    public TimeSpan Ping
    {
        get => GetValue(PingProperty);
        set => SetValue(PingProperty, value);
    }

    public TimeSpan ResponseWaitingTime
    {
        get => GetValue(ResponseWaitingTimeProperty);
        set => SetValue(ResponseWaitingTimeProperty, value);
    }

    public string Address
    {
        get => GetValue(AddressProperty);
        set => SetValue(AddressProperty, value);
    }

    public string AddressName
    {
        get => GetValue(AddressNameProperty);
        set => SetValue(AddressNameProperty, value);
    }

    public string? StyleClasses
    {
        get => GetValue(StyleClassesProperty);
        set => SetValue(StyleClassesProperty, value);
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property != StyleClassesProperty)
            return;

        UpdateStyleClasses(change.GetOldValue<string?>(), change.GetNewValue<string?>());
    }

    private void UpdateStyleClasses(string? oldClasses, string? newClasses)
    {
        if (!string.IsNullOrWhiteSpace(oldClasses))
        {
            foreach (var className in oldClasses.Split(' ', StringSplitOptions.RemoveEmptyEntries))
                Classes.Set(className, false);
        }

        if (string.IsNullOrWhiteSpace(newClasses))
            return;

        foreach (var className in newClasses.Split(' ', StringSplitOptions.RemoveEmptyEntries))
            Classes.Set(className, true);
    }
}