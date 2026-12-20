---
title: "Synchronization primitives"
lang: en
track: csharp
kind: module
doc: overview
slug: 18a-synchronization-primitives
part: 3
levels: [1, 2, 3, 4, 5, 6]
tags: [semaphore,mutex,reader-writer-lock,async-lock,synchronization,rate-limiting,concurrency]
versions: ".NET 11, C# 15; System.Threading.RateLimiting 11.0.0"
status: verified
updated: 2026-12-07
---

# Synchronization primitives

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

`SemaphoreSlim` and related primitives control how many participants run code and when: limits, signals, reading and writing, one instance per computer.

## Key ideas

- `SemaphoreSlim` is a permit counter with `WaitAsync`.
- `WaitAsync` before `try`, `Release` in `finally`.
- Set a maximum.
- A semaphore is not reentrant and guarantees no order.
- `Mutex`, `Lock`, `ReaderWriterLockSlim` are thread-affine: not across `await`.
- When you need refusal under overload, use a `RateLimiter`.

## Minimal example

```csharp
var semaphore = new SemaphoreSlim(3, 3);
await semaphore.WaitAsync(cancellationToken);
try { await CallApiAsync(); }
finally { semaphore.Release(); }
```

## When to use and when not

- ✅ Limiting parallel calls, guarding an async critical section, signals.
- ❌ When `lock`, `Interlocked`, `ConcurrentDictionary` or `Channel<T>` is enough.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | choosing a primitive, `SemaphoreSlim`, limiting concurrency |
| [2. Advanced](advanced.en.md) | `AsyncLock`, lock per key, signals, `Mutex`, `ReaderWriterLockSlim` |
| [3. Expert](expert.en.md) | reference, `RateLimiter`, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | a quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | [code/Examples](code/Examples/Ex01_SemaphoreSlim.cs) |
| 6. Tests | [code/Tests](code/Tests/Tests.cs): `dotnet test` in `code/` |

## Related materials

- Prerequisites: [async/await](../10-async-await/overview.en.md), [concurrency](../18-concurrency/overview.en.md)
- Next: [performance](../19-performance/overview.en.md)
- Alongside: [background jobs](../../recipes/background-jobs/overview.en.md), [rate limiting](../../recipes/rate-limiting/overview.en.md)
- Python analogue: [Threads and processes](../../../python/modules/15-concurrency/overview.en.md)
- [Go synchronization and context](../../../golang/modules/10-synchronization-and-context/overview.en.md)
- Every synchronization mechanism — purpose, internals, cost: [18b · .NET synchronization catalog](../18b-synchronization-catalog/overview.en.md)
- Async: [10a · .NET async catalog](../10a-async-catalog/overview.en.md)
