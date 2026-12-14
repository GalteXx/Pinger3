using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Pinger3.Core.Events;
using Pinger3.Core.Settings;
using Pinger3.Core.Settings.Definitions;
using Pinger3.Core.Storage;
using Pinger3.ViewModels.Controls.Settings;
using R3;

namespace Pinger3.ViewModels.PageViewModels;

public sealed partial class SettingsWindowViewModel : ObservableObject, ISettingsWindowViewModel, IDisposable
{
    private readonly List<(SettingItemViewModel Item, Func<CancellationToken, Task> CommitAsync)> _entries = [];
    private readonly Dictionary<string, SettingItemViewModel> _itemsByKey = new(StringComparer.Ordinal);
    private readonly ISettingsRepository _settingsRepository;
    private readonly IDisposable _subscription;

    public SettingsWindowViewModel(
        SettingsRegistry registry,
        ISettingsRepository settingsRepository,
        IEventNotifier<SettingEntry> settingEvents)
    {
        _settingsRepository = settingsRepository;

        var categories = new List<SettingsCategoryViewModel>(registry.Categories.Count);
        foreach (var category in registry.Categories)
        {
            var items = new List<SettingItemViewModel>(category.Settings.Count);
            foreach (var definition in category.Settings)
            {
                var item = CreateItem(definition);
                items.Add(item);
                _itemsByKey.Add(item.Key, item);
            }

            categories.Add(new SettingsCategoryViewModel(category.DisplayName, category.Description, items));
        }

        Categories = categories;

        _subscription = settingEvents.Events
            .ObserveOnUIThreadDispatcher()
            .Subscribe(OnExternalSettingChanged);
    }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(SaveErrorMessage))]
    [NotifyCanExecuteChangedFor(nameof(DiscardCommand))]
    public partial SaveFailedError? SaveError { get; private set; }

    public void Dispose()
    {
        _subscription.Dispose();
    }

    public IReadOnlyList<SettingsCategoryViewModel> Categories { get; }

    public string? SaveErrorMessage => SaveError?.Message;

    private SettingItemViewModel CreateItem(SettingDefinition definition)
    {
        return definition switch
        {
            BoolSetting boolSetting => RegisterItem(
                boolSetting,
                new BoolSettingViewModel(boolSetting, _settingsRepository.Get(boolSetting), OnItemStateChanged)),
            ChoiceSetting choiceSetting => RegisterItem(
                choiceSetting,
                new ChoiceSettingViewModel(choiceSetting, _settingsRepository.Get(choiceSetting), OnItemStateChanged)),
            TimeSpanSetting timeSpanSetting => RegisterItem(
                timeSpanSetting,
                new TimeSpanSettingViewModel(
                    timeSpanSetting,
                    _settingsRepository.Get(timeSpanSetting),
                    OnItemStateChanged)),
            _ => throw new NotSupportedException(
                $"Unsupported setting definition type '{definition.GetType().Name}' for key '{definition.Key}'.")
        };
    }

    private SettingItemViewModel RegisterItem<TValue>(
        SettingDefinition<TValue> definition,
        SettingItemViewModel<TValue> item) where TValue : notnull
    {
        _entries.Add((item, ct => CommitItemAsync(item, definition, ct)));
        return item;
    }

    private async Task CommitItemAsync<TValue>(
        SettingItemViewModel<TValue> item,
        SettingDefinition<TValue> definition,
        CancellationToken ct) where TValue : notnull
    {
        if (!item.IsModified || !item.TryGetValidValue(out var value))
            return;

        await _settingsRepository.SetAsync(definition, value, ct);
        item.MarkCommitted(value);
    }

    private void OnExternalSettingChanged(SettingEntry entry)
    {
        if (_itemsByKey.TryGetValue(entry.Key, out var item))
            item.ApplyExternalEntry(entry);
    }

    private void OnItemStateChanged()
    {
        SaveError = null;
        RefreshCommandStates();
    }

    private void RefreshCommandStates()
    {
        SaveCommand.NotifyCanExecuteChanged();
        DiscardCommand.NotifyCanExecuteChanged();
    }

    private bool CanSave()
    {
        return _entries.Any(static e => e.Item.IsModified) &&
               _entries.All(static e => e.Item.Error is null);
    }

    private bool CanDiscard()
    {
        return _entries.Any(static e => e.Item.IsModified || e.Item.Error is not null) ||
               SaveError is not null;
    }

    [RelayCommand(CanExecute = nameof(CanSave))]
    private async Task SaveAsync(CancellationToken ct)
    {
        SaveError = null;
        try
        {
            foreach (var (item, commitAsync) in _entries)
                if (item.IsModified)
                    await commitAsync(ct);
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (Exception ex)
        {
            SaveError = new SaveFailedError($"Failed to save settings: {ex.Message}");
        }
        finally
        {
            RefreshCommandStates();
        }
    }

    [RelayCommand(CanExecute = nameof(CanDiscard))]
    private void Discard()
    {
        SaveError = null;
        foreach (var (item, _) in _entries)
            item.Discard();

        RefreshCommandStates();
    }
}