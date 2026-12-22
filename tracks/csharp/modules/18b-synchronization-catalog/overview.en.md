---
title: ".NET synchronization catalog"
lang: en
track: csharp
kind: module
doc: overview
slug: 18b-synchronization-catalog
part: 3
levels: [1, 2, 3, 4, 5, 6]
tags: [synchronization, lock, monitor, interlocked, semaphore, mutex, reader-writer-lock, manual-reset-event, countdown-event, barrier, thread-local, async-local, lazy-initialization, concurrency]
versions: ".NET 11, C# 15"
status: verified
updated: 2026-12-22
---

# .NET synchronization catalog

🌐 [Русский](overview.ru.md) · **English**

## In short

.NET has more than twenty thread synchronization mechanisms: locks (`lock`, `Lock`, `Monitor`, `SpinLock`, `Mutex`, `ReaderWriterLockSlim`), semaphores, events and barriers, atomic operations (`Interlocked`, `Volatile`), thread data (`ThreadLocal`, `AsyncLocal`), one-time initialization (`Lazy`) and async coordination (`TaskCompletionSource`, `Channel`, `CancellationToken`). This module is a reference for all of them: what each one is, when to use it, how it works inside, what it costs and where the gotchas are. The basics of concurrency are in [module 18](../18-concurrency/overview.en.md), `SemaphoreSlim` and async locks in detail — in [module 18a](../18a-synchronization-primitives/overview.en.md).

## Key ideas

- Choose a mechanism by the problem: a single variable — `Interlocked`; a section without `await` — `lock` with `Lock`; with `await` — `SemaphoreSlim(1, 1)`; across processes — a named `Mutex`.
- The *Slim* primitives and `Lock` work in user space (about 25 ns without contention), kernel objects through system calls (about 600 ns), but other processes can see them.
- `Monitor`, `Lock`, `Mutex`, `ReaderWriterLockSlim` are thread-affine: they cannot be held across `await`.
- Events are flags, not counters; a `Monitor.Pulse` with no waiters is lost. To count signals — a semaphore.
- `volatile` gives order, not atomicity; a CAS loop makes any "read — compute — write" atomic.
- `Lazy<T>` caches the exception by default; `TaskCompletionSource` without the flag runs continuations on the `SetResult` thread.
- The best synchronization is none: immutable data, a copy per thread, `Channel<T>`.

## Minimal example

```csharp
private readonly Lock _lock = new();
private readonly SemaphoreSlim _io = new(1, 1);
private int _hits;

public void Hit() => Interlocked.Increment(ref _hits);

public void Update() { lock (_lock) { /* no await here */ } }

public async Task SaveAsync()
{
    await _io.WaitAsync();
    try { await File.WriteAllTextAsync("state.txt", _hits.ToString()); }
    finally { _io.Release(); }
}
```

## When to use and when not

- ✅ Choosing a mechanism for a task, investigating hangs and races, reviewing concurrent code, interview preparation.
- ❌ A first introduction to threads and `lock` — start with [module 18](../18-concurrency/basics.en.md).

## Material levels

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | a map of the mechanisms, the purpose and a minimal example of each, how to choose |
| [2. Advanced](advanced.en.md) | a table of properties and costs, the condition variable, upgradeable reads, barriers, mutexes, CAS, publication, `TaskCompletionSource`, `AsyncLocal`, `Lazy` modes |
| [3. Expert](expert.en.md) | the internals of each mechanism, the memory model, measurements, an exception reference, gotchas, code review, interview questions |
| [4. Self-check](quiz.en.md) | a quiz and [exercises](exercises.en.md): run once, ping-pong, an async event, a transfer without deadlock, an atomic reference, an async barrier |
| 5. Runnable examples | [code/Examples](code/Examples/Ex01_Locks.cs) |
| 6. Tests | [code/Tests](code/Tests/Tests.cs): `dotnet test` in `code/` |

## Related materials

- Prerequisites: [18 · Concurrency](../18-concurrency/overview.en.md), [10 · Async/await](../10-async-await/overview.en.md)
- Nearby: [18a · Synchronization primitives](../18a-synchronization-primitives/overview.en.md), [06a · .NET collections catalog](../06a-collections-catalog/overview.en.md)
- Next: [19 · Performance](../19-performance/overview.en.md)
- Language-agnostic: [OS: synchronization](../../../operating-systems/modules/04-synchronization/overview.en.md), [OS: deadlocks](../../../operating-systems/modules/05-deadlocks/overview.en.md)
- Counterparts: [Go](../../../golang/modules/10-synchronization-and-context/overview.en.md), [Python](../../../python/modules/15-concurrency/overview.en.md), [Rust](../../../rust/modules/12-concurrency/overview.en.md)
- Async: [10a · .NET async catalog](../10a-async-catalog/overview.en.md)
- Reference: [08a · Exceptions and error handling reference for .NET](../08a-exceptions-catalog/overview.en.md)
