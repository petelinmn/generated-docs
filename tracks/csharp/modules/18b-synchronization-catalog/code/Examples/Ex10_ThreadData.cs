// Example: per-thread and per-flow data — ThreadLocal, [ThreadStatic], AsyncLocal.
// Module: csharp/18b-synchronization-catalog (advanced, expert)
// Tests: dotnet test --filter "FullyQualifiedName~ThreadData"
namespace Examples;

public static class ThreadData
{
    #region thread-local
    // Each thread counts into its own slot without locks; Values combines them at the end.
    public static (int Total, int Slots) LocalCounters(int threads, int perThread)
    {
        using var local = new ThreadLocal<int>(() => 0, trackAllValues: true);
        var workers = Enumerable.Range(0, threads).Select(_ => new Thread(() =>
        {
            for (var i = 0; i < perThread; i++) local.Value++;
        })).ToList();
        workers.ForEach(t => t.Start());
        workers.ForEach(t => t.Join());
        return (local.Values.Sum(), local.Values.Count);
    }
    #endregion

    #region thread-static
    // The initializer of a [ThreadStatic] field runs once, on the thread that triggers the static constructor.
    // Every other thread sees default(T).
    private static class PerThread
    {
        [ThreadStatic] public static int Value = 42;
        static PerThread() { } // an explicit static constructor: initialization happens exactly at first access
    }

    public static (int ThisThread, int OtherThread) ThreadStaticInitializer()
    {
        var mine = PerThread.Value;
        var other = -1;
        var thread = new Thread(() => other = PerThread.Value);
        thread.Start();
        thread.Join();
        return (mine, other);
    }
    #endregion

    #region async-local
    // AsyncLocal flows into awaited calls, but a change made inside them does not flow back.
    private static readonly AsyncLocal<string?> s_requestId = new();

    public static async Task<(string? Inside, string? After)> FlowDown()
    {
        s_requestId.Value = "outer";
        var inside = await Inner();
        return (inside, s_requestId.Value);

        static async Task<string?> Inner()
        {
            await Task.Yield();
            var seen = s_requestId.Value;  // "outer": inherited
            s_requestId.Value = "inner";   // visible only here and below
            return seen;
        }
    }
    #endregion
}
