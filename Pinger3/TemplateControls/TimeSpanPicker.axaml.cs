using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Primitives;
using Avalonia.Data;
using Avalonia.Input;
using Avalonia.Input.Platform;
using Avalonia.Interactivity;
using Pinger3.Converters;

namespace Pinger3.TemplateControls;

[TemplatePart(PartHours, typeof(TextBox))]
[TemplatePart(PartMinutes, typeof(TextBox))]
[TemplatePart(PartSeconds, typeof(TextBox))]
[TemplatePart(PartMilliseconds, typeof(TextBox))]
[TemplatePart(PartHoursSeparator, typeof(Control))]
[TemplatePart(PartMinutesSeparator, typeof(Control))]
[TemplatePart(PartSecondsSeparator, typeof(Control))]
[PseudoClasses(":warning")]
public sealed class TimeSpanPicker : TemplatedControl
{
    private const string PartHours = "PART_Hours";
    private const string PartMinutes = "PART_Minutes";
    private const string PartSeconds = "PART_Seconds";
    private const string PartMilliseconds = "PART_Milliseconds";
    private const string PartHoursSeparator = "PART_HoursSeparator";
    private const string PartMinutesSeparator = "PART_MinutesSeparator";
    private const string PartSecondsSeparator = "PART_SecondsSeparator";

    private const int UnboundedLargestUnitMax = 9999;

    public static readonly StyledProperty<TimeSpan> ValueProperty =
        AvaloniaProperty.Register<TimeSpanPicker, TimeSpan>(
            nameof(Value),
            defaultBindingMode: BindingMode.TwoWay);

    public static readonly StyledProperty<TimeSpanFormat?> FormatProperty =
        AvaloniaProperty.Register<TimeSpanPicker, TimeSpanFormat?>(nameof(Format));

    public static readonly StyledProperty<TimeSpan?> MinimumProperty =
        AvaloniaProperty.Register<TimeSpanPicker, TimeSpan?>(nameof(Minimum));

    public static readonly StyledProperty<TimeSpan?> MaximumProperty =
        AvaloniaProperty.Register<TimeSpanPicker, TimeSpan?>(nameof(Maximum));

    public static readonly DirectProperty<TimeSpanPicker, bool> HasWarningProperty =
        AvaloniaProperty.RegisterDirect<TimeSpanPicker, bool>(
            nameof(HasWarning),
            control => control.HasWarning);

    public static readonly DirectProperty<TimeSpanPicker, string?> WarningMessageProperty =
        AvaloniaProperty.RegisterDirect<TimeSpanPicker, string?>(
            nameof(WarningMessage),
            control => control.WarningMessage);

    private static readonly SegmentSpec[] SegmentSpecs =
    [
        new(TimeSpanUnit.Hours, PartHours, 2, UnboundedLargestUnitMax, TimeSpan.TicksPerHour, 10),
        new(TimeSpanUnit.Minutes, PartMinutes, 2, 59, TimeSpan.TicksPerMinute, 10),
        new(TimeSpanUnit.Seconds, PartSeconds, 2, 59, TimeSpan.TicksPerSecond, 10),
        new(TimeSpanUnit.Milliseconds, PartMilliseconds, 3, 999, TimeSpan.TicksPerMillisecond, 50)
    ];

    private readonly TextBox?[] _segmentBoxes = new TextBox?[4];
    private Control? _hoursSeparator;
    private Control? _minutesSeparator;
    private Control? _secondsSeparator;
    private bool _syncing;

    public TimeSpan Value
    {
        get => GetValue(ValueProperty);
        set => SetValue(ValueProperty, value);
    }

    public TimeSpanFormat? Format
    {
        get => GetValue(FormatProperty);
        set => SetValue(FormatProperty, value);
    }

    public TimeSpan? Minimum
    {
        get => GetValue(MinimumProperty);
        set => SetValue(MinimumProperty, value);
    }

    public TimeSpan? Maximum
    {
        get => GetValue(MaximumProperty);
        set => SetValue(MaximumProperty, value);
    }

    public bool HasWarning
    {
        get;
        private set => SetAndRaise(HasWarningProperty, ref field, value);
    }

    public string? WarningMessage
    {
        get;
        private set => SetAndRaise(WarningMessageProperty, ref field, value);
    }

    public TimeSpanFormat EffectiveFormat => Format ?? TimeSpanFormat.InferFromMaximum(Maximum);

    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);

        DetachSegmentHandlers();

        for (var i = 0; i < SegmentSpecs.Length; i++)
            _segmentBoxes[i] = e.NameScope.Find<TextBox>(SegmentSpecs[i].PartName);

        _hoursSeparator = e.NameScope.Find<Control>(PartHoursSeparator);
        _minutesSeparator = e.NameScope.Find<Control>(PartMinutesSeparator);
        _secondsSeparator = e.NameScope.Find<Control>(PartSecondsSeparator);

        AttachSegmentHandlers();
        UpdateSegmentVisibility();
        UpdateWarning();
        SyncSegmentsFromValue(forceAll: true);
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property == FormatProperty ||
            change.Property == MaximumProperty ||
            change.Property == MinimumProperty)
        {
            UpdateSegmentVisibility();
            UpdateWarning();
            SyncSegmentsFromValue(forceAll: true);
            return;
        }

        if (change.Property == ValueProperty)
        {
            UpdateWarning();
            if (!_syncing)
                SyncSegmentsFromValue(forceAll: false);
            return;
        }

        if (change.Property == IsKeyboardFocusWithinProperty && !change.GetNewValue<bool>())
            FinalizeOnFocusLeave();
    }

    private void AttachSegmentHandlers()
    {
        for (var i = 0; i < _segmentBoxes.Length; i++)
        {
            if (_segmentBoxes[i] is not { } box)
                continue;

            box.AddHandler(KeyDownEvent, OnSegmentKeyDown, RoutingStrategies.Tunnel);
            box.AddHandler(TextInputEvent, OnSegmentTextInput, RoutingStrategies.Tunnel);
            box.AddHandler(PointerWheelChangedEvent, OnSegmentPointerWheelChanged, RoutingStrategies.Tunnel);
            box.TextChanged += OnSegmentTextChanged;
            box.LostFocus += OnSegmentLostFocus;
        }
    }

    private void DetachSegmentHandlers()
    {
        for (var i = 0; i < _segmentBoxes.Length; i++)
        {
            if (_segmentBoxes[i] is not { } box)
                continue;

            box.RemoveHandler(KeyDownEvent, OnSegmentKeyDown);
            box.RemoveHandler(TextInputEvent, OnSegmentTextInput);
            box.RemoveHandler(PointerWheelChangedEvent, OnSegmentPointerWheelChanged);
            box.TextChanged -= OnSegmentTextChanged;
            box.LostFocus -= OnSegmentLostFocus;
            _segmentBoxes[i] = null;
        }
    }

    private void UpdateSegmentVisibility()
    {
        var format = EffectiveFormat;

        for (var i = 0; i < SegmentSpecs.Length; i++)
        {
            if (_segmentBoxes[i] is { } box)
                box.IsVisible = format.Contains(SegmentSpecs[i].Unit);
        }

        if (_hoursSeparator is not null)
            _hoursSeparator.IsVisible = format.Contains(TimeSpanUnit.Hours) && format.Contains(TimeSpanUnit.Minutes);

        if (_minutesSeparator is not null)
            _minutesSeparator.IsVisible = format.Contains(TimeSpanUnit.Minutes) && format.Contains(TimeSpanUnit.Seconds);

        if (_secondsSeparator is not null)
            _secondsSeparator.IsVisible = format.Contains(TimeSpanUnit.Milliseconds);
    }

    private void UpdateWarning()
    {
        var format = EffectiveFormat;
        var value = Value;
        var (effectiveMin, effectiveMax) = GetEffectiveBounds();

        var hasPrecisionLoss = value.Ticks % format.SmallestUnitTicks != 0;
        var belowMin = value < effectiveMin;
        var aboveMax = effectiveMax is { } max && value > max;
        var outOfRange = belowMin || aboveMax;

        string? message = null;
        if (hasPrecisionLoss || outOfRange)
        {
            var actualText = TimeSpanToLargestUnitConverter.Format(value);

            message = (hasPrecisionLoss, outOfRange) switch
            {
                (true, true) =>
                    $"The actual value {actualText} cannot be shown accurately due to precision override and is outside the allowed range.",
                (true, false) =>
                    $"The actual value {actualText} cannot be fully shown due to precision override.",
                (false, true) when Minimum is not null && effectiveMax is { } rangeMax =>
                    $"The actual value {actualText} is outside the allowed range ({TimeSpanToLargestUnitConverter.Format(effectiveMin)} – {TimeSpanToLargestUnitConverter.Format(rangeMax)}).",
                (false, true) when aboveMax && effectiveMax is { } upperMax =>
                    $"The actual value {actualText} exceeds the maximum ({TimeSpanToLargestUnitConverter.Format(upperMax)}).",
                _ =>
                    $"The actual value {actualText} is below the minimum ({TimeSpanToLargestUnitConverter.Format(effectiveMin)})."
            };
        }

        WarningMessage = message;
        HasWarning = message is not null;
        PseudoClasses.Set(":warning", HasWarning);
    }

    private void SyncSegmentsFromValue(bool forceAll, int? skipIndex = null)
    {
        var format = EffectiveFormat;
        var value = Value;
        var nonNegativeTicks = Math.Max(0L, value.Ticks);

        _syncing = true;
        try
        {
            for (var i = 0; i < SegmentSpecs.Length; i++)
            {
                if (_segmentBoxes[i] is not { } box || !format.Contains(SegmentSpecs[i].Unit))
                    continue;

                if (skipIndex == i || (!forceAll && box.IsFocused))
                    continue;

                var spec = SegmentSpecs[i];
                var segmentValue = ExtractSegmentValue(nonNegativeTicks, spec, format.LargestUnit);
                var formatted = FormatSegmentValue(segmentValue, spec.DefaultDigits);
                if (!string.Equals(box.Text, formatted, StringComparison.Ordinal))
                    box.Text = formatted;
            }
        }
        finally
        {
            _syncing = false;
        }
    }

    private void OnSegmentKeyDown(object? sender, KeyEventArgs e)
    {
        if (sender is not TextBox box)
            return;

        var index = FindSegmentIndex(box);
        if (index < 0)
            return;

        if (IsPasteGesture(e))
        {
            e.Handled = true;
            _ = HandlePasteAsync(index);
            return;
        }

        var text = box.Text ?? string.Empty;
        var hasSelection = box.SelectionStart != box.SelectionEnd;

        switch (e.Key)
        {
            case Key.Tab:
            {
                var target = e.KeyModifiers.HasFlag(KeyModifiers.Shift)
                    ? FindPreviousVisibleSegment(index)
                    : FindNextVisibleSegment(index);
                if (target >= 0)
                {
                    FocusSegment(target, selectAll: true);
                    e.Handled = true;
                }

                break;
            }

            case Key.Left when e.KeyModifiers == KeyModifiers.None && !hasSelection && box.CaretIndex == 0:
            {
                var prev = FindPreviousVisibleSegment(index);
                if (prev >= 0)
                {
                    FocusSegment(prev, selectAll: false, caretAtEnd: true);
                    e.Handled = true;
                }

                break;
            }

            case Key.Right when e.KeyModifiers == KeyModifiers.None && !hasSelection && box.CaretIndex == text.Length:
            {
                var next = FindNextVisibleSegment(index);
                if (next >= 0)
                {
                    FocusSegment(next, selectAll: false, caretAtEnd: false);
                    e.Handled = true;
                }

                break;
            }

            case Key.Back when e.KeyModifiers == KeyModifiers.None && !hasSelection && box.CaretIndex == 0:
            {
                var prev = FindPreviousVisibleSegment(index);
                if (prev >= 0 && _segmentBoxes[prev] is { } prevBox)
                {
                    var prevText = prevBox.Text ?? string.Empty;
                    if (prevText.Length > 0)
                    {
                        SetSegmentText(prevBox, prevText[..^1], prevText.Length - 1);
                        CommitFromUserSegments(allowBelowMinimum: true, activeIndex: prev);
                    }

                    FocusSegment(prev, selectAll: false, caretAtEnd: true);
                    e.Handled = true;
                }

                break;
            }

            case Key.Delete when e.KeyModifiers == KeyModifiers.None && !hasSelection && box.CaretIndex == text.Length:
            {
                var next = FindNextVisibleSegment(index);
                if (next >= 0 && _segmentBoxes[next] is { } nextBox)
                {
                    var nextText = nextBox.Text ?? string.Empty;
                    if (nextText.Length > 0)
                    {
                        SetSegmentText(nextBox, nextText[1..], 0);
                        CommitFromUserSegments(allowBelowMinimum: true, activeIndex: next);
                    }

                    FocusSegment(next, selectAll: false, caretAtEnd: false);
                    e.Handled = true;
                }

                break;
            }

            case Key.Up:
            case Key.Down:
            {
                var direction = e.Key == Key.Up ? 1 : -1;
                var step = e.KeyModifiers.HasFlag(KeyModifiers.Shift) ? SegmentSpecs[index].ShiftStep : 1;
                StepSegment(index, direction * step);
                e.Handled = true;
                break;
            }

            case Key.Enter:
            {
                CommitFromUserSegments(allowBelowMinimum: false);
                SyncSegmentsFromValue(forceAll: true);
                box.SelectAll();
                e.Handled = true;
                break;
            }
        }
    }

    private void OnSegmentTextInput(object? sender, TextInputEventArgs e)
    {
        if (sender is not TextBox box)
            return;

        var index = FindSegmentIndex(box);
        if (index < 0)
            return;

        var input = e.Text;
        if (string.IsNullOrEmpty(input))
            return;

        if (input is ":" or ".")
        {
            var next = FindNextVisibleSegment(index);
            if (next >= 0)
                FocusSegment(next, selectAll: true);

            e.Handled = true;
            return;
        }

        e.Handled = true;
        if (!AreAllAsciiDigits(input))
            return;

        ApplyDigitInput(index, input);
    }

    private void OnSegmentTextChanged(object? sender, TextChangedEventArgs e)
    {
        if (_syncing || sender is not TextBox box || !box.IsFocused)
            return;

        var index = FindSegmentIndex(box);
        if (index < 0)
            return;

        var raw = box.Text ?? string.Empty;
        var sanitized = FilterAsciiDigits(raw);
        var (segmentMax, maxDigits) = GetSegmentLimits(index);

        if (sanitized.Length > maxDigits)
            sanitized = sanitized[..maxDigits];

        if (sanitized.Length > 0 &&
            int.TryParse(sanitized, NumberStyles.None, CultureInfo.InvariantCulture, out var parsed) &&
            parsed > segmentMax)
        {
            sanitized = segmentMax.ToString(CultureInfo.InvariantCulture);
        }

        if (!string.Equals(raw, sanitized, StringComparison.Ordinal))
            SetSegmentText(box, sanitized, Math.Min(box.CaretIndex, sanitized.Length));

        CommitFromUserSegments(allowBelowMinimum: true, activeIndex: index);
    }

    private void OnSegmentLostFocus(object? sender, RoutedEventArgs e)
    {
        if (_syncing || sender is not TextBox box)
            return;

        var index = FindSegmentIndex(box);
        if (index < 0)
            return;

        var spec = SegmentSpecs[index];
        var parsed = ParseSegmentText(box.Text);
        var formatted = FormatSegmentValue(parsed, spec.DefaultDigits);

        if (!string.Equals(box.Text, formatted, StringComparison.Ordinal))
            SetSegmentText(box, formatted, formatted.Length);
    }

    private void OnSegmentPointerWheelChanged(object? sender, PointerWheelEventArgs e)
    {
        if (sender is not TextBox box || !box.IsFocused)
            return;

        var index = FindSegmentIndex(box);
        if (index < 0 || e.Delta.Y == 0)
            return;

        var direction = e.Delta.Y > 0 ? 1 : -1;
        var step = e.KeyModifiers.HasFlag(KeyModifiers.Shift) ? SegmentSpecs[index].ShiftStep : 1;
        StepSegment(index, direction * step);
        e.Handled = true;
    }

    private void ApplyDigitInput(int index, string digits)
    {
        if (_segmentBoxes[index] is not { } box)
            return;

        var existing = box.Text ?? string.Empty;
        var selStart = Math.Clamp(Math.Min(box.SelectionStart, box.SelectionEnd), 0, existing.Length);
        var selEnd = Math.Clamp(Math.Max(box.SelectionStart, box.SelectionEnd), 0, existing.Length);
        var (segmentMax, maxDigits) = GetSegmentLimits(index);

        string candidate;
        int nextCaret;
        var shiftedLeadingZero = false;
        if (selStart == selEnd &&
            selStart == existing.Length &&
            existing.Length == maxDigits &&
            digits.Length == 1 &&
            existing[0] == '0')
        {
            candidate = string.Concat(existing.AsSpan(1), digits.AsSpan());
            nextCaret = candidate.Length;
            shiftedLeadingZero = true;
        }
        else
        {
            candidate = string.Concat(existing.AsSpan(0, selStart), digits.AsSpan(), existing.AsSpan(selEnd));
            nextCaret = selStart + digits.Length;
        }

        if (candidate.Length > maxDigits)
            return;

        if (int.TryParse(candidate, NumberStyles.None, CultureInfo.InvariantCulture, out var numericValue) &&
            numericValue > segmentMax)
        {
            candidate = segmentMax.ToString(CultureInfo.InvariantCulture);
            nextCaret = candidate.Length;
        }

        SetSegmentText(box, candidate, nextCaret);
        CommitFromUserSegments(allowBelowMinimum: true, activeIndex: index);

        var format = EffectiveFormat;
        var isBoundedWidth = SegmentSpecs[index].Unit != format.LargestUnit || Maximum is not null;
        if (!shiftedLeadingZero && isBoundedWidth && nextCaret == candidate.Length && candidate.Length == maxDigits)
        {
            var next = FindNextVisibleSegment(index);
            if (next >= 0)
                FocusSegment(next, selectAll: true);
        }
    }

    private void StepSegment(int index, int deltaUnits)
    {
        var spec = SegmentSpecs[index];
        var (effectiveMin, effectiveMax) = GetEffectiveBounds();
        var baseValue = AssembleVisibleTimeSpan();
        var deltaTicks = (long)deltaUnits * spec.UnitTicks;
        var candidateTicks = SaturatingAdd(baseValue.Ticks, deltaTicks);
        var clamped = ClampToBounds(new TimeSpan(candidateTicks), effectiveMin, effectiveMax);

        AssignUserValue(clamped);
        SyncSegmentsFromValue(forceAll: true);

        if (_segmentBoxes[index] is { } box)
            box.SelectAll();
    }

    private void CommitFromUserSegments(bool allowBelowMinimum, int? activeIndex = null)
    {
        var assembled = AssembleVisibleTimeSpan();
        var (effectiveMin, effectiveMax) = GetEffectiveBounds();

        if (effectiveMax is { } max && assembled > max)
        {
            AssignUserValue(max);
            SyncSegmentsFromValue(forceAll: activeIndex is null, skipIndex: activeIndex);
            return;
        }

        if (assembled < effectiveMin)
        {
            if (allowBelowMinimum)
                return;

            AssignUserValue(effectiveMin);
            SyncSegmentsFromValue(forceAll: true);
            return;
        }

        AssignUserValue(assembled);
    }

    private void FinalizeOnFocusLeave()
    {
        var assembled = AssembleVisibleTimeSpan();
        var projectedCurrent = ProjectVisibleTimeSpan(Value);

        if (assembled != projectedCurrent)
            CommitFromUserSegments(allowBelowMinimum: false);

        SyncSegmentsFromValue(forceAll: true);
    }

    private void AssignUserValue(TimeSpan value)
    {
        if (Value == value)
            return;

        _syncing = true;
        try
        {
            SetCurrentValue(ValueProperty, value);
        }
        finally
        {
            _syncing = false;
        }
    }

    private async Task HandlePasteAsync(int activeIndex)
    {
        var clipboard = TopLevel.GetTopLevel(this)?.Clipboard;
        if (clipboard is null)
            return;

        var rawText = await clipboard.TryGetTextAsync();
        if (string.IsNullOrWhiteSpace(rawText))
            return;

        var trimmed = rawText.Trim();
        if (AreAllAsciiDigits(trimmed))
        {
            ApplyDigitInput(activeIndex, trimmed);
            return;
        }

        if (!TryParsePastedTimeSpan(trimmed, EffectiveFormat, out var parsed))
            return;

        var truncatedTicks = (parsed.Ticks / EffectiveFormat.SmallestUnitTicks) * EffectiveFormat.SmallestUnitTicks;
        var (effectiveMin, effectiveMax) = GetEffectiveBounds();
        var clamped = ClampToBounds(new TimeSpan(truncatedTicks), effectiveMin, effectiveMax);

        AssignUserValue(clamped);
        SyncSegmentsFromValue(forceAll: true);
    }

    private TimeSpan AssembleVisibleTimeSpan()
    {
        var format = EffectiveFormat;
        long totalTicks = 0;

        for (var i = 0; i < SegmentSpecs.Length; i++)
        {
            var spec = SegmentSpecs[i];
            if (!format.Contains(spec.Unit) || _segmentBoxes[i] is not { } box)
                continue;

            var value = ParseSegmentText(box.Text);
            totalTicks = SaturatingAdd(totalTicks, (long)value * spec.UnitTicks);
        }

        return new TimeSpan(totalTicks);
    }

    private TimeSpan ProjectVisibleTimeSpan(TimeSpan value)
    {
        var format = EffectiveFormat;
        var nonNegativeTicks = Math.Max(0L, value.Ticks);
        long totalTicks = 0;

        for (var i = 0; i < SegmentSpecs.Length; i++)
        {
            var spec = SegmentSpecs[i];
            if (!format.Contains(spec.Unit))
                continue;

            var segmentValue = ExtractSegmentValue(nonNegativeTicks, spec, format.LargestUnit);
            totalTicks = SaturatingAdd(totalTicks, (long)segmentValue * spec.UnitTicks);
        }

        return new TimeSpan(totalTicks);
    }

    private (int SegmentMax, int MaxDigits) GetSegmentLimits(int index)
    {
        var spec = SegmentSpecs[index];
        var format = EffectiveFormat;

        if (spec.Unit != format.LargestUnit)
            return (spec.ModularMax, spec.DefaultDigits);

        if (Maximum is { } max)
        {
            var maxUnits = (int)Math.Clamp(max.Ticks / spec.UnitTicks, 0, int.MaxValue);
            return (maxUnits, Math.Max(spec.DefaultDigits, CountDigits(maxUnits)));
        }

        var unboundedMax = spec.Unit == TimeSpanUnit.Milliseconds ? 999_999 : UnboundedLargestUnitMax;
        return (unboundedMax, Math.Max(spec.DefaultDigits, CountDigits(unboundedMax)));
    }

    private (TimeSpan EffectiveMin, TimeSpan? EffectiveMax) GetEffectiveBounds()
    {
        var effectiveMin = Minimum is { } min && min > TimeSpan.Zero ? min : TimeSpan.Zero;
        if (Maximum is not { } max)
            return (effectiveMin, null);

        var effectiveMax = max < effectiveMin ? effectiveMin : max;
        return (effectiveMin, effectiveMax);
    }

    private static TimeSpan ClampToBounds(TimeSpan value, TimeSpan min, TimeSpan? max)
    {
        if (value < min)
            return min;
        if (max is { } upper && value > upper)
            return upper;

        return value;
    }

    private static int ExtractSegmentValue(long nonNegativeTicks, SegmentSpec spec, TimeSpanUnit largestUnit)
    {
        if (spec.Unit == largestUnit)
            return (int)Math.Clamp(nonNegativeTicks / spec.UnitTicks, 0, int.MaxValue);

        return spec.Unit switch
        {
            TimeSpanUnit.Hours => (int)(nonNegativeTicks / TimeSpan.TicksPerHour),
            TimeSpanUnit.Minutes => (int)((nonNegativeTicks / TimeSpan.TicksPerMinute) % 60),
            TimeSpanUnit.Seconds => (int)((nonNegativeTicks / TimeSpan.TicksPerSecond) % 60),
            TimeSpanUnit.Milliseconds => (int)((nonNegativeTicks / TimeSpan.TicksPerMillisecond) % 1000),
            _ => 0
        };
    }

    private void SetSegmentText(TextBox box, string text, int caretIndex)
    {
        _syncing = true;
        try
        {
            box.Text = text;
            box.SelectionStart = caretIndex;
            box.SelectionEnd = caretIndex;
            box.CaretIndex = caretIndex;
        }
        finally
        {
            _syncing = false;
        }
    }

    private void FocusSegment(int index, bool selectAll, bool caretAtEnd = false)
    {
        if (_segmentBoxes[index] is not { } box)
            return;

        box.Focus();
        if (selectAll)
        {
            box.SelectAll();
            return;
        }

        var caret = caretAtEnd ? (box.Text?.Length ?? 0) : 0;
        box.SelectionStart = caret;
        box.SelectionEnd = caret;
        box.CaretIndex = caret;
    }

    private int FindSegmentIndex(TextBox box)
    {
        for (var i = 0; i < _segmentBoxes.Length; i++)
        {
            if (ReferenceEquals(_segmentBoxes[i], box))
                return i;
        }

        return -1;
    }

    private int FindPreviousVisibleSegment(int currentIndex)
    {
        for (var i = currentIndex - 1; i >= 0; i--)
        {
            if (_segmentBoxes[i] is { IsVisible: true })
                return i;
        }

        return -1;
    }

    private int FindNextVisibleSegment(int currentIndex)
    {
        for (var i = currentIndex + 1; i < _segmentBoxes.Length; i++)
        {
            if (_segmentBoxes[i] is { IsVisible: true })
                return i;
        }

        return -1;
    }

    private static bool IsPasteGesture(KeyEventArgs e)
    {
        if (e.Key == Key.V && (e.KeyModifiers == KeyModifiers.Control || e.KeyModifiers == KeyModifiers.Meta))
            return true;

        return e.Key == Key.Insert && e.KeyModifiers == KeyModifiers.Shift;
    }

    private static bool TryParsePastedTimeSpan(string text, TimeSpanFormat format, out TimeSpan result)
    {
        result = default;

        if (text.StartsWith('.') &&
            int.TryParse(text.AsSpan(1), NumberStyles.None, CultureInfo.InvariantCulture, out var msOnly))
        {
            result = TimeSpan.FromMilliseconds(msOnly);
            return true;
        }

        var dotIndex = text.IndexOf('.');
        var mainPart = dotIndex >= 0 ? text[..dotIndex] : text;
        var fractionalPart = dotIndex >= 0 ? text[(dotIndex + 1)..] : null;

        var colonParts = mainPart.Split(':');
        if (colonParts.Length is >= 1 and <= 3 &&
            TryParseIntParts(colonParts, out var numbers))
        {
            var ms = 0;
            if (fractionalPart is not null)
            {
                if (!AreAllAsciiDigits(fractionalPart) || fractionalPart.Length == 0 || fractionalPart.Length > 3)
                    return TimeSpan.TryParse(text, CultureInfo.InvariantCulture, out result);

                ms = int.Parse(fractionalPart, NumberStyles.None, CultureInfo.InvariantCulture);
            }

            if (colonParts.Length == 3)
            {
                result = new TimeSpan(0, numbers[0], numbers[1], numbers[2], ms);
                return true;
            }

            if (colonParts.Length == 2)
            {
                result = format.LargestUnit == TimeSpanUnit.Hours && format.SmallestUnit == TimeSpanUnit.Minutes && fractionalPart is null
                    ? new TimeSpan(0, numbers[0], numbers[1], 0, 0)
                    : new TimeSpan(0, 0, numbers[0], numbers[1], ms);
                return true;
            }

            if (colonParts.Length == 1 && fractionalPart is not null)
            {
                result = new TimeSpan(0, 0, 0, numbers[0], ms);
                return true;
            }
        }

        return TimeSpan.TryParse(text, CultureInfo.InvariantCulture, out result);
    }

    private static bool TryParseIntParts(IReadOnlyList<string> parts, out int[] values)
    {
        values = new int[parts.Count];
        for (var i = 0; i < parts.Count; i++)
        {
            if (!int.TryParse(parts[i], NumberStyles.None, CultureInfo.InvariantCulture, out values[i]))
                return false;
        }

        return true;
    }

    private static int ParseSegmentText(string? text)
    {
        if (string.IsNullOrEmpty(text))
            return 0;

        return int.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out var value) ? value : 0;
    }

    private static string FormatSegmentValue(int value, int minDigits)
    {
        return value.ToString($"D{minDigits}", CultureInfo.InvariantCulture);
    }

    private static bool AreAllAsciiDigits(string text)
    {
        foreach (var ch in text)
        {
            if (!char.IsAsciiDigit(ch))
                return false;
        }

        return text.Length > 0;
    }

    private static string FilterAsciiDigits(string text)
    {
        if (text.Length == 0 || AreAllAsciiDigits(text))
            return text;

        var buffer = new char[text.Length];
        var length = 0;
        foreach (var ch in text)
        {
            if (char.IsAsciiDigit(ch))
                buffer[length++] = ch;
        }

        return new string(buffer, 0, length);
    }

    private static int CountDigits(int value)
    {
        if (value < 10) return 1;
        if (value < 100) return 2;
        if (value < 1000) return 3;
        if (value < 10000) return 4;
        return value.ToString(CultureInfo.InvariantCulture).Length;
    }

    private static long SaturatingAdd(long a, long b)
    {
        try
        {
            return checked(a + b);
        }
        catch (OverflowException)
        {
            return b >= 0 ? TimeSpan.MaxValue.Ticks : 0;
        }
    }

    private sealed record SegmentSpec(
        TimeSpanUnit Unit,
        string PartName,
        int DefaultDigits,
        int ModularMax,
        long UnitTicks,
        int ShiftStep);
}
