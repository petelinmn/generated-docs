---
title: "08 · How async works: expert"
lang: en
track: dotnet-internals
kind: module
doc: expert
slug: 08-async-internals
part: 2
tags: [dotnet, clr, async-await, task, value-task, execution-context]
versions: ".NET 11"
status: draft
updated: 2027-01-01
---

# 08 · How async works: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced theory](advanced.en.md) · **Time:** ~50 min

## Async inside the runtime, .NET 11

Earlier the runtime knew nothing about `async`: the compiler built a machine, and the runtime saw ordinary methods. In .NET 11 it can handle the stopping and continuing itself.

`app.cs`:

```csharp
#:property Features=runtime-async=on
#:property PublishAot=false
using System.Diagnostics;

await Outer();

static async Task Outer() => await Inner();
static async Task Inner()
{
    await Task.CompletedTask;
    Console.WriteLine($"frames on the stack: {new StackTrace().FrameCount}");
}
```

```bash
dotnet build app.cs -c Release -o new > build.txt
echo "runtime-async: $(dotnet new/app.dll), state machines: $(ilspycmd -il new/app.dll | grep -c 'IAsyncStateMachine::MoveNext')"
sed -i '/runtime-async/d' app.cs
dotnet build app.cs -c Release -o old > build.txt
echo "compiler:      $(dotnet old/app.dll), state machines: $(ilspycmd -il old/app.dll | grep -c 'IAsyncStateMachine::MoveNext')"
```

```text
runtime-async: frames on the stack: 4, state machines: 0
compiler:      frames on the stack: 13, state machines: 3
```

The same code built in two ways: there are no machines, and the stack has 4 frames instead of 13. In IL one method is left with a call of `AsyncHelpers.Await`.

| | The compiler's machine | The runtime |
|---|---|---|
| Turning on | by default for your code | `<Features>runtime-async=on</Features>` |
| The .NET 11 libraries | — | are built this way |
| Where the variables are | fields of a struct | the runtime saves the live ones at a stop |
| Calling async from async | through a `Task` object | directly if the answer is ready, without an allocation |
| The stack while working | service frames | the real methods |

Nothing changes in C#: the same `Task`, `await`, contexts and exceptions.

> ⚠️ To verify: the .NET 11 documentation calls the mode a preview for your own code; check its state and the way to turn it on with your SDK version.

## What can be awaited

`await` works not with `Task` but with a pattern: a method `GetAwaiter()`, whose result has `IsCompleted`, `GetResult()` and `OnCompleted`.

`app.cs`:

```csharp
using System.Runtime.CompilerServices;

await TimeSpan.FromMilliseconds(20);
Console.WriteLine("waited for a TimeSpan");
string name = await new Ready("sencha");
Console.WriteLine(name);

static class Extensions
{
    public static TaskAwaiter GetAwaiter(this TimeSpan time) => Task.Delay(time).GetAwaiter();
}
readonly struct Ready(string value) : INotifyCompletion
{
    public Ready GetAwaiter() => this;
    public bool IsCompleted => true;               // no suspension at all
    public string GetResult() => value;
    public void OnCompleted(Action continuation) => continuation();
}
```

```text
waited for a TimeSpan
sencha
```

`Task.Yield()`, `ConfigureAwait`, `YieldAwaitable` are made the same way. A type of your own is rarely needed: reading from a queue, going to the window thread.

## One object for many waits

A socket waits millions of times. In order not to create a task for every read, a `ValueTask` may point to a **source** (`IValueTaskSource`) that is reused.

`app.cs`:

```csharp
using System.Threading.Tasks.Sources;

var source = new Source();
ValueTask<int> first = source.Start(1);
source.Finish(900);
Console.WriteLine(await first);
ValueTask<int> second = source.Start(2);          // the same object serves a new operation
source.Finish(300);
try { Console.WriteLine(await first); }
catch (InvalidOperationException) { Console.WriteLine("the first ValueTask is out of date"); }
Console.WriteLine(await second);

sealed class Source : IValueTaskSource<int>
{
    private ManualResetValueTaskSourceCore<int> _core;
    public ValueTask<int> Start(int id) { _core.Reset(); return new(this, _core.Version); }
    public void Finish(int result) => _core.SetResult(result);
    public int GetResult(short token) => _core.GetResult(token);
    public ValueTaskSourceStatus GetStatus(short token) => _core.GetStatus(token);
    public void OnCompleted(Action<object?> continuation, object? state, short token, ValueTaskSourceOnCompletedFlags flags) =>
        _core.OnCompleted(continuation, state, token, flags);
}
```

```text
900
the first ValueTask is out of date
300
```

The version number (`token`) tells a new wait from an old one. That is why a second `await` of one `ValueTask` is dangerous: without the check you would get the answer of someone else's operation. Ready sources are in `Socket`, `Channel<T>`, `PipeReader`. For your own methods there is `[AsyncMethodBuilder(typeof(PoolingAsyncValueTaskMethodBuilder<>))]`.

## Who runs the continuation

`app.cs`:

```csharp
var plain = new TaskCompletionSource();
var safe = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
await Show("plain", plain);
await Show("asynchronous", safe);

static async Task Show(string title, TaskCompletionSource source)
{
    int? setter = null, continuation = null;
    Task waiting = Wait();
    var thread = new Thread(() => { setter = Environment.CurrentManagedThreadId; source.SetResult(); });
    thread.Start();
    thread.Join();
    await waiting;
    Console.WriteLine($"{title}: the continuation ran inside SetResult: {setter == continuation}");

    async Task Wait() { await source.Task.ConfigureAwait(false); continuation = Environment.CurrentManagedThreadId; }
}
```

```text
plain: the continuation ran inside SetResult: True
asynchronous: the continuation ran inside SetResult: False
```

An ordinary `SetResult` ran someone else's continuation **inside itself**, in the same thread. If `SetResult` is called under a lock or in a network thread, foreign code takes it. So a `TaskCompletionSource` is created with `RunContinuationsAsynchronously`.

## Reference

| Concept | Role |
|---|---|
| `AsyncTaskMethodBuilder<T>` | creates a task, moves the machine to the heap |
| `IAsyncStateMachine` | `MoveNext` |
| `INotifyCompletion`, `ICriticalNotifyCompletion` | subscribing to readiness |
| `ExecutionContext` | data of a logical chain |
| `SynchronizationContext` | where to return |
| `TaskScheduler` | where to run tasks |
| `ConfigureAwaitOptions.ForceYielding` | stop even if ready |
| `ConfigureAwaitOptions.SuppressThrowing` | do not throw the exception |

## Gotchas

- **The first lines of a method are synchronous**: heavy work before `await` holds the caller.
- **`await` of a ready task does not give the thread away.** A long loop over ready data lets nobody in; there is `Task.Yield()`.
- **`Task.WhenAll`** throws the first exception at `await`; the rest are in `task.Exception`.
- **`finally` after a cancellation** runs, but a task that never completes will never run it.
- **An `async` lambda in an `Action`** becomes `async void`.
- **`IAsyncEnumerable` without `await foreach`** does not start working.

## Interview questions

<details>
<summary>Does `async` create a new thread?</summary>


No. The method goes in the current one until a stop, a pool thread or the context continues.


</details>

<details>
<summary>Where are local variables kept between stops?</summary>


In the fields of the machine, which got to the heap at the first stop.


</details>

<details>
<summary>How many allocations does a method with three real waits have?</summary>


One machine object, which is also the task, not counting the awaited operations themselves.


</details>

<details>
<summary>When is `ValueTask` worse than `Task`?</summary>


If it is awaited twice, stored, combined; and when the method almost always stops.


</details>

<details>
<summary>What is `ConfigureAwait(false)` for?</summary>


Not to return to the captured context: faster and without hangs in blocking calls.


</details>

<details>
<summary>Why did `AsyncLocal` not change for the caller?</summary>


The context is copied on a change, the child method changes its own copy.


</details>

<details>
<summary>Why does `.Result` hang in WPF and not in a console?</summary>


A console has no synchronization context: the continuation goes to the pool.


</details>

<details>
<summary>What is runtime async?</summary>


The runtime and not the compiler's code manages stopping and continuing.


</details>

<details>
<summary>What is dangerous about `SetResult` of a `TaskCompletionSource`?</summary>


Continuations run inside the call.


</details>

<details>
<summary>Why does the trace of an exception look normal although the methods are torn?</summary>


The runtime joins the parts of the trace and hides service frames.


</details>

## Code review checklist

- There is no `async void` except handlers.
- Every task is awaited or explicitly handed to an observer.
- A `ValueTask` is awaited once.
- A `TaskCompletionSource` has `RunContinuationsAsynchronously`.
- A library has `ConfigureAwait(false)`.
- There is no heavy work before the first `await`.
- The `CancellationToken` is passed on.

## Related materials

- [Threads and the thread pool](../07-threads-and-thread-pool/overview.en.md)
- [The runtime and IL](../01-runtime-and-il/overview.en.md)
- [async/await in C#](../../../csharp/modules/10-async-await/overview.en.md)
- [Python: asyncio](../../../python/overview.en.md)
- [Concurrency in Go](../../../go-concurrency/overview.en.md)

## Sources

- [Runtime async](https://learn.microsoft.com/dotnet/csharp/asynchronous-programming/runtime-async)
- [What's new in the .NET 11 runtime](https://learn.microsoft.com/dotnet/core/whats-new/dotnet-11/runtime)
- [ManualResetValueTaskSourceCore](https://learn.microsoft.com/dotnet/api/system.threading.tasks.sources.manualresetvaluetasksourcecore-1)
