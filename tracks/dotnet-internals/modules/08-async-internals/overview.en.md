---
title: "08 · How async works"
lang: en
track: dotnet-internals
kind: module
doc: overview
slug: 08-async-internals
part: 2
levels: [1, 2, 3, 4]
tags: [dotnet, clr, async-await, task, value-task, execution-context]
versions: ".NET 11"
status: draft
updated: 2027-01-01
---

# 08 · How async works

🌐 [Русский](overview.ru.md) · **English**

> A method with `await` is a method that can break off, remember the place and the variables and continue later, possibly in another thread. The whole trick is where the bookmark is kept.

## In brief

The module is about what the compiler and the runtime make of `async`, when `await` costs nothing and when it allocates memory, and what changed in .NET 11.

## Key ideas

- Until the first real wait an `async` method runs like an ordinary one, in the same thread.
- The compiler turns the method into a **state machine**: the step number and the variables are in fields.
- If there is nothing to wait for, there is no stop.
- The **ExecutionContext** travels with the continuation, and `AsyncLocal` with it.
- In .NET 11 the runtime itself can take over the work of the machine (runtime async).

## Minimal example

`app.cs`:

```csharp
Console.WriteLine($"1 {Where()}");
int total = await Load();
Console.WriteLine($"4 {Where()}, total {total}");

static async Task<int> Load()
{
    Console.WriteLine($"2 {Where()}");
    await Task.Delay(50);
    Console.WriteLine($"3 {Where()}");
    return 900;
}

static string Where() => Thread.CurrentThread.IsThreadPoolThread ? "pool thread" : "main thread";
```

```text
1 main thread
2 main thread
3 pool thread
4 pool thread, total 900
```

Lines 1 and 2 are in the main thread: calling an `async` method does not change the thread by itself. Waiting does.

## When to use it and when not

| Question | Answer |
|---|---|
| ordinary code | `async Task`, `await`, nothing more |
| a method almost always answers at once | `ValueTask<T>` |
| a library | `ConfigureAwait(false)` |
| a calculation without waiting | `async` is not needed |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | what happens at `await`, a state machine |
| [2. Advanced](advanced.en.md) | allocations, `ValueTask`, contexts |
| [3. Expert](expert.en.md) | async inside the runtime in .NET 11, task sources, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn dotnet-internals 08-async-internals level 5` |
| 6. Tests | not created yet — `/learn dotnet-internals 08-async-internals level 6` |

## Related materials

- [Threads and the thread pool](../07-threads-and-thread-pool/overview.en.md)
- [The runtime and IL](../01-runtime-and-il/overview.en.md)
- [async/await in C#](../../../csharp/modules/10-async-await/overview.en.md)
- [Python: asyncio](../../../python/overview.en.md)
- [Concurrency in Go](../../../go-concurrency/overview.en.md)
