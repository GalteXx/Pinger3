using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Pinger3.Core.Settings.Definitions;
using Pinger3.ViewModels.Controls.Settings;
using Pinger3.ViewModels.PageViewModels;

namespace Pinger3.ViewModels.Design.Settings;

internal sealed class SettingsWindowViewModelDesign : ObservableObject, ISettingsWindowViewModel
{
    public SettingsWindowViewModelDesign()
    {
        Categories =
        [
            new SettingsCategoryViewModel(
                "Popout",
                "Behaviour and appearance of a popout widgetее",
                new SettingGenerator())
        ];
    }

    public IReadOnlyList<SettingsCategoryViewModel> Categories { get; }

    public string? SaveErrorMessage => null;

    public IAsyncRelayCommand SaveCommand { get; } = new AsyncRelayCommand(() => Task.CompletedTask);

    public IRelayCommand DiscardCommand { get; } = new RelayCommand(() => { });

    private class SettingGenerator : IReadOnlyList<SettingItemViewModel>
    {
        public IEnumerator<SettingItemViewModel> GetEnumerator()
        {
            for (var i = 0; i < Count; i++)
                yield return this[i];
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        public int Count => 300;

        public SettingItemViewModel this[int index] =>
            RandomSettingViewModel(Random.Shared.Next(3), index);

        private SettingItemViewModel RandomSettingViewModel(int rand, int index)
        {
            return rand switch
            {
                0 => new TimeSpanSettingViewModel(
                    new TimeSpanSetting(
                        $"design.timeSpanSettingKey{index}",
                        $"Refresh interval | {index}",
                        "Delay between consecutive updates",
                        TimeSpan.FromSeconds(1),
                        TimeSpan.FromMilliseconds(Random.Shared.NextDouble() % 10000),
                        TimeSpan.FromHours(Random.Shared.NextDouble() % 10)),
                    TimeSpan.FromSeconds(1)),
                1 => new BoolSettingViewModel(
                    new BoolSetting(
                        $"design.boolSettingKey{index}",
                        $"Some Bool Setting {index}",
                        "Should widget open by default when the App is launched",
                        index % 2 == 0),
                    index % 2 == 0),
                2 => new ChoiceSettingViewModel(
                    new ChoiceSetting(
                        $"design.choiceSetting{index}",
                        $"Some Choice Setting {index}",
                        "Description",
                        index.ToString(),
                        [.. Enumerable.Range(0, index).Select(x => x.ToString())]),
                    Enumerable.Range(0, index).First().ToString(),
                    () => { }),
                _ => throw new ArgumentOutOfRangeException(nameof(rand), rand, null)
            };
        }
    }
}