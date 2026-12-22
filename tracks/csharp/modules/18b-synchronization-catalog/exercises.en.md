---
title: "Exercises: .NET synchronization catalog"
lang: en
track: csharp
kind: module
doc: exercises
slug: 18b-synchronization-catalog
part: 3
tags: [synchronization, interlocked, compare-and-swap, auto-reset-event, task-completion-source, deadlock, barrier]
versions: ".NET 11, C# 15"
status: verified
updated: 2026-12-22
---

# Exercises: .NET synchronization catalog

🌐 [Русский](exercises.ru.md) · **English**

> Solutions and tests: [Solutions.cs](code/Solutions/Solutions.cs), `dotnet test --filter "FullyQualifiedName~Solution"`.

## 1. 🟢 Run once

**Task:** a class `OnceGuard` with a method `bool TryRun(Action action)`: of all threads that call `TryRun` at the same time, exactly one runs the action and gets `true`, the others get `false` immediately. Without `lock`.

<details><summary>Hint</summary>

One `int` field and `Interlocked.CompareExchange(ref field, 1, 0)`: it returns `0` only to the one that first changed `0` to `1`.

</details>

<details><summary>Solution</summary>

```csharp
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
```

The test: 64 parallel calls — the action ran once, one call got `true`. Unlike `Lazy<T>`, the losers do not wait for the winner to finish.

</details>

## 2. 🟢 Ping-pong

**Task:** two threads take turns adding `"ping"` and `"pong"` to a list, `rounds` times each. The result for `rounds = 3`: `ping, pong, ping, pong, ping, pong`.

<details><summary>Hint</summary>

Two `AutoResetEvent`s: "ping's turn" (initially set) and "pong's turn". Each thread waits for its own, makes a move and sets the other one.

</details>

<details><summary>Solution</summary>

```csharp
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
```

`AutoResetEvent` closes by itself after letting one waiter through, so a thread cannot make two moves in a row. A plain `List<T>` is safe here: the events hand over the turn and give visibility of the writes at the same time.

</details>

## 3. 🟡 An async event

**Task:** `AsyncManualResetEvent` with the methods `Set`, `Reset`, `WaitAsync(CancellationToken)` and the property `IsSet` — like `ManualResetEventSlim`, but waiting does not block a thread.

<details><summary>Hint</summary>

Keep a `TaskCompletionSource` (with `RunContinuationsAsynchronously`). `Set` completes the task, `WaitAsync` returns it (`Task.WaitAsync(token)` adds cancellation), `Reset` replaces a completed source with a new one through `Interlocked.CompareExchange`.

</details>

<details><summary>Solution</summary>

```csharp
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
```

`CompareExchange` in `Reset` keeps two concurrent `Reset`s from creating two sources: waiters on the first one would never wake up.

</details>

## 4. 🟡 A transfer without deadlock

**Task:** `Bank.Transfer(from, to, amount)` moves money between `BankAccount`s under the locks of both accounts. Two threads simultaneously transfer 20,000 times A → B and B → A; the program must not hang, and the total on the accounts must be preserved. If there is not enough money — `false`.

<details><summary>Hint</summary>

If thread 1 took A and waits for B, while thread 2 took B and waits for A, — a deadlock. Always take the locks in one order — by `Id`, not "the sender first".

</details>

<details><summary>Solution</summary>

```csharp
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
```

The acquisition order does not depend on the transfer direction, so a wait cycle is impossible. The test finishes in a fraction of a second; with the order "from first, then to" the same experiment did not finish within 10 seconds in three runs out of three.

</details>

## 5. 🔴 An atomic reference

**Task:** `AtomicRef<T>` holds a reference to an immutable object and offers `T Update(Func<T, T> change)`: it atomically replaces the value with the function's result and returns the new one. Without locks. The check: 1000 parallel `Update(list => list.Add(i))` calls over an `ImmutableList<int>` give a list of 1000 items.

<details><summary>Hint</summary>

A CAS loop: read the current value, compute the new one, `Interlocked.CompareExchange(ref _value, next, current)`; if another reference came back, retry with it.

</details>

<details><summary>Solution</summary>

```csharp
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
```

The function may run several times if another thread wrote first, so it must be pure. `ImmutableInterlocked.Update` works this way ([06a](../06a-collections-catalog/advanced.en.md)).

</details>

## 6. 🔴 An async barrier

**Task:** `AsyncBarrier(participants)` with a method `Task SignalAndWaitAsync()`: the task completes when all participants of the current phase have called the method; then the next phase begins. No participant may move to phase `p + 1` while someone is still in phase `p`.

<details><summary>Hint</summary>

Under a lock: a counter of remaining participants and the `TaskCompletionSource` of the current phase. The last one to arrive resets the counter, creates a source for the new phase and completes the old one — already **outside** the lock.

</details>

<details><summary>Solution</summary>

```csharp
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
```

`SetResult` outside the `lock` and `RunContinuationsAsynchronously` guarantee that participants' continuations do not run under the barrier's lock. The test: 3 participants, 4 phases, the gap between participants is at most one phase.

</details>
