---
title: "08 · How async works: advanced"
lang: en
track: dotnet-internals
kind: module
doc: advanced
slug: 08-async-internals
part: 2
tags: [dotnet, clr, async-await, task, value-task, execution-context]
versions: ".NET 11"
status: draft
updated: 2027-01-01
---

# 08 · How async works: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~50 min

## What the compiler writes

`app.cs`:

```csharp
Console.WriteLine(await Shop.Load(1001));

static class Shop
{
    public static async Task<int> Load(int order)
    {
        await Task.Delay(10);
        return order + 1;
    }
}
```

`ilspycmd -lv CSharp4` asks to show the code without the words `async` and `await`:

```bash
dotnet build app.cs -c Release -o out > build.txt
ilspycmd -t Shop -lv CSharp4 out/app.dll > old.cs
sed -n '/struct/,/SetResult(result)/p' old.cs
```

```text
	private struct <Load>d__0 : IAsyncStateMachine
	{
		public int <>1__state;

		public AsyncTaskMethodBuilder<int> <>t__builder;

		public int order;

		private TaskAwaiter <>u__1;

		private void MoveNext()
		{
			int num = <>1__state;
			int result;
			try
			{
				TaskAwaiter awaiter;
				if (num != 0)
				{
					awaiter = Task.Delay(10).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (<>1__state = 0);
						<>u__1 = awaiter;
						<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
				}
				else
				{
					awaiter = <>u__1;
					<>u__1 = default(TaskAwaiter);
					num = (<>1__state = -1);
				}
				awaiter.GetResult();
				result = order + 1;
			}
			catch (Exception exception)
			{
				<>1__state = -2;
				<>t__builder.SetException(exception);
				return;
			}
			<>1__state = -2;
			<>t__builder.SetResult(result);
```

`Load` itself became short: create a machine, start it, return the task.

```bash
sed -n '/static Task<int> Load/,/return/p' old.cs
```

```text
	public static Task<int> Load(int order)
	{
		<Load>d__0 stateMachine = default(<Load>d__0);
		stateMachine.<>t__builder = AsyncTaskMethodBuilder<int>.Create();
		stateMachine.order = order;
		stateMachine.<>1__state = -1;
		stateMachine.<>t__builder.Start(ref stateMachine);
		return stateMachine.<>t__builder.Task;
```

- It is a **struct**: until the method has stopped, there is nothing on the heap.
- At the first stop `AwaitUnsafeOnCompleted` moves it to the heap. Once: the next `await`s use the same object, which is the `Task` at the same time.
- Only variables needed after `await` get into the fields.

## How much it costs

`app.cs`:

```csharp
var cache = new Cache();
await cache.Get(1); await cache.GetFast(1);
Measure("Task, from the cache", () => cache.Get(1).Result);
Measure("ValueTask, from the cache", () => cache.GetFast(1).Result);
Measure("Task, small number", () => cache.Small().Result);

static void Measure(string title, Func<int> action)
{
    for (var i = 0; i < 300; i++) { action(); GC.GetAllocatedBytesForCurrentThread(); Thread.Sleep(2); }
    long before = GC.GetAllocatedBytesForCurrentThread();
    for (var i = 0; i < 10_000; i++) action();
    Console.WriteLine($"{title}: {(GC.GetAllocatedBytesForCurrentThread() - before) / 10_000} bytes");
}

class Cache
{
    private readonly Dictionary<int, int> _prices = [];

    public async Task<int> Get(int id)
    {
        if (_prices.TryGetValue(id, out int price)) return price;
        await Task.Delay(1);
        return _prices[id] = 900;
    }

    public async ValueTask<int> GetFast(int id)
    {
        if (_prices.TryGetValue(id, out int price)) return price;
        await Task.Delay(1);
        return _prices[id] = 900;
    }

    public async Task<int> Small() { await Task.CompletedTask; return 5; }
}
```

```text
Task, from the cache: 72 bytes
ValueTask, from the cache: 0 bytes
Task, small number: 0 bytes
```

- `Task<int>` with the ready answer 900 takes 72 bytes for the task object.
- `ValueTask<int>` keeps the answer in itself: zero.
- The small number 5 is zero too: for frequent values (`true`, `false`, integers from −1 to 8) the runtime keeps ready tasks.

**`ValueTask`** has rules: one `await`, do not store it, do not wait twice, do not take `.Result` before completion. If more is needed, `.AsTask()`. It is taken when a method usually answers at once and is called often; otherwise `Task` is simpler.

## Where to return: SynchronizationContext

A WPF window may be changed only from its thread. So `await` remembers the current **synchronization context** and continues through it.

`app.cs`:

```csharp
using System.Collections.Concurrent;

var context = new OneThread();
SynchronizationContext.SetSynchronizationContext(context);
Task work = Work();
context.Run(work);

static async Task Work()
{
    Console.WriteLine($"start on thread {Environment.CurrentManagedThreadId}");
    await Task.Delay(20);
    Console.WriteLine($"after await: the same thread, {Thread.CurrentThread.IsThreadPoolThread is false}");
    await Task.Delay(20).ConfigureAwait(false);
    Console.WriteLine($"after ConfigureAwait(false): a pool thread, {Thread.CurrentThread.IsThreadPoolThread}");
}

// The idea of the message loop of WPF and Windows Forms.
sealed class OneThread : SynchronizationContext
{
    private readonly BlockingCollection<(SendOrPostCallback Work, object? State)> _queue = [];
    public override void Post(SendOrPostCallback work, object? state) => _queue.Add((work, state));
    public void Run(Task until)
    {
        until.ContinueWith(_ => _queue.CompleteAdding(), TaskScheduler.Default);
        foreach (var (work, state) in _queue.GetConsumingEnumerable()) work(state);
    }
}
```

```text
start on thread 2
after await: the same thread, True
after ConfigureAwait(false): a pool thread, True
```

After an ordinary `await` the code returned to the "main" thread, after `ConfigureAwait(false)` it stayed in the pool. ASP.NET Core has no such context, there is no difference there. In a library one writes `ConfigureAwait(false)`: it is unknown who will call it.

Hence the famous hang: the window thread waits for `LoadAsync().Result`, and the continuation of `LoadAsync` waits for the window thread.

## Data of a request: ExecutionContext

`app.cs`:

```csharp
var request = new AsyncLocal<string>();
request.Value = "order 1001";
await Child();
Console.WriteLine($"parent after the child: {request.Value}");
using (ExecutionContext.SuppressFlow())
    _ = Task.Run(() => Console.WriteLine($"without the context: {request.Value ?? "nothing"}"));
await Task.Delay(50);

async Task Child()
{
    await Task.Yield();
    Console.WriteLine($"child sees: {request.Value}");
    request.Value = "changed by the child";
}
```

```text
child sees: order 1001
parent after the child: order 1001
without the context: nothing
```

- `AsyncLocal` is visible in everything started from this place, in any thread.
- A change inside a child `async` method **does not come out**: it works with a copy.
- `HttpContextAccessor`, log scopes, `Activity.Current` rest on `AsyncLocal`.

## Typical mistakes

| Mistake | What it threatens | The right way |
|---|---|---|
| `.Result` in a window program | a hang | `await` up to the handler |
| `return LoadAsync()` inside `using` | the resource is closed before the end | `return await` |
| a `ValueTask` is awaited twice | someone else's result or an error | `AsTask()` |
| a big array in a variable across `await` | it lives for the whole wait | narrow the scope, move to a method |
| `AsyncLocal` as a way to return a value | it does not come out | return it from the method |

## Related materials

- [Threads and the thread pool](../07-threads-and-thread-pool/overview.en.md)
- [The runtime and IL](../01-runtime-and-il/overview.en.md)
- [async/await in C#](../../../csharp/modules/10-async-await/overview.en.md)
- [Python: asyncio](../../../python/overview.en.md)
- [Concurrency in Go](../../../go-concurrency/overview.en.md)

## Sources

- [ConfigureAwait FAQ](https://devblogs.microsoft.com/dotnet/configureawait-faq/)
- [ValueTask](https://learn.microsoft.com/dotnet/api/system.threading.tasks.valuetask-1)
- [ExecutionContext](https://learn.microsoft.com/dotnet/api/system.threading.executioncontext)
