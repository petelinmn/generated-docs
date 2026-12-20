// Example: SemaphoreSlim for async throttling and Semaphore across processes.
// Module: csharp/18b-synchronization-catalog (basics, advanced)
// Tests: dotnet test --filter "FullyQualifiedName~Semaphores"
namespace Examples;

public static class Semaphores
{
    #region throttle
    // At most `limit` operations run at once; returns the peak concurrency actually observed.
    public static async Task<int> PeakConcurrency(int jobs, int limit)
    {
        using var semaphore = new SemaphoreSlim(limit, limit);
        int running = 0, peak = 0;

        async Task Job()
        {
            await semaphore.WaitAsync(); // before try: if the wait throws, there is nothing to release
            try
            {
                var now = Interlocked.Increment(ref running);
                Atomics.AtomicMax(ref peak, now);
                await Task.Delay(10);
                Interlocked.Decrement(ref running);
            }
            finally
            {
                semaphore.Release();
            }
        }

        await Task.WhenAll(Enumerable.Range(0, jobs).Select(_ => Job()));
        return peak;
    }
    #endregion

    #region async-mutex
    // SemaphoreSlim(1, 1) is the standard async mutex: lock cannot contain await.
    private static readonly SemaphoreSlim s_fileGate = new(1, 1);

    public static async Task AppendAsync(List<string> log, string line)
    {
        await s_fileGate.WaitAsync();
        try
        {
            await Task.Yield(); // simulated I/O while the "lock" is held
            log.Add(line);
        }
        finally
        {
            s_fileGate.Release();
        }
    }
    #endregion

    #region named
    // A named Semaphore is a kernel object: other processes on the machine see the same counter.
    // Named sync objects are supported on Windows; on Unix only Mutex has a named form.
    public static (bool First, bool Second, bool Third) NamedSlots(string name)
    {
        using var a = new Semaphore(2, 2, name);
        using var b = new Semaphore(2, 2, name); // opens the existing object
        var first = a.WaitOne(0);
        var second = b.WaitOne(0);
        var third = a.WaitOne(0);                // both slots are taken
        if (first) a.Release();
        if (second) b.Release();
        return (first, second, third);
    }
    #endregion
}
