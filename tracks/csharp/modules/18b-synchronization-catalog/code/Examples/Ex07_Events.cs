// Example: signalling — ManualResetEventSlim, AutoResetEvent, CountdownEvent, Barrier.
// Module: csharp/18b-synchronization-catalog (basics, advanced)
// Tests: dotnet test --filter "FullyQualifiedName~Events"
namespace Examples;

public static class Events
{
    #region manual
    // ManualResetEventSlim is a gate: once set, it lets everyone through until Reset.
    public static int StartTogether(int workers)
    {
        using var start = new ManualResetEventSlim(false);
        var passed = 0;
        var threads = Enumerable.Range(0, workers).Select(_ => new Thread(() =>
        {
            start.Wait();
            Interlocked.Increment(ref passed);
        })).ToList();
        threads.ForEach(t => t.Start());
        start.Set(); // releases all waiters at once
        threads.ForEach(t => t.Join());
        return passed;
    }
    #endregion

    #region auto
    // AutoResetEvent lets exactly one waiter through per Set, then closes itself.
    // It does not count: two Sets with no waiter leave a single signal.
    public static (bool First, bool Second) AutoDoesNotCount()
    {
        using var signal = new AutoResetEvent(false);
        signal.Set();
        signal.Set();
        return (signal.WaitOne(0), signal.WaitOne(0));
    }
    #endregion

    #region countdown
    // CountdownEvent: wait until N workers have reported.
    public static int[] FanOut(int workers)
    {
        var results = new int[workers];
        using var done = new CountdownEvent(workers);
        for (var i = 0; i < workers; i++)
        {
            var index = i;
            ThreadPool.QueueUserWorkItem(_ =>
            {
                results[index] = index * index;
                done.Signal();
            });
        }
        done.Wait();
        return results;
    }
    #endregion

    #region barrier
    // Barrier: N participants meet after each phase; the post-phase action runs once per phase.
    public static IReadOnlyList<string> Phases(int participants, int phases)
    {
        var log = new List<string>();
        using var barrier = new Barrier(participants, b => log.Add($"phase {b.CurrentPhaseNumber} done"));
        var threads = Enumerable.Range(0, participants).Select(_ => new Thread(() =>
        {
            for (var p = 0; p < phases; p++) barrier.SignalAndWait(); // work for phase p, then wait for the others
        })).ToList();
        threads.ForEach(t => t.Start());
        threads.ForEach(t => t.Join());
        return log;
    }
    #endregion
}
