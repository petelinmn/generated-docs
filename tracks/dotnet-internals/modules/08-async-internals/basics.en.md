---
title: "08 · How async works: basics"
lang: en
track: dotnet-internals
kind: module
doc: basics
slug: 08-async-internals
part: 2
tags: [dotnet, clr, async-await, task, value-task, execution-context]
versions: ".NET 11"
status: draft
updated: 2027-01-01
---

# 08 · How async works: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [async/await](../../../csharp/modules/10-async-await/overview.en.md), [the thread pool](../07-threads-and-thread-pool/overview.en.md) · **Time:** ~1 h

## What this module is about

The order service waits for the database, and the thread is free meanwhile. But where are the variables of the method that waits? Who continues it? After the module the reader can:

- tell step by step what happens at `await`;
- write a state machine by hand and recognize it in other code;
- explain when an exception comes out of an `async` method.

## Model: a bookmark in a book

You are reading a book and reached the words "wait for a letter". You can sit with the open book, as `.Result` does. Or you can put in a bookmark, write the important things on it and give the book to a librarian: "when the letter comes, let anyone free read on from this page". This is `await`.

```mermaid
sequenceDiagram
  participant M as thread 1
  participant T as timer or network
  participant P as pool thread
  M->>M: Load() before await
  M->>T: "tell when ready"
  M-->>M: returns a Task, does other things
  T->>P: ready
  P->>P: Load() after await
```

The bookmark is a **continuation**: the number of the place and the saved variables.

## The way of a call

Let us return to the [example from the overview](overview.en.md):

1. `Load()` is called and goes in the main thread up to `Task.Delay`.
2. The task is not ready: `Load` leaves a bookmark and **returns** an unfinished `Task<int>`.
3. The calling code reached `await` too and also left a bookmark.
4. The timer fired. A pool thread takes the bookmark of `Load` and prints line 3.
5. `Load` ended, its task is completed, and the calling code continues from the next bookmark.

Nobody needs a thread while waiting.

## A machine by hand

This code does the same as `await Task.Delay(50); return order + 1;`:

`app.cs`:

```csharp
using System.Runtime.CompilerServices;

Console.WriteLine(await Load(1001));

static Task<int> Load(int order)
{
    var machine = new LoadMachine { Order = order, Builder = AsyncTaskMethodBuilder<int>.Create() };
    machine.Builder.Start(ref machine);
    return machine.Builder.Task;
}

struct LoadMachine : IAsyncStateMachine
{
    public AsyncTaskMethodBuilder<int> Builder;
    public int Order;
    private int _step;
    private TaskAwaiter _awaiter;

    public void MoveNext()
    {
        Console.WriteLine($"MoveNext, step {_step}");
        try
        {
            if (_step == 0)
            {
                _awaiter = Task.Delay(50).GetAwaiter();
                _step = 1;
                if (!_awaiter.IsCompleted)
                {
                    Builder.AwaitUnsafeOnCompleted(ref _awaiter, ref this);   // call MoveNext later
                    return;
                }
            }
            _awaiter.GetResult();                                             // throws if the task failed
            Builder.SetResult(Order + 1);
        }
        catch (Exception error) { Builder.SetException(error); }
    }

    public void SetStateMachine(IAsyncStateMachine machine) => Builder.SetStateMachine(machine);
}
```

```text
MoveNext, step 0
MoveNext, step 1
1002
```

- `_step` is the page number. `Order` and `_awaiter` are the notes on the bookmark.
- `MoveNext` was called twice: before the wait and after it.
- `IsCompleted` is checked before stopping: if the task is ready, the method goes on without a break.
- `GetResult` returns the value or throws the exception of the task.
- An exception gets to `SetException`: the caller sees it when they write `await`.

The compiler creates exactly such a struct; the comparison is in the [advanced part](advanced.en.md).

## When an exception appears

`app.cs`:

```csharp
Task<int> lazy = Fail();
Console.WriteLine($"the call did not throw, status {lazy.Status}");
try { await lazy; } catch (InvalidOperationException error) { Console.WriteLine($"await: {error.Message}"); }
try { _ = FailAtOnce(0); } catch (ArgumentOutOfRangeException) { Console.WriteLine("the check ran at the call"); }

static async Task<int> Fail() { await Task.CompletedTask; throw new InvalidOperationException("no price"); }

static Task<int> FailAtOnce(int id)
{
    ArgumentOutOfRangeException.ThrowIfNegativeOrZero(id);
    return Core(id);
    static async Task<int> Core(int id) { await Task.Delay(1); return id; }
}
```

```text
the call did not throw, status Faulted
await: no price
the check ran at the call
```

- The exception did not fly out of `Fail()` at the call: it is in the task and is seen at `await`. A forgotten `await` is a lost error.
- `FailAtOnce` is an ordinary method with `async` inside: the argument check works at once.

## When to use

| Variant | Fits | Does not fit |
|---|---|---|
| `async Task<T>` | almost always | |
| returning a `Task` without `async` | the method only passes the call on | inside `using` or `try`: they end earlier |
| `async void` | a window event handler | everything else: an error ends the process |
| `Task.FromResult` | the answer is already there | |

Analogues: in JavaScript and Python the structure is similar, but everything goes in one thread ([asyncio](../../../python/overview.en.md)); in Go the runtime itself keeps the bookmark, and there is no word `await` ([goroutines](../../../go-concurrency/overview.en.md)).

## Try it yourself

<details>
<summary>Replace `Task.Delay(50)` in the hand-made machine with `Task.CompletedTask`. How many times is `MoveNext` called?</summary>


Once: `IsCompleted` is `true` at once.


</details>

<details>
<summary>What does `Console.WriteLine(Load())` without `await` print?</summary>


The type name of the task and not 900. Line 3 appears only if the program is still working.


</details>

<details>
<summary>Add the line `Thread.Sleep(2000)` to `Load` before `await`. Who waits?</summary>


The calling thread: until the first `await` everything is ordinary.


</details>

## Beginner mistakes

- ❌ "`async` starts a new thread" → ✅ the method goes in the current one while there is something to do.
- ❌ A call without `await` → ✅ the error is lost; do not silence the warning CS4014.
- ❌ `async void` → ✅ `async Task`.
- ❌ `await` one after another for independent requests → ✅ `Task.WhenAll`.

## Summary

- `await` = ready? go on; not ready? a bookmark and a return.
- The variables of the method move to the machine.
- Any free thread continues.
- An exception is kept in the task until `await`.

**Next:** exceptions may be expensive, and some cannot be caught, see [module 09](../09-exceptions-and-stacks/overview.en.md).

## Related materials

- [Threads and the thread pool](../07-threads-and-thread-pool/overview.en.md)
- [The runtime and IL](../01-runtime-and-il/overview.en.md)
- [async/await in C#](../../../csharp/modules/10-async-await/overview.en.md)
- [Python: asyncio](../../../python/overview.en.md)
- [Concurrency in Go](../../../go-concurrency/overview.en.md)

## Sources

- [How async/await really works in C#](https://devblogs.microsoft.com/dotnet/how-async-await-really-works/)
- [Task asynchronous programming model](https://learn.microsoft.com/dotnet/csharp/asynchronous-programming/task-asynchronous-programming-model)
- [Async return types](https://learn.microsoft.com/dotnet/csharp/asynchronous-programming/async-return-types)
