---
title: "08 · Устройство async: продвинутая теория"
lang: ru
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

# 08 · Устройство async: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~50 мин

## Что пишет компилятор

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

`ilspycmd -lv CSharp4` просит показать код без слов `async` и `await`:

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

Сам `Load` стал коротким: создать автомат, запустить, вернуть задачу.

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

- Это **структура**: пока метод не остановился, в куче ничего нет.
- На первой остановке `AwaitUnsafeOnCompleted` переносит её в кучу. Один раз: следующие `await` пользуются тем же объектом, который заодно и есть `Task`.
- В поля попадают только переменные, нужные после `await`.

## Сколько это стоит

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

- `Task<int>` с готовым ответом 900 — 72 байта на объект задачи.
- `ValueTask<int>` хранит ответ в себе: ноль.
- Маленькое число 5 тоже ноль: для частых значений (`true`, `false`, целые от −1 до 8) среда держит готовые задачи.

**`ValueTask`** — правила: один `await`, не сохранять, не ждать дважды, не брать `.Result` до завершения. Нужно больше — `.AsTask()`. Берут, когда метод обычно отвечает сразу и вызывается часто; иначе `Task` проще.

## Куда вернуться: SynchronizationContext

Окно WPF можно менять только из его потока. Поэтому `await` запоминает текущий **контекст синхронизации** и продолжает через него.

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

После обычного `await` код вернулся в «главный» поток, после `ConfigureAwait(false)` — остался в пуле. В ASP.NET Core такого контекста нет, там разницы нет. В библиотеке пишут `ConfigureAwait(false)`: неизвестно, кто её вызовет.

Отсюда и знаменитое зависание: поток окна ждёт `LoadAsync().Result`, а продолжение `LoadAsync` ждёт поток окна.

## Данные запроса: ExecutionContext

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

- `AsyncLocal` виден во всём, что запущено из этого места, в любом потоке.
- Изменение внутри дочернего `async`-метода **наружу не выходит**: он работает с копией.
- На `AsyncLocal` держатся `HttpContextAccessor`, области журнала, `Activity.Current`.

## Типичные ошибки

| Ошибка | Чем грозит | Как правильно |
|---|---|---|
| `.Result` в оконной программе | зависание | `await` до обработчика |
| `return LoadAsync()` внутри `using` | ресурс закрыт до окончания | `return await` |
| `ValueTask` ждут дважды | чужой результат или ошибка | `AsTask()` |
| большой массив в переменной через `await` | живёт всё ожидание | сузить область, вынести метод |
| `AsyncLocal` как способ вернуть значение | наружу не выйдет | возвращать из метода |

## Связанные материалы

- [Потоки и пул потоков](../07-threads-and-thread-pool/overview.ru.md)
- [Среда выполнения и IL](../01-runtime-and-il/overview.ru.md)
- [async/await в C#](../../../csharp/modules/10-async-await/overview.ru.md)
- [Python: asyncio](../../../python/overview.ru.md)
- [Параллельность в Go](../../../go-concurrency/overview.ru.md)

## Источники

- [ConfigureAwait FAQ](https://devblogs.microsoft.com/dotnet/configureawait-faq/)
- [ValueTask](https://learn.microsoft.com/dotnet/api/system.threading.tasks.valuetask-1)
- [ExecutionContext](https://learn.microsoft.com/dotnet/api/system.threading.executioncontext)
