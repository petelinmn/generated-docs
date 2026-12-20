// Example: timers — PeriodicTimer, ITimer from TimeProvider, Task.Delay with TimeProvider, System.Timers.Timer.
// Module: csharp/10a-async-catalog (basics, advanced, expert)
// Tests: dotnet test --filter "FullyQualifiedName~Timers"
namespace Examples;

public static class Timers
{
    #region periodic
    // One tick at a time: a slow body never runs concurrently with itself.
    public static async Task<int> PollUntil(Func<bool> done, TimeSpan period, TimeProvider time, CancellationToken ct = default)
    {
        using var timer = new PeriodicTimer(period, time);
        int ticks = 0;
        while (await timer.WaitForNextTickAsync(ct))
        {
            ticks++;
            if (done()) break;
        }
        return ticks;
    }
    #endregion

    #region itimer
    // TimeProvider.CreateTimer: the testable version of System.Threading.Timer.
    public sealed class Heartbeat : IDisposable
    {
        private readonly ITimer _timer;
        private int _beats;

        public Heartbeat(TimeProvider time, TimeSpan period) =>
            _timer = time.CreateTimer(_ => Interlocked.Increment(ref _beats), null, period, period);

        public int Beats => Volatile.Read(ref _beats);

        public void Pause() => _timer.Change(Timeout.InfiniteTimeSpan, Timeout.InfiniteTimeSpan);

        public void Dispose() => _timer.Dispose();
    }
    #endregion

    #region delay
    // Task.Delay and CancellationTokenSource accept a TimeProvider since .NET 8.
    public static async Task<DateTimeOffset> RemindAt(TimeProvider time, TimeSpan after)
    {
        await Task.Delay(after, time);
        return time.GetUtcNow();
    }
    #endregion

    #region system-timers
    // System.Timers.Timer: an event-based wrapper; AutoReset=false fires once.
    public static async Task<int> SystemTimersOnce()
    {
        int fired = 0;
        var done = new TaskCompletionSource();
        using var timer = new System.Timers.Timer(TimeSpan.FromMilliseconds(20)) { AutoReset = false };
        timer.Elapsed += (_, _) => { Interlocked.Increment(ref fired); done.TrySetResult(); };
        timer.Start();
        await done.Task.WaitAsync(TimeSpan.FromSeconds(5));
        await Task.Delay(100);                 // would a second tick come? With AutoReset=false, no
        return fired;
    }
    #endregion
}
