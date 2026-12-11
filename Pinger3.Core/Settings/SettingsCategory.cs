using System.Collections.Generic;
using Pinger3.Core.Settings.Definitions;

namespace Pinger3.Core.Settings;

public sealed record SettingsCategory(
    string DisplayName,
    string Description,
    IReadOnlyList<SettingDefinition> Settings
);