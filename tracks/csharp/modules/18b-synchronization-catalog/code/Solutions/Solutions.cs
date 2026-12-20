// Solutions to the exercises.
// Module: csharp/18b-synchronization-catalog (exercises)
// Tests: dotnet test --filter "FullyQualifiedName~Solution"
namespace Solutions;

#region once
// Exercise 1: run an action exactly once, whichever thread comes first. No lock: one CAS on an int.
public sealed class OnceGuard
{
    private int _done; // 0 = not yet, 1 = taken

    public bool TryRun(Action action)
    {
        if (Interlocked.CompareExchange(ref _done, 1, 0) != 0) return false;
        action();
        return true;
    }
}
#endregion

#region ping-pong
// Exercise 2: two threads take turns. Each AutoResetEvent lets exactly one step of the other thread through.
public static class PingPong
{
    public static IReadOnlyList<string> Play(int rounds)
    {
        var log = new List<string>();
        using var pingTurn = new AutoResetEvent(true);
        using var pongTurn = new AutoResetEvent(false);

        void Player(string word, AutoResetEvent mine, AutoResetEvent theirs)
        {
            for (var i = 0; i < rounds; i++)
            {
                mine.WaitOne();
                log.Add(word); // only one thread is here at a time: the events hand over the turn
                theirs.Set();
            }
        }

        var ping = new Thread(() => Player("ping", pingTurn, pongTurn));
        var pong = new Thread(() => Player("pong", pongTurn, pingTurn));
        ping.Start();
        pong.Start();
        ping.Join();
        pong.Join();
        return log;
    }
}
#endregion

#region async-event
// Exercise 3: an async manual-reset event. Set completes the current task; Reset swaps in a new one.
public sealed class AsyncManualResetEvent
{
    private volatile TaskCompletionSource _tcs = New();

    private static TaskCompletionSource New() => new(TaskCreationOptions.RunContinuationsAsynchronously);

    public bool IsSet => _tcs.Task.IsCompleted;

    public Task WaitAsync(CancellationToken cancellationToken = default) =>
        _tcs.Task.WaitAsync(cancellationToken);

    public void Set() => _tcs.TrySetResult();

    public void Reset()
    {
        while (true)
        {
            var current = _tcs;
            if (!current.Task.IsCompleted) return; // already reset
            // Replace only the completed source we saw: a concurrent Reset must not create two.
            if (Interlocked.CompareExchange(ref _tcs, New(), current) == current) return;
        }
    }
}
#endregion

#region transfer
// Exercise 4: transfers between accounts without deadlock. Locks are always taken in the same order (by Id).
public sealed class BankAccount(int id, decimal balance)
{
    internal readonly Lock Gate = new();
    public int Id { get; } = id;
    public decimal Balance { get; internal set; } = balance;
}

public static class Bank
{
    public static bool Transfer(BankAccount from, BankAccount to, decimal amount)
    {
        if (from == to) return true;
        var (first, second) = from.Id < to.Id ? (from, to) : (to, from);
        lock (first.Gate)
        lock (second.Gate)
        {
            if (from.Balance < amount) return false;
            from.Balance -= amount;
            to.Balance += amount;
            return true;
        }
    }
}
#endregion

#region atomic-ref
// Exercise 5: a lock-free holder of an immutable value. Update retries the function until its CAS wins,
// so the function must be pure: it may run several times.
public sealed class AtomicRef<T>(T initial) where T : class
{
    private T _value = initial;

    public T Value => Volatile.Read(ref _value);

    public T Update(Func<T, T> change)
    {
        var current = Volatile.Read(ref _value);
        while (true)
        {
            var next = change(current);
            var seen = Interlocked.CompareExchange(ref _value, next, current);
            if (ReferenceEquals(seen, current)) return next;
            current = seen;
        }
    }
}
#endregion

#region async-barrier
// Exercise 6: an async barrier. The last participant of a phase completes the phase's task and starts a new one.
public sealed class AsyncBarrier
{
    private readonly int _participants;
    private readonly Lock _lock = new();
    private int _remaining;
    private TaskCompletionSource _phase = new(TaskCreationOptions.RunContinuationsAsynchronously);

    public AsyncBarrier(int participants)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(participants, 1);
        _participants = _remaining = participants;
    }

    public Task SignalAndWaitAsync()
    {
        TaskCompletionSource phase;
        lock (_lock)
        {
            phase = _phase;
            if (--_remaining > 0) return phase.Task;
            _remaining = _participants;
            _phase = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        }
        phase.SetResult(); // outside the lock: continuations never run under it
        return Task.CompletedTask;
    }
}
#endregion
