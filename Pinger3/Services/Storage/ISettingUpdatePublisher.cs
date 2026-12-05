using System.Threading;
using System.Threading.Tasks;
using Pinger3.Services.Settings;

namespace Pinger3.Services;

public interface ISettingUpdatePublisher
{
    ValueTask PublishUpdateAsync<T>(
        SettingDefinition<T> definition,
        T value,
        CancellationToken ct = default) where T : notnull;
}