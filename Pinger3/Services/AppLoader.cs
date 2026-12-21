using System;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using Pinger3.Pinging;
using Pinger3.Storage.Cache;
using Pinger3.Storage.Migration;
using R3;

namespace Pinger3.Services;

internal sealed class AppLoader(
    IStorageMigrator migrator,
    ICacheLoader cacheLoader,
    IScheduleLoader scheduleLoader) : IAppLoader, IDisposable
{
    private readonly CancellationTokenSource _cancelCts = new();
    private readonly Subject<LoadProgress> _progress = new();

    public Observable<LoadProgress> Progress => _progress;

    public async Task<LoadStatus> LoadAsync(CancellationToken ct = default)
    {
        var stopwatch = Stopwatch.StartNew();
        using var linkedCts = CancellationTokenSource.CreateLinkedTokenSource(ct, _cancelCts.Token);
        var token = linkedCts.Token;

        try
        {
            token.ThrowIfCancellationRequested();
            _progress.OnNext(new LoadProgress(LoadStatus.InProgress, "Updating Data Storage"));
            await migrator.MigrateAsync(token).ConfigureAwait(false);

            token.ThrowIfCancellationRequested();
            _progress.OnNext(new LoadProgress(LoadStatus.InProgress, "Loading Application Data"));
            await cacheLoader.LoadApplicationCacheAsync(token).ConfigureAwait(false);

            token.ThrowIfCancellationRequested();
            _progress.OnNext(new LoadProgress(LoadStatus.InProgress, "Loading Ping Schedule"));
            await scheduleLoader.LoadScheduleAsync(token).ConfigureAwait(false);

            _progress.OnNext(new LoadProgress(LoadStatus.Success, "Ready"));
            _progress.OnCompleted();
            return LoadStatus.Success;
        }
        catch (OperationCanceledException) when (token.IsCancellationRequested)
        {
            _progress.OnNext(new LoadProgress(LoadStatus.Cancelled, "Loading cancelled"));
            _progress.OnCompleted();
            return LoadStatus.Cancelled;
        }
        catch (Exception ex)
        {
            _progress.OnNext(new LoadProgress(LoadStatus.Faulted, ex.ToString()));
            _progress.OnCompleted();
            return LoadStatus.Faulted;
        }
        finally
        {
            stopwatch.Stop();
            Debug.WriteLine($"Startup time: {stopwatch.Elapsed}");
        }
    }

    public void Cancel()
    {
        _cancelCts.Cancel();
    }

    public void Dispose()
    {
        _cancelCts.Dispose();
        _progress.Dispose();
    }
}