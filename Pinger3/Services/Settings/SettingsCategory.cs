using System.Collections.Generic;

namespace Pinger3.Services.Settings;

public sealed record SettingsCategory(
    string DisplayName,
    string Description,
    IReadOnlyList<SettingDefinition> Settings
);