namespace Pinger3.ViewModels.Controls.Settings;

public abstract record SettingError(string Message);

public sealed record MissingSelectionError(string Message) : SettingError(Message);

public sealed record InvalidValueError(string Message) : SettingError(Message);

public sealed record OutOfRangeError(string Message) : SettingError(Message);

public sealed record SaveFailedError(string Message) : SettingError(Message);
