using System;
using System.Threading;
using System.Threading.Tasks;
using Pinger3.Services.Settings;

namespace Pinger3.Services;

public interface ISettingUpdateNotifier
{
    IDisposable Subscribe<T>(
        SettingDefinition<T> definition,
        Func<T, CancellationToken, ValueTask> handler) where T : notnull;
}