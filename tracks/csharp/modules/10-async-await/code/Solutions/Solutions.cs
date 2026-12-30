// Solutions to the exercises of module csharp/10-async-await.
// Tests: dotnet test --filter "FullyQualifiedName~SolutionsTests"
namespace Solutions;

public static class Exercises
{
    // Exercise 1: sum results of several async sources in parallel.
    public static async Task<int> SumAsync(IEnumerable<Func<Task<int>>> sources)
    {
        var tasks = sources.Select(s => s()).ToList(); // start all, then await together
        int[] results = await Task.WhenAll(tasks);
        return results.Sum();
    }

    // Exercise 2: timeout that also cancels the underlying operation.
    public static async Task<T> WithTimeoutAsync<T>(Func<CancellationToken, Task<T>> op, TimeSpan timeout, CancellationToken ct = default)
    {
        using var cts = CancellationTokenSource.CreateLinkedTokenSource(ct);
        cts.CancelAfter(timeout);
        try
        {
            return await op(cts.Token);
        }
        catch (OperationCanceledException) when (!ct.IsCancellationRequested)
        {
            throw new TimeoutException($"Operation timed out after {timeout}.");
        }
    }

    // Exercise 3: bounded parallelism.
    public static async Task ForEachLimitedAsync<T>(IEnumerable<T> items, int maxConcurrency, Func<T, CancellationToken, Task> body, CancellationToken ct = default)
    {
        using var gate = new SemaphoreSlim(maxConcurrency);
        var tasks = new List<Task>();
        foreach (var item in items)
        {
            await gate.WaitAsync(ct);
            tasks.Add(Run(item));
        }
        await Task.WhenAll(tasks);

        async Task Run(T item)
        {
            try { await body(item, ct); }
            finally { gate.Release(); }
        }
    }

    // Exercise 4: retry with fixed delay.
    public static async Task<T> RetryAsync<T>(Func<int, CancellationToken, Task<T>> op, int maxAttempts, TimeSpan delay, CancellationToken ct = default)
    {
        for (int attempt = 1; ; attempt++)
        {
            try
            {
                return await op(attempt, ct);
            }
            catch (Exception) when (attempt < maxAttempts && !ct.IsCancellationRequested)
            {
                await Task.Delay(delay, ct);
            }
        }
    }

    // Exercise 5: first successful result, cancel the rest.
    public static async Task<T> FirstSuccessfulAsync<T>(IReadOnlyList<Func<CancellationToken, Task<T>>> ops, CancellationToken ct = default)
    {
        using var cts = CancellationTokenSource.CreateLinkedTokenSource(ct);
        var pending = ops.Select(op => op(cts.Token)).ToList();
        var errors = new List<Exception>();
        while (pending.Count > 0)
        {
            var done = await Task.WhenAny(pending);
            pending.Remove(done);
            if (done.IsCompletedSuccessfully)
            {
                await cts.CancelAsync();   // stop the losers
                return done.Result;
            }
            errors.Add(done.Exception!.GetBaseException());
        }
        throw new AggregateException("All operations failed.", errors);
    }
}
