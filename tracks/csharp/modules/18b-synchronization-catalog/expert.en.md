---
title: ".NET synchronization catalog: expert"
lang: en
track: csharp
kind: module
doc: expert
slug: 18b-synchronization-catalog
part: 3
tags: [synchronization, lock, monitor, memory-model, interlocked, spin-lock, semaphore, mutex, reader-writer-lock, barrier, thread-local, async-local]
versions: ".NET 11, C# 15"
status: verified
updated: 2026-12-22
---

# .NET synchronization catalog: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [advanced level](advanced.en.md). This level covers how each mechanism works inside, what it costs, a full reference, gotchas with real output and interview questions.

> Private fields (`_owningThreadId`, `m_waitHandle` and so on) are implementation details of .NET 11. They are read by reflection in [Ex12_Internals.cs](code/Examples/Ex12_Internals.cs) and checked by the `SyncInternalsTests` tests; another runtime version may differ.

## Under the hood

### Two levels: user space and the kernel

Each mechanism first tries to do without the operating system: an atomic processor instruction, then a short busy wait (spinning). Only if the resource has not been freed does the thread **block** — it sleeps on a kernel object and does not burn the processor. Waking a thread is a context switch: a few microseconds.

```mermaid
flowchart LR
    A[Acquire] --> B{Free?<br/>one atomic operation}
    B -- yes --> C[Entered: ~25 ns]
    B -- no --> D[Short wait<br/>SpinWait]
    D --> E{Freed?}
    E -- yes --> C
    E -- no --> F[Sleep on a kernel object<br/>microseconds]
    F --> C
```

The *Slim* mechanisms, `Lock` and `Monitor` go all along this path. `Mutex`, `Semaphore`, `AutoResetEvent` and `ManualResetEvent` are kernel objects from the start: every operation is a system call even without contention.

### `Monitor` and the object header

`lock (object)` keeps the lock state in the object itself. The header of every CoreCLR object has a word that can hold a **thin lock**: the owner thread number and a recursion counter. If contention appears, `Monitor.Wait` is called or the word is already taken by a hash code, the lock is "inflated" to a **sync block** — a separate structure in an internal runtime table with a queue of waiters.

The format was checked by an experiment: a program read the 32-bit header word right before the object's MethodTable pointer (x64, .NET 11, managed thread id `2`):

```text
fresh:            0x00000000
lock:             0x00000002   thin lock: thread id in the low 16 bits
nested lock:      0x00010002   recursion counter starts at bit 16
after unlock:     0x00000000
GetHashCode():    0x0E1B46D2   bits 26 and 27 set, the hash 0x21B46D2 in the low 26 bits
lock after hash:  0x08000001   bit 27 only: the low bits are now a sync block index (1)
after contention: 0x08000002   a waiting thread inflated another object to sync block 2
```

The hash code survives inflation: after the `lock` `GetHashCode()` returned the same value — it moved into the sync block. The bit layout matches the constants in the runtime source (`syncblk.h`).

### `System.Threading.Lock`

It appeared in .NET 9. It is a separate object with the fields `_owningThreadId`, `_state`, `_recursionCount`, `_spinCount`, `_waiterStartTimeMs`, `_waitEventOrCondition`. The implementation is entirely in C#, without the object header and the sync block table, so acquiring it is faster: 27 ns against 31 ns for `lock (object)` in our measurement.

```csharp
    // System.Threading.Lock keeps the owner's managed thread id and a recursion count.
    // CS9216 fires on any conversion of a Lock to object, not only inside lock(...): here it is intended.
#pragma warning disable CS9216
    public static (int Owner, uint Recursion) LockState()
    {
        var gate = new Lock();
        using (gate.EnterScope())
        using (gate.EnterScope())
            return ((int)Field(gate, "_owningThreadId")!, (uint)Field(gate, "_recursionCount")!);
    }
#pragma warning restore CS9216
```

Inside two nested `EnterScope` calls `_owningThreadId` equals `Environment.CurrentManagedThreadId`, and `_recursionCount` is `1`: the first entry does not count as a recursive one. The number of spin iterations adapts to the load (the static fields `s_maxSpinCount`, `s_minSpinCountForAdaptiveSpin`).

The compiler recognizes the type: `lock (x)`, where `x` is a `Lock`, becomes `using (x.EnterScope())`. If a `Lock` is converted to `object` or an interface, `lock` on it is `Monitor` again, and the compiler warns with CS9216. The warning fires on **any** such conversion, for example when a `Lock` is passed to a parameter of type `object`.

### Atomic operations and the memory model

`Interlocked` compiles to one processor instruction: on x64 with the `lock` prefix (`lock xadd`, `lock cmpxchg`), on ARM64 LSE atomic instructions or an `ldaxr`/`stlxr` pair. Each such operation is a **full memory barrier**: no reads or writes move across it.

The .NET memory model allows the compiler and the processor to reorder ordinary reads and writes as long as the result for one thread does not change. `Volatile.Read` is a read with acquire semantics (later operations do not move before it), `Volatile.Write` is a write with release semantics (earlier ones do not move after it). On x64 ordinary loads and stores are already almost ordered this way, so `Volatile` costs almost nothing there; on ARM64 they are separate `ldar`/`stlr` instructions. That is why code without barriers that "works on my machine" may break on an ARM server.

`Interlocked.MemoryBarrier()` is a full barrier with no operation; `Interlocked.MemoryBarrierProcessWide()` makes all processors execute a barrier (expensive, for asymmetric synchronization schemes).

### `SpinLock` and `SpinWait`

`SpinLock` is a struct with a single field `int _owner`. Without owner tracking it holds a counter, with tracking (`enableThreadOwnerTracking: true`) it holds the thread number, so only in the second mode is a recursive entry detected (`LockRecursionException`), while in the first the thread simply hangs on itself.

`SpinWait` is an iteration counter: the first iterations spin `Thread.SpinWait` with a growing number of pauses, then it starts yielding the processor (`Thread.Yield`, `Thread.Sleep(0)`, `Thread.Sleep(1)`). The boundary is `SpinWait.SpinCountForSpinBeforeWait = 35`: after that many iterations the high-level primitives move to blocking.

### `SemaphoreSlim`

| Field | Purpose |
|---|---|
| `m_currentCount`, `m_maxCount` | the permit counter and the maximum |
| `m_lockObjAndDisposed` | the object for `Monitor`: the counter changes under it, synchronous `Wait`s sleep on it |
| `m_waitCount`, `m_countOfWaitersPulsedToWake` | synchronous waiters |
| `m_asyncHead`, `m_asyncTail` | a doubly linked list of async waiters: each `TaskNode` node derives from `Task<bool>`, and `WaitAsync` returns it |
| `m_waitHandle` | a `ManualResetEvent`, created only when `AvailableWaitHandle` is accessed |

```csharp
// SemaphoreSlim and ManualResetEventSlim create a kernel event only when someone asks for a WaitHandle.
public static (bool Before, bool After) SemaphoreWaitHandleIsLazy()
{
    using var semaphore = new SemaphoreSlim(1);
    var before = Field(semaphore, "m_waitHandle") is not null;
    _ = semaphore.AvailableWaitHandle;
    return (before, Field(semaphore, "m_waitHandle") is not null);
}

public static (bool Before, bool After) EventWaitHandleIsLazy()
{
    using var gate = new ManualResetEventSlim();
    var before = Field(gate, "m_eventObj") is not null;
    _ = gate.WaitHandle;
    return (before, Field(gate, "m_eventObj") is not null);
}
```

`SemaphoreWaitHandleIsLazy()` returns `(False, True)`: the kernel object appeared only after `AvailableWaitHandle` was accessed. Async waiters are released from the head of the list, synchronous ones through `Monitor`; there is no common order between them.

### `ManualResetEventSlim`, `CountdownEvent`, `Barrier`

`ManualResetEventSlim` keeps the "set" flag, the number of waiters and the spin count in one `int m_combinedState`: the value `18350080` is `35 << 19`. `Wait` first spins `SpinCount` iterations (35 on a multi-core machine, 1 on a single core), then blocks on the internal `m_lock` object — in .NET 11 it is a `Lock`. The kernel object `m_eventObj` is created only if someone requested the `WaitHandle` (`EventWaitHandleIsLazy()` → `(False, True)`).

The higher-level primitives are built from it:

```csharp
// Higher-level primitives are built from lower-level ones.
public static IReadOnlyList<string> BuildingBlocks() =>
[
    $"ManualResetEventSlim.m_lock: {typeof(ManualResetEventSlim).GetField("m_lock", Private)!.FieldType.Name}",
    $"CountdownEvent._event: {typeof(CountdownEvent).GetField("_event", Private)!.FieldType.Name}",
    $"Barrier._oddEvent: {typeof(Barrier).GetField("_oddEvent", Private)!.FieldType.Name}",
    $"SpinLock._owner: {typeof(SpinLock).GetField("_owner", Private)!.FieldType.Name}",
    $"Mutex handle: {typeof(WaitHandle).GetField("_waitHandle", Private)!.FieldType.Name}",
];
```

- `CountdownEvent` — the counter `_currentCount` and a `ManualResetEventSlim _event`, which is set when the counter reaches zero.
- `Barrier` — a participant counter (total and arrived) packed into one `int`, a phase number `long _currentPhase` and **two** events `_oddEvent` and `_evenEvent` that alternate by phase parity. While late participants leave the wait of phase n on one event, the other one is already reset for phase n + 1.

### `ReaderWriterLockSlim`

The reader and writer counters (`_owners`, `_numWriteWaiters`, `_numReadWaiters` and others) are protected by the internal spin lock `_spinLock`. The kernel events for waiting (`_writeEvent`, `_readEvent`, `_upgradeEvent`, `_waitUpgradeEvent`) are created when first needed. Each thread keeps in the `[ThreadStatic]` field `t_rwc` a list of `ReaderWriterCount` — how many times it holds each lock instance. That is why the lock is thread-affine, detects recursion and does not work across `await`.

### Kernel objects

`Mutex`, `Semaphore`, `EventWaitHandle` (the base of `AutoResetEvent` and `ManualResetEvent`) derive from `WaitHandle` and keep only `SafeWaitHandle _waitHandle` — an OS object handle. On Windows these are kernel objects: every operation is a system call (about 600 ns in our measurement), but `WaitHandle.WaitAny` and `WaitAll` wait for several at once (up to 64 handles), and a named object is visible to other processes.

Linux has no such kernel objects, and the runtime implements them itself. A named `Mutex` is a file in shared memory: while one process held `learn-18b-x`, the file `/run/user/1000/.dotnet/shm/session1036/learn-18b-x` (that is, `$XDG_RUNTIME_DIR/.dotnet/shm/session<session id>/<name>`) was mapped into its memory. A second process got `WaitOne(0) == False` and, after the first released the mutex, `WaitOne(5000) == True` (verified on Ubuntu 24.04 in WSL, .NET 11). Because the directory belongs to the user, such a mutex is visible only to that user's processes by default.

### `TaskCompletionSource`, `CancellationTokenSource`, thread data

- `TaskCompletionSource` is a wrapper over one field `Task _task`: `SetResult` completes the task and runs its continuations.
- `CancellationTokenSource` has the state `_state`; the callback list `_registrations`, the timer `_timer` and the kernel object `_kernelEvent` are created only on demand.
- `ThreadLocal<T>` is a slot number (`_idComplement`) in an array that each thread keeps in a `[ThreadStatic]` field; with `trackAllValues: true` the slots are also linked into a list (`_linkedSlot`) for `Values`.
- `AsyncLocal<T>` is a key in an immutable dictionary inside `ExecutionContext`. A write creates a new dictionary (copy-on-write) in the current context; the calling method holds a reference to the old context and does not see the change.
- `Lazy<T>` has `_state` (the mode and a stored exception), `_factory` and `_value`; after a successful computation the factory is cleared.

### Cost

An "acquire and release" pair without contention, 2,000,000 repetitions (kernel objects — 200,000), Release build, .NET 11, 20 logical processors, the best of two runs:

| Mechanism | ns |
|---|---|
| `Interlocked.Increment` | 7.2 |
| `ReaderWriterLockSlim`, read / write | 25.2 / 25.0 |
| `lock` with `Lock` | 26.8 |
| `SpinLock` | 27.0 |
| `ManualResetEventSlim.Set` + `Reset` | 26.9 |
| `lock (object)` | 31.2 |
| `SemaphoreSlim.Wait` / `WaitAsync` | 57.7 / 58.8 |
| `AutoResetEvent.Set` + `WaitOne` | 576 |
| `Semaphore` | 596 |
| `Mutex` | 656 |

With contention the picture is different: 4 threads making 500,000 operations each took 47 ms with `Interlocked`, 294 ms with `SemaphoreSlim` and 483 ms with `lock` on a `Lock`. Under contention the cost is set by waiting and by moving the cache line between cores, not by the primitive itself; the result depends heavily on the machine and the section length. For your own decisions measure with BenchmarkDotNet ([module 19](../19-performance/overview.en.md)).

## Reference

### All mechanisms

| Type | Namespace | Since | Level | Main operations |
|---|---|---|---|---|
| `lock`, `Monitor` | `System.Threading` | .NET Framework 1.1 | user → kernel | `Enter`, `TryEnter`, `Exit`, `Wait`, `Pulse`, `PulseAll`, `IsEntered` |
| `Lock` | same | .NET 9 | user → kernel | `Enter`, `TryEnter`, `EnterScope`, `Exit`, `IsHeldByCurrentThread` |
| `Interlocked` | same | 1.1; `And`/`Or` — .NET 5 | processor | `Increment`, `Decrement`, `Add`, `Exchange`, `CompareExchange`, `And`, `Or`, `Read`, `MemoryBarrier` |
| `Volatile` | same | 4.5 | processor | `Read`, `Write` |
| `SpinLock`, `SpinWait` | same | 4.0 | user | `Enter`, `TryEnter`, `Exit`; `SpinOnce`, `SpinUntil` |
| `SemaphoreSlim` | same | 4.0 | user → kernel | `Wait`, `WaitAsync`, `Release`, `CurrentCount` |
| `ReaderWriterLockSlim` | same | 3.5 | user → kernel | `Enter/TryEnter/Exit` + `ReadLock`, `UpgradeableReadLock`, `WriteLock` |
| `ManualResetEventSlim` | same | 4.0 | user → kernel | `Set`, `Reset`, `Wait`, `IsSet` |
| `CountdownEvent` | same | 4.0 | user → kernel | `Signal`, `AddCount`, `TryAddCount`, `Wait`, `Reset` |
| `Barrier` | same | 4.0 | user → kernel | `SignalAndWait`, `AddParticipant`, `RemoveParticipant`, `CurrentPhaseNumber` |
| `Mutex` | same | 1.1 | kernel | `WaitOne`, `ReleaseMutex`, `OpenExisting`, `TryOpenExisting` |
| `Semaphore` | same | 2.0 | kernel | `WaitOne`, `Release` |
| `AutoResetEvent`, `ManualResetEvent`, `EventWaitHandle` | same | 1.1 / 2.0 | kernel | `Set`, `Reset`, `WaitOne` |
| `WaitHandle` | same | 1.1 | kernel | `WaitAny`, `WaitAll`, `SignalAndWait` |
| `Lazy<T>`, `LazyInitializer` | `System`, `System.Threading` | 4.0 | — | `Value`, `IsValueCreated`; `EnsureInitialized` |
| `ThreadLocal<T>` | `System.Threading` | 4.0 | — | `Value`, `Values`, `IsValueCreated` |
| `AsyncLocal<T>` | same | 4.6 | — | `Value`, a change handler |
| `TaskCompletionSource`, `TaskCompletionSource<T>` | `System.Threading.Tasks` | 4.0; non-generic — .NET 5 | — | `SetResult`, `TrySetResult`, `SetException`, `SetCanceled` |
| `CancellationTokenSource` | `System.Threading` | 4.0; `CancelAsync` — .NET 8 | — | `Cancel`, `CancelAfter`, `CreateLinkedTokenSource` |
| `ConcurrentExclusiveSchedulerPair` | `System.Threading.Tasks` | 4.5 | — | `ConcurrentScheduler`, `ExclusiveScheduler`, `Complete` |
| `Channel<T>` | `System.Threading.Channels` | .NET Core 3.0 | — | `CreateBounded`, `CreateUnbounded`, `Writer`, `Reader` |
| `RateLimiter` | `System.Threading.RateLimiting` | .NET 7 | — | see [module 18a](../18a-synchronization-primitives/expert.en.md) |
| `ReaderWriterLock` | `System.Threading` | 1.1, obsolete | kernel | use `ReaderWriterLockSlim` |

### Exceptions for misuse

| Action | Exception and message |
|---|---|
| `Monitor.Wait` outside `lock` | `SynchronizationLockException`: Object synchronization method was called from an unsynchronized block of code. |
| `Monitor.Exit`, `Lock.Exit`, `SpinLock.Exit` by a non-owner | `SynchronizationLockException`: The calling thread does not hold the lock. |
| `SemaphoreSlim.Release` beyond the maximum | `SemaphoreFullException`: Adding the specified count to the semaphore would cause it to exceed its maximum count. |
| a recursive `ReaderWriterLockSlim` read | `LockRecursionException`: Recursive read lock acquisitions not allowed in this mode. |
| a write while holding a read | `LockRecursionException`: Write lock may not be acquired with read lock held. … |
| a repeated `SpinLock.Enter` with tracking | `LockRecursionException`: The calling thread already holds the lock. |
| `ReleaseMutex` by a non-owner | `ApplicationException`: Object synchronization method was called from an unsynchronized block of code. |
| waiting on an abandoned mutex | `AbandonedMutexException`: The wait completed due to an abandoned mutex. |
| `CountdownEvent.Signal` at zero | `InvalidOperationException`: Invalid attempt made to decrement the event's count below zero. |
| an exception in the `Barrier` action | `BarrierPostPhaseException`: The postPhaseAction failed with an exception. |

### Compiler errors

| Code | When |
|---|---|
| CS1996 | `await` inside `lock` — both on `object` and on `Lock` |
| CS0185 | `lock` on a value type (`int`, a struct) |
| CS0206 | `Interlocked.Increment(ref obj.Property)`: a property cannot be passed by `ref` |
| CS9216 (warning) | a `Lock` converted to `object` or an interface: `lock` will use `Monitor` |

### Waiting with a timeout and cancellation

- A timeout is an `int` of milliseconds or a `TimeSpan`; infinity is `Timeout.Infinite` (`-1`) or `Timeout.InfiniteTimeSpan`. Methods with a timeout return `bool`: `false` means "did not get it in time".
- A `CancellationToken` is accepted by all *Slim* primitives, `CountdownEvent.Wait`, `Barrier.SignalAndWait`, `SemaphoreSlim.WaitAsync`; on cancellation — `OperationCanceledException`. Kernel objects do not take a token: use `WaitHandle.WaitAny([handle, token.WaitHandle])`.
- Any `Task` can be awaited with cancellation and a timeout: `task.WaitAsync(timeout, token)` (.NET 6).

## Gotchas

### `SpinLock` in a `readonly` field

```csharp
static readonly SpinLock s_broken = new(enableThreadOwnerTracking: true);
var taken = false;
s_broken.Enter(ref taken);   // taken = true, but on a copy
s_broken.Exit();             // SynchronizationLockException
```

`SynchronizationLockException: The calling thread does not hold the lock.` Every method call on a `readonly` struct field works on a defensive copy: one copy is acquired, another one is released. A `SpinLock` field must not be `readonly`, and it must not be passed by value.

### `SpinLock` without tracking hangs on itself

```csharp
var spin = new SpinLock(enableThreadOwnerTracking: false);
bool first = false, second = false;
spin.Enter(ref first);
spin.TryEnter(50, ref second);   // second = false after 50 ms
```

Without tracking `SpinLock` does not know its owner: a repeated `Enter` by the same thread waits for itself forever (`TryEnter` with a timeout returned `false`). `SpinLock` is not reentrant in any mode.

### The lost `Pulse`

```csharp
var gate = new object();
lock (gate) Monitor.Pulse(gate);
lock (gate) Console.WriteLine(Monitor.Wait(gate, 50));   // False
```

A signal with no waiters is lost. The state (a flag) is kept separately, and `Wait` loops over the flag ([example](advanced.en.md#a-condition-variable-monitorwait-and-pulseall)).

### `AutoResetEvent` does not count

```csharp
var signal = new AutoResetEvent(false);
signal.Set();
signal.Set();
Console.WriteLine($"{signal.WaitOne(0)} {signal.WaitOne(0)}");   // True False
```

An event is a flag, not a counter. For counting — `SemaphoreSlim`.

### `Lazy<T>` caches the exception

```csharp
var attempts = 0;
var lazy = new Lazy<int>(() => throw new InvalidOperationException($"attempt {++attempts}"));
// lazy.Value → "attempt 1", lazy.Value again → "attempt 1"
```

In the default mode the factory is not called again: the second access throws the same exception. A retryable failure comes with `LazyThreadSafetyMode.PublicationOnly`.

### The `[ThreadStatic]` initializer

```csharp
static class PerThread
{
    [ThreadStatic] public static int Value = 42;
    static PerThread() { }
}
// main thread: 42, another thread: 0
```

The initializer is part of the static constructor, and that runs once, on the thread that first touches the class. The other threads see `default`: when the main thread read `Value` first, it got 42 and another thread got 0; when the other thread was first, it was the other way round — main 0, other 42 (verified). For a default value on each thread — `ThreadLocal<T>` with a factory.

### `AsyncLocal` does not come back from a call

```csharp
s_requestId.Value = "outer";
await Inner();                          // sets s_requestId.Value = "inner"
Console.WriteLine(s_requestId.Value);   // outer
```

The change holds inside `Inner` and its calls. Return the value the caller needs as a result.

### Synchronous continuations of `TaskCompletionSource`

```csharp
var tcs = new TaskCompletionSource();
tcs.Task.ContinueWith(_ => Work(), TaskContinuationOptions.ExecuteSynchronously);
tcs.SetResult();   // Work() runs here, on this thread, before SetResult returns
```

In the experiment the continuation ran on the thread that called `SetResult`; with `TaskCreationOptions.RunContinuationsAsynchronously` — on another one. If `SetResult` is called under a lock and the continuation tries to take it, you get a deadlock.

### `volatile` does not make `++` atomic

```csharp
static volatile int s_count;
// 4 threads × 1 000 000 times: s_count++;
// result: 2 098 912 (Interlocked.Increment: 4 000 000)
```

`volatile` orders reads and writes, but `++` is a read, an addition and a write, and other threads squeeze in between them.

### `Lock` as `object`

```csharp
Lock gate = new();
object o = gate;   // warning CS9216
lock (o) { }       // Monitor on the Lock object, not Lock.Enter
```

The code compiles and runs, but locking on `o` and on `gate` are different mechanisms, and they do not exclude each other. Keep a `Lock` in a field of type `Lock`.

## Code review checklist

1. **What is protected.** For each lock it is clear which fields and which invariant it guards; the check and the action ("if absent — add", "if enough — withdraw") are under one lock.
2. **Release.** `Release`, `Exit`, `ReleaseMutex`, `ExitWriteLock` are in `finally`; `WaitAsync` is before `try`.
3. **No `await` under a thread-affine mechanism.** `Monitor`, `Lock`, `Mutex`, `ReaderWriterLockSlim`, `SpinLock` are not held across `await`; async code uses `SemaphoreSlim`.
4. **No foreign code under a lock.** Events, callbacks, virtual methods, `SetResult` without `RunContinuationsAsynchronously` are called after leaving.
5. **Order and timeouts.** Several locks are taken in one order; waits have a timeout or a cancellation token.
6. **The right level.** No `Mutex`/`Semaphore`/`AutoResetEvent` where in-process primitives suffice; no lock where `Interlocked` or immutable data suffice.
7. **Re-check after waiting.** After `WaitAsync` or `Monitor.Wait` the state is checked again: while the thread waited, another one may have already done the work.

### Review example

The change: an access token provider requests the token once and hands it to everyone.

```csharp
public sealed class TokenProvider(Func<Task<string>> fetch)
{
    private string? _token;
    private readonly SemaphoreSlim _gate = new(1);

    public async Task<string> GetAsync()
    {
        if (_token != null) return _token;
        await _gate.WaitAsync();
        var token = await fetch();
        _token = token;
        _gate.Release();
        return token;
    }
}
```

Reviewer comments:

- 🔴 **Lines 10–13:** `Release` is not in `finally`. If `fetch` throws, the semaphore stays taken forever: in the experiment, after one network failure the next call did not finish even in a second — all later requests hang.
- 🔴 **Lines 9–11:** there is no re-check of `_token` after `WaitAsync`. Everyone who came before the first response queues up and calls `fetch` again one by one: 10 concurrent calls made 10 token requests instead of one.
- 🟡 **Line 4:** `new SemaphoreSlim(1)` without a maximum: an extra `Release` silently turns it into a semaphore for 2 participants. It should be `new(1, 1)`.
- 🟡 **Signature:** no `CancellationToken` — the caller cannot stop waiting.

The fixed code:

```csharp
public sealed class TokenProvider(Func<Task<string>> fetch)
{
    private string? _token;
    private readonly SemaphoreSlim _gate = new(1, 1);

    public async Task<string> GetAsync(CancellationToken cancellationToken = default)
    {
        if (Volatile.Read(ref _token) is { } cached) return cached;
        await _gate.WaitAsync(cancellationToken);
        try
        {
            if (_token is { } loaded) return loaded; // another caller fetched it while we waited
            var token = await fetch();
            Volatile.Write(ref _token, token);
            return token;
        }
        finally
        {
            _gate.Release();
        }
    }
}
```

In the experiment: 10 concurrent calls — 1 token request; after the first attempt failed, the second returned the token. A trap for the reviewer: reading `_token` **before** the semaphore is not a data race. A reference write is atomic, a string is immutable, and `Volatile.Read` guarantees we see a fully constructed object; in the worst case the thread just goes to wait on the semaphore.

## Trade-offs and alternatives

| Problem | Default | When something else |
|---|---|---|
| A section without `await` | `lock` with `Lock` | `Interlocked` — a single variable; `SpinLock` — a section of a few instructions under high contention, after a measurement; `ReaderWriterLockSlim` — long reads, many readers |
| A section with `await` | `SemaphoreSlim(1, 1)` | an async keyed lock ([18a](../18a-synchronization-primitives/advanced.en.md)); an actor/channel — one task owns the state |
| Shared data that rarely changes | an immutable snapshot + `Interlocked.Exchange` | `ReaderWriterLockSlim`, if copying is too expensive |
| Waiting for an event | `TaskCompletionSource` (async), `ManualResetEventSlim` (threads) | `Monitor.Wait` — a complex condition over shared state |
| Waiting for N | `Task.WhenAll` | `CountdownEvent` — threads or tasks not known in advance; `Barrier` — repeating phases |
| Between processes | a named `Mutex` | a lock file (`FileShare.None`), a lock in a database or Redis — between machines |
| Limiting load | `SemaphoreSlim` | `RateLimiter` — rejection instead of waiting, a per-second limit |

## Interview questions

<details>
<summary>1. How does <code>System.Threading.Lock</code> differ from <code>lock (object)</code>?</summary>

`Lock` (.NET 9) is a dedicated type with its own state (owner, recursion counter, adaptive spinning) implemented in C#. `lock (object)` uses `Monitor`: a thin lock in the object header that inflates to a sync block under contention. `Lock` is faster (27 against 31 ns in the measurement) and does not let you accidentally lock someone else's object. The compiler turns `lock` on a `Lock` into `EnterScope`; casting a `Lock` to `object` gives `Monitor` again and the CS9216 warning. `Lock` has no condition variable (`Wait`/`Pulse`).
</details>

<details>
<summary>2. Why is <code>await</code> not allowed inside <code>lock</code>?</summary>

`Monitor` and `Lock` are thread-affine: the same thread must release the lock. After `await` the continuation may run on another thread, and `Exit` would throw `SynchronizationLockException`; besides, the lock would be held for the whole wait. The compiler forbids it with error CS1996. Async code uses `SemaphoreSlim(1, 1)` with `WaitAsync`.
</details>

<details>
<summary>3. Does <code>volatile</code> make <code>++</code> thread-safe?</summary>

No. `volatile` gives order and visibility of individual reads and writes, but `++` is three steps. In the experiment 4 threads making a million increments each produced 2,098,912 instead of 4,000,000. You need `Interlocked.Increment` or a lock.
</details>

<details>
<summary>4. How do you make atomic an operation that <code>Interlocked</code> has no method for?</summary>

With a CAS loop: read the current value, compute the new one and write it with `Interlocked.CompareExchange(ref x, next, current)`; if it returned something other than `current`, someone changed it meanwhile — retry with the new value. The function in the loop must be pure: it may run several times. `ImmutableInterlocked.Update` and the atomic max from the examples work this way.
</details>

<details>
<summary>5. How does <code>SemaphoreSlim</code> differ from <code>Semaphore</code>, and <code>ManualResetEventSlim</code> from <code>ManualResetEvent</code>?</summary>

The *Slim* versions work in user space: atomic operations, a short spin, then blocking on an internal object; the kernel object is created lazily, only if a `WaitHandle` is requested. They are 10–20 times cheaper (58 against 596 ns in the measurement), and `SemaphoreSlim` supports `WaitAsync`. The versions without *Slim* are kernel objects: they work across processes (when named) and with `WaitHandle.WaitAny`/`WaitAll`.
</details>

<details>
<summary>6. Why is <code>Monitor.Wait</code> always called in a loop?</summary>

Between the `Pulse` and the moment the woken thread re-acquires the lock, another thread may change the state; besides, `PulseAll` wakes everyone, while the condition may hold for only one. So after waking up the condition is checked again: `while (!condition) Monitor.Wait(gate)`. And a signal with no waiters is lost — so the state must live in a field, not in the mere fact of a `Pulse`.
</details>

<details>
<summary>7. What is an abandoned mutex?</summary>

A mutex whose owner thread exited without calling `ReleaseMutex`. The next waiter gets the mutex together with `AbandonedMutexException` — a signal that the protected data may have been left in an intermediate state. After the exception the thread already owns the mutex and must release it.
</details>

<details>
<summary>8. Why does <code>ReaderWriterLockSlim</code> have an upgradeable read mode?</summary>

To "check, then write if needed" without a gap. If two readers wanted to move to writing at the same time, each would wait for the other to release its read — a deadlock. So moving from a plain read is forbidden (`LockRecursionException`), and only one thread may hold the upgradeable read: it reads together with the others and is the only one that may move to writing.
</details>

<details>
<summary>9. <code>AutoResetEvent</code> or <code>SemaphoreSlim(0)</code> for passing signals?</summary>

`AutoResetEvent` is a flag: several `Set`s with no waiters leave one signal. `SemaphoreSlim` counts: each `Release` lets one `Wait` through. If signals must not be lost (each is a unit of work), you need a semaphore. Besides, `SemaphoreSlim` is cheaper and supports `WaitAsync`.
</details>

<details>
<summary>10. Why is <code>TaskCompletionSource</code> created with <code>RunContinuationsAsynchronously</code>?</summary>

Without the flag the continuations of `await` run synchronously on the thread that called `SetResult`. That thread may get stuck in foreign code, and if it holds a lock, a continuation that tries to take it causes a deadlock. With the flag the continuations go to the thread pool (another thread in the experiment).
</details>

<details>
<summary>11. How does <code>ThreadLocal&lt;T&gt;</code> differ from <code>AsyncLocal&lt;T&gt;</code>?</summary>

`ThreadLocal` is a value per physical thread: after `await` the continuation may land on another thread and see someone else's value. `AsyncLocal` is a value per logical flow of execution: it lives in `ExecutionContext` and passes through `await`, `Task.Run`, thread starts. A change of an `AsyncLocal` inside a called method does not come back to the caller.
</details>

<details>
<summary>12. Which <code>Lazy&lt;T&gt;</code> mode do you choose if the factory may fail temporarily?</summary>

`PublicationOnly`: the exception is not cached, the next `Value` tries again. The price is that in a race the factory runs on several threads (8 out of 8 in the experiment), and the first result is kept. The default mode `ExecutionAndPublication` runs the factory once but caches the exception too.
</details>

<details>
<summary>13. A trap: why does a <code>SpinLock</code> in a <code>readonly</code> field not work?</summary>

`SpinLock` is a mutable struct. A method call on a `readonly` struct field works on a defensive copy: `Enter` acquires one copy, `Exit` releases another, unacquired one — `SynchronizationLockException`. The field must not be `readonly`, and the struct must not be copied.
</details>

<details>
<summary>14. A trap: why is the field <code>[ThreadStatic] static int x = 42;</code> 0 on another thread?</summary>

The static field initializer is part of the static constructor, which runs once — on the thread that first accessed the type. The other threads get `default`. For an initial value on each thread — `ThreadLocal<T>` with a factory.
</details>

<details>
<summary>15. Do you need <code>Volatile</code> if the code uses <code>lock</code>?</summary>

No. Acquiring and releasing a lock are barriers: everything written under the lock is visible to the next owner. `Volatile.Read`/`Write` are needed in lock-free code: a publication flag, double-checked locking, lock-free structures. On x64 their absence often goes unnoticed, on ARM64 the code breaks.
</details>

<details>
<summary>16. How do you avoid a deadlock when transferring money between two accounts?</summary>

Always acquire the account locks in one global order, for example by ascending `Id`, regardless of the transfer direction. Then the wait cycle "A waits for B, B waits for A" is impossible. In addition — `TryEnter` with a timeout and a retry. The solution is [exercise 4](exercises.en.md).
</details>

<details>
<summary>17. Why are kernel objects dozens of times more expensive than <code>lock</code>?</summary>

Every operation on a `Mutex`, `Semaphore` or `EventWaitHandle` is a system call with a transition into the kernel and back, even if the object is free (about 600 ns in the measurement). `lock` and the *Slim* primitives without contention cost one atomic instruction in user space (about 25 ns) and go to the kernel only on a real wait.
</details>

## Cheat sheet

| Need | Take |
|---|---|
| a counter, a flag, swapping a reference | `Interlocked` |
| a section without `await` | `lock` with a `private readonly Lock` |
| a section with `await` | `SemaphoreSlim(1, 1)`, `WaitAsync` before `try`, `Release` in `finally` |
| no more than N at once | `SemaphoreSlim(N, N)` |
| rare writes, frequent reads | an immutable snapshot or `ReaderWriterLockSlim` |
| wait for a condition over state | `Monitor.Wait` in a loop + `PulseAll` |
| start everyone at once | `ManualResetEventSlim` |
| wait for N | `Task.WhenAll`, `CountdownEvent` |
| phases | `Barrier` |
| a callback → a `Task` | `TaskCompletionSource(RunContinuationsAsynchronously)` |
| a queue between threads | `Channel<T>` |
| stop everything | `CancellationTokenSource` |
| a value of your own per thread / per async flow | `ThreadLocal<T>` / `AsyncLocal<T>` |
| compute once | `Lazy<T>`, `LazyInitializer` |
| a single copy of the program | a named `Mutex` |

## Related materials

- Prerequisites: [advanced level](advanced.en.md), [18 · Concurrency](../18-concurrency/expert.en.md)
- `SemaphoreSlim`, `RateLimiter`, `Parallel.ForEachAsync`: [18a · Synchronization primitives](../18a-synchronization-primitives/expert.en.md)
- Measurement: [19 · Performance](../19-performance/overview.en.md)
- Thread-safe and immutable collections: [06a · .NET collections catalog](../06a-collections-catalog/expert.en.md)
- Language-agnostic: [OS: synchronization](../../../operating-systems/modules/04-synchronization/overview.en.md), [OS: deadlocks](../../../operating-systems/modules/05-deadlocks/overview.en.md)

## Sources

- [`System.Threading.Lock` source (dotnet/runtime)](https://github.com/dotnet/runtime/blob/main/src/libraries/System.Private.CoreLib/src/System/Threading/Lock.cs)
- [`SemaphoreSlim` source](https://github.com/dotnet/runtime/blob/main/src/libraries/System.Private.CoreLib/src/System/Threading/SemaphoreSlim.cs)
- [`ManualResetEventSlim` source](https://github.com/dotnet/runtime/blob/main/src/libraries/System.Private.CoreLib/src/System/Threading/ManualResetEventSlim.cs)
- [Sync block and thin lock (`syncblk.h`)](https://github.com/dotnet/runtime/blob/main/src/coreclr/vm/syncblk.h)
- [.NET memory model](https://github.com/dotnet/runtime/blob/main/docs/design/specs/Memory-model.md)
- [Overview of synchronization primitives](https://learn.microsoft.com/dotnet/standard/threading/overview-of-synchronization-primitives)
- [Managed threading best practices](https://learn.microsoft.com/dotnet/standard/threading/managed-threading-best-practices)
- [The lock statement and `System.Threading.Lock`](https://learn.microsoft.com/dotnet/csharp/language-reference/statements/lock)
