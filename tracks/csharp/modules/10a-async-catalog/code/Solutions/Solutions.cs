// Solutions to the exercises of csharp/10a-async-catalog.
// Tests: dotnet test --filter "FullyQualifiedName~Solutions"
using System.Collections.Concurrent;
using System.Runtime.CompilerServices;
using System.Threading.Channels;

namespace Solutions;

#region retry
// Exercise 1: retry with exponential backoff; time comes from TimeProvider, so tests need no real waiting.
public static class AsyncRetry
{
    public static async Task<T> RetryAsync<T>(Func<CancellationToken, Task<T>> op, int attempts, TimeSpan baseDelay,
        TimeProvider time, CancellationToken ct = default)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(attempts, 1);
        for (int attempt = 1; ; attempt++)
        {
            try
            {
                return await op(ct);
            }
            catch (Exception e) when (attempt < attempts && e is not OperationCanceledException)
            {
                TimeSpan delay = baseDelay * Math.Pow(2, attempt - 1); // 1x, 2x, 4x...
                await Task.Delay(delay, time, ct);
            }
        }
    }
}
#endregion

#region debouncer
// Exercise 2: run the action once the calls have stopped for `delay`.
public sealed class Debouncer(TimeProvider time, TimeSpan delay, Action action) : IDisposable
{
    private readonly Lock _lock = new();
    private ITimer? _timer;

    public void Trigger()
    {
        lock (_lock)
        {
            _timer ??= time.CreateTimer(_ => action(), null, Timeout.InfiniteTimeSpan, Timeout.InfiniteTimeSpan);
            _timer.Change(delay, Timeout.InfiniteTimeSpan); // restart the countdown, fire once
        }
    }

    public void Dispose()
    {
        lock (_lock) _timer?.Dispose();
    }
}
#endregion

#region single-flight
// Exercise 3: concurrent callers for one key share one load; a failed load is forgotten.
public sealed class AsyncCache<TKey, TValue> where TKey : notnull
{
    private readonly ConcurrentDictionary<TKey, Lazy<Task<TValue>>> _items = new();

    public async Task<TValue> GetOrAddAsync(TKey key, Func<TKey, Task<TValue>> load)
    {
        var lazy = _items.GetOrAdd(key, k => new Lazy<Task<TValue>>(() => load(k)));
        try
        {
            return await lazy.Value;
        }
        catch
        {
            _items.TryRemove(new KeyValuePair<TKey, Lazy<Task<TValue>>>(key, lazy)); // only this attempt
            throw;
        }
    }
}
#endregion

#region hedging
// Exercise 4: the first successful result wins; the rest are canceled; all failed -> AggregateException.
public static class Hedging
{
    public static async Task<T> FirstSuccessfulAsync<T>(IReadOnlyList<Func<CancellationToken, Task<T>>> ops,
        CancellationToken ct = default)
    {
        using var cts = CancellationTokenSource.CreateLinkedTokenSource(ct);
        var pending = ops.Select(op => op(cts.Token)).ToList();
        var errors = new List<Exception>();
        while (pending.Count > 0)
        {
            Task<T> done = await Task.WhenAny(pending);
            pending.Remove(done);
            if (done.IsCompletedSuccessfully)
            {
                cts.Cancel();
                return done.Result;
            }
            errors.Add(done.Exception?.InnerException ?? new OperationCanceledException());
        }
        ct.ThrowIfCancellationRequested();
        throw new AggregateException("All attempts failed.", errors);
    }
}
#endregion

#region merge
// Exercise 5: merge async streams in arrival order through a channel.
public static class AsyncMerge
{
    public static async IAsyncEnumerable<T> MergeAsync<T>(IEnumerable<IAsyncEnumerable<T>> sources,
        [EnumeratorCancellation] CancellationToken ct = default)
    {
        using var cts = CancellationTokenSource.CreateLinkedTokenSource(ct);
        var channel = Channel.CreateUnbounded<T>();
        Task pump = Task.WhenAll(sources.Select(async source =>
        {
            await foreach (T item in source.WithCancellation(cts.Token))
                await channel.Writer.WriteAsync(item, cts.Token);
        })).ContinueWith(t => channel.Writer.Complete(t.Exception?.InnerException), TaskScheduler.Default);
        try
        {
            await foreach (T item in channel.Reader.ReadAllAsync(ct))
                yield return item;               // a source's exception surfaces here
        }
        finally
        {
            cts.Cancel();                        // the consumer stopped early: stop the producers
            await pump.ConfigureAwait(ConfigureAwaitOptions.SuppressThrowing);
        }
    }
}
#endregion

#region async-auto-reset
// Exercise 6: an async auto-reset event: Set releases exactly one waiter or stays signaled for the next one.
public sealed class AsyncAutoResetEvent
{
    private readonly Lock _lock = new();
    private readonly LinkedList<TaskCompletionSource> _waiters = new();
    private bool _signaled;

    public Task WaitAsync(CancellationToken ct = default)
    {
        lock (_lock)
        {
            if (_signaled) { _signaled = false; return Task.CompletedTask; }
            if (ct.IsCancellationRequested) return Task.FromCanceled(ct);
            var tcs = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
            LinkedListNode<TaskCompletionSource> node = _waiters.AddLast(tcs);
            if (ct.CanBeCanceled)
            {
                CancellationTokenRegistration reg = ct.Register(() =>
                {
                    lock (_lock)
                    {
                        if (node.List is null) return;   // already released by Set
                        _waiters.Remove(node);
                    }
                    tcs.TrySetCanceled(ct);
                });
                tcs.Task.ContinueWith(_ => reg.Dispose(), TaskScheduler.Default);
            }
            return tcs.Task;
        }
    }

    public void Set()
    {
        TaskCompletionSource? toRelease = null;
        lock (_lock)
        {
            if (_waiters.First is { } first) { _waiters.RemoveFirst(); toRelease = first.Value; }
            else _signaled = true;
        }
        toRelease?.TrySetResult(); // outside the lock
    }
}
#endregion
