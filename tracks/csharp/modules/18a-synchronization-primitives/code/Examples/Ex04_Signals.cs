// Example: signals - an async gate, a countdown and a barrier.
// Module: csharp/18a-synchronization-primitives (advanced)
// Tests: dotnet test --filter "FullyQualifiedName~Signal"
namespace Examples;

#region asyncgate
// The asynchronous counterpart of ManualResetEventSlim.
public sealed class AsyncManualResetEvent
{
    private volatile TaskCompletionSource _source = Create();

    // Without this option Set() could run the waiting code on the setting thread.
    private static TaskCompletionSource Create() => new(TaskCreationOptions.RunContinuationsAsynchronously);

    public Task WaitAsync(CancellationToken token = default) => _source.Task.WaitAsync(token);

    public void Set() => _source.TrySetResult();

    public void Reset()
    {
        var current = _source;
        if (current.Task.IsCompleted)
            Interlocked.CompareExchange(ref _source, Create(), current);
    }
}
#endregion

public static class Signals
{
    #region countdown
    // Wait until a known number of operations has reported completion.
    public static int Countdown(int workers)
    {
        using var done = new CountdownEvent(workers);
        var completed = 0;
        for (var i = 0; i < workers; i++)
        {
            new Thread(() =>
            {
                Interlocked.Increment(ref completed);
                done.Signal();
            }).Start();
        }
        done.Wait();
        return completed;
    }
    #endregion

    #region barrier
    // No participant starts the next phase until all have finished the current one.
    public static List<string> Phases(int participants, int phases)
    {
        var log = new List<string>();
        using var barrier = new Barrier(participants, b => log.Add($"phase {b.CurrentPhaseNumber} done"));
        var threads = Enumerable.Range(0, participants).Select(_ => new Thread(() =>
        {
            for (var phase = 0; phase < phases; phase++)
                barrier.SignalAndWait();
        })).ToList();
        threads.ForEach(t => t.Start());
        threads.ForEach(t => t.Join());
        return log;
    }
    #endregion
}
