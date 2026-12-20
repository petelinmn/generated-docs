// Example: one-time initialization — Lazy<T> modes and LazyInitializer.
// Module: csharp/18b-synchronization-catalog (advanced, expert)
// Tests: dotnet test --filter "FullyQualifiedName~LazyInit"
namespace Examples;

public static class LazyInit
{
    #region modes
    // ExecutionAndPublication runs the factory once; PublicationOnly lets every racing thread run it
    // and keeps the first result. Returns how many times the factory ran with `threads` racing threads.
    public static int FactoryRuns(LazyThreadSafetyMode mode, int threads)
    {
        var runs = 0;
        using var start = new Barrier(threads);
        var lazy = new Lazy<int>(() =>
        {
            Interlocked.Increment(ref runs);
            Thread.Sleep(50); // wide window for the race
            return 1;
        }, mode);
        var workers = Enumerable.Range(0, threads).Select(_ => new Thread(() =>
        {
            start.SignalAndWait();
            _ = lazy.Value;
        })).ToList();
        workers.ForEach(t => t.Start());
        workers.ForEach(t => t.Join());
        return runs;
    }
    #endregion

    #region cached-exception
    // With ExecutionAndPublication an exception from the factory is cached: every later Value rethrows it.
    public static (string First, string Second) CachedFailure()
    {
        var attempts = 0;
        var lazy = new Lazy<int>(() => throw new InvalidOperationException($"attempt {++attempts}"));
        string Try() { try { return lazy.Value.ToString(); } catch (InvalidOperationException e) { return e.Message; } }
        return (Try(), Try());
    }
    #endregion

    #region initializer
    // LazyInitializer: lazy initialization of a field without allocating a Lazy<T> object.
    private static Dictionary<string, int>? s_table;
    private static object? s_tableLock;
    private static bool s_tableReady;

    public static int TableSize() =>
        LazyInitializer.EnsureInitialized<Dictionary<string, int>>(ref s_table, ref s_tableReady, ref s_tableLock,
            () => new Dictionary<string, int> { ["a"] = 1, ["b"] = 2 }).Count;
    #endregion
}
