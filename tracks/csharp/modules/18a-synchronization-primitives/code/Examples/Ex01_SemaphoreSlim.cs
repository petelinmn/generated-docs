// Example: SemaphoreSlim beyond the basics - timeouts, cancellation and a result per job.
// Module: csharp/18a-synchronization-primitives (basics)
// Tests: dotnet test --filter "FullyQualifiedName~Gate"
namespace Examples;

#region gate
public sealed class Gate(int permits) : IDisposable
{
    private readonly SemaphoreSlim _semaphore = new(permits, permits);

    public int Free => _semaphore.CurrentCount;

    // Returns false when no permit became free in time; nothing has to be released then.
    public async Task<bool> TryRunAsync(Func<Task> action, TimeSpan timeout, CancellationToken token = default)
    {
        if (!await _semaphore.WaitAsync(timeout, token)) return false;
        try
        {
            await action();
            return true;
        }
        finally
        {
            _semaphore.Release();   // only after a successful wait
        }
    }

    public void Dispose() => _semaphore.Dispose();
}
#endregion

#region throttle
public static class Throttled
{
    // Results keep the order of the input, although the jobs finish in any order.
    public static async Task<TResult[]> SelectAsync<T, TResult>(
        IEnumerable<T> source, int maxConcurrency,
        Func<T, CancellationToken, Task<TResult>> selector, CancellationToken token = default)
    {
        using var semaphore = new SemaphoreSlim(maxConcurrency);
        var tasks = source.Select(async item =>
        {
            await semaphore.WaitAsync(token);
            try { return await selector(item, token); }
            finally { semaphore.Release(); }
        });
        // WhenAll finishes only after every task has, so disposing the semaphore is safe.
        return await Task.WhenAll(tasks);
    }
}
#endregion
