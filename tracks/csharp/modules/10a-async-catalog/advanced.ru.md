---
title: "Справочник асинхронности .NET: продвинутая теория"
lang: ru
track: csharp
kind: module
doc: advanced
slug: 10a-async-catalog
part: 2
tags: [async-await, task, valuetask, task-combinators, synchronization-context, configureawait, cancellation-token, timers, periodic-timer, time-provider, async-streams]
versions: ".NET 11, C# 15"
status: verified
updated: 2026-12-22
---

# Справочник асинхронности .NET: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md), [10 · Async/await: продвинутая теория](../10-async-await/advanced.ru.md) · **Время:** ~3 ч

Здесь — то, на чём ошибаются в рабочем коде: правила `ValueTask`, `StartNew` с async-лямбдой, `Task.Yield`, ошибки `WhenAll`, гонки и таймауты, контекст синхронизации и взаимоблокировка, `ConfigureAwaitOptions`, отличие таймаута от отмены, таймеры с `TimeProvider` и тесты с поддельным временем, LINQ для асинхронных потоков. Примеры — в [code/Examples](code/Examples/Ex01_TaskTypes.cs).

## `ValueTask`: когда и по каким правилам

Метод, который чаще всего отвечает из кеша, с `Task<T>` выделяет объект задачи на каждый вызов, а с `ValueTask<T>` — нет:

```csharp
private static readonly ConcurrentDictionary<int, string> Cache = new() { [1] = "one" };

// A cache hit completes synchronously: no Task object is allocated.
public static ValueTask<string> GetAsync(int id) =>
    Cache.TryGetValue(id, out var hit) ? new ValueTask<string>(hit) : new ValueTask<string>(LoadAsync(id));

private static async Task<string> LoadAsync(int id)
{
    await Task.Yield();                    // pretend I/O
    return Cache.GetOrAdd(id, i => $"item{i}");
}
```

```csharp
public static Task<string> GetAsTask(int id) =>
    Cache.TryGetValue(id, out var hit) ? Task.FromResult(hit) : LoadAsync(id);
```

При попадании в кеш `GetAsync` выделяет 0 байт и занимает 44 нс, а `GetAsTask` — 72 байта и 80 нс (тест `ValueTask_hit_does_not_allocate_but_FromResult_does`). При промахе оба варианта создают задачу.

Цена — строгие правила. `ValueTask` может оборачивать объект из пула (`IValueTaskSource`), который после завершения переиспользуется для другой операции. Поэтому:

| Можно | Нельзя |
|---|---|
| один раз `await` | второй `await` той же `ValueTask` — `InvalidOperationException` для объекта из пула |
| `.AsTask()` один раз, если нужно ждать несколько раз или хранить | `.Result` и `.GetAwaiter().GetResult()` до завершения — `InvalidOperationException` |
| проверить `IsCompletedSuccessfully` и взять `Result` | ждать одну `ValueTask` из нескольких мест одновременно |

**Правило:** возвращайте `Task` по умолчанию. `ValueTask` — для горячих методов, которые часто завершаются синхронно (кеш, буферизованное чтение), когда замер показал, что выделения важны. Потребитель `ValueTask` должен сразу сделать `await`.

## `Task.Factory.StartNew` и `LongRunning`

`StartNew` — низкоуровневая версия `Task.Run` с настройками планировщика. С async-лямбдой она возвращает `Task<Task<T>>`: внешняя задача завершается на первом `await` внутри лямбды, а работа продолжается во внутренней.

```csharp
public static async Task<(bool InnerPendingWhenOuterDone, int Result)> StartNewWithAsyncLambda()
{
    var gate = new TaskCompletionSource();
    Task<Task<int>> outer = Task.Factory.StartNew(async () => { await gate.Task; return 42; });
    Task<int> inner = await outer;   // outer finishes at the lambda's first await
    bool pending = !inner.IsCompleted;
    gate.SetResult();
    return (pending, await inner);   // fix: Task.Run(...) or outer.Unwrap()
}
```

Результат — `(True, 42)`: когда внешняя задача уже завершилась, внутренняя ещё ждёт. Код `await Task.Factory.StartNew(async () => …)` ждёт только начала работы. Исправление — `Task.Run` (он разворачивает задачу сам) или `.Unwrap()`.

`TaskCreationOptions.LongRunning` просит отдельный поток вместо потока пула — для многочасового синхронного цикла, который иначе занял бы поток пула навсегда:

```csharp
// LongRunning asks for a dedicated thread instead of a pool thread.
public static Task<bool> RunsOnPoolThread(TaskCreationOptions options) =>
    Task.Factory.StartNew(() => Thread.CurrentThread.IsThreadPoolThread,
        CancellationToken.None, options, TaskScheduler.Default);
```

С `None` делегат выполняется в потоке пула (`True`), с `LongRunning` — в отдельном потоке (`False`). Для async-делегата `LongRunning` бесполезен: отдельный поток будет занят только до первого `await`.

## `Task.Yield` и синхронное завершение

`await` уже завершённой задачи не уступает управление: метод продолжает выполняться синхронно. `Task.Yield()` уступает всегда:

```csharp
// Awaiting a completed task does not yield; Task.Yield always does.
public static async Task<(bool PlainCompletedSync, bool YieldCompletedSync)> CompletedSynchronously()
{
    Task plain = Plain();
    using var release = new ManualResetEventSlim();
    Task yielded = WithYield(release);
    var result = (plain.IsCompleted, yielded.IsCompleted);
    release.Set();
    await yielded;
    return result;

    static async Task Plain() => await Task.CompletedTask;   // continues synchronously

    static async Task WithYield(ManualResetEventSlim release)
    {
        await Task.Yield();          // the caller gets control back here
        release.Wait();
    }
}
```

Результат — `(True, False)`: метод с `await Task.CompletedTask` вернул уже завершённую задачу, а метод с `Task.Yield` вернул управление вызывающему до окончания работы. `Task.Yield` нужен, когда метод вызывают из цикла, который не должен ждать его синхронную часть. Чтобы разгрузить UI-поток, он не подходит: продолжение вернётся в тот же контекст.

## Комбинаторы: ошибки, гонки, таймауты

### Ошибки `WhenAll`

`await Task.WhenAll(…)` бросает **одно** исключение, а все остальные лежат в `task.Exception.InnerExceptions`:

```csharp
public static async Task<(string Caught, string[] All)> WhenAllErrors()
{
    var a = new TaskCompletionSource();
    var b = new TaskCompletionSource();
    Task all = Task.WhenAll(a.Task, b.Task);
    b.SetException(new InvalidOperationException("b"));   // fails first
    a.SetException(new InvalidOperationException("a"));
    try
    {
        await all;
        return ("none", []);
    }
    catch (InvalidOperationException e)                   // await rethrows only one exception
    {
        return (e.Message, all.Exception!.InnerExceptions.Select(x => x.Message).ToArray());
    }
}
```

Результат — `("b", ["b", "a"])`. В .NET 11 исключения собираются в порядке завершения задач, и `await` бросает исключение задачи, которая упала первой. Документация порядок не гарантирует. Чтобы залогировать все ошибки, сохраните задачу `WhenAll` в переменную и в `catch` прочитайте `Exception.InnerExceptions`.

### Гонка через `WhenAny`

```csharp
// Race two sources, take the first, cancel the other.
public static async Task<string> Race(Func<CancellationToken, Task<string>> a, Func<CancellationToken, Task<string>> b)
{
    using var cts = new CancellationTokenSource();
    Task<string> ta = a(cts.Token), tb = b(cts.Token);
    Task<string> first = await Task.WhenAny(ta, tb);
    cts.Cancel();                        // the loser should stop
    return await first;                  // rethrows if the winner failed
}
```

`WhenAny` никогда не бросает исключение: он возвращает задачу-победителя, а `await first` уже выбросит её ошибку. Проигравшую задачу нужно отменить токеном, иначе она продолжит работать и тратить ресурсы. Тест `Race_takes_first_and_cancels_loser` проверяет, что токен проигравшего отменён.

### `WaitAsync`: ограничить ожидание

```csharp
// WaitAsync stops waiting, not the work: the task keeps running.
public static async Task<string> WithTimeout(Task<string> work, TimeSpan timeout, TimeProvider time)
{
    try { return await work.WaitAsync(timeout, time); }
    catch (TimeoutException) { return "timeout"; }
}
```

`WaitAsync(timeout)` (.NET 6) возвращает задачу, которая бросит `TimeoutException`, если исходная не успела. Исходная операция **продолжает работать**: `WaitAsync` прекращает только ожидание. Чтобы остановить саму работу, передайте ей токен с таймаутом. У `WaitAsync` есть перегрузки с `CancellationToken` и с `TimeProvider`.

## Контекст синхронизации и `ConfigureAwait`

`SynchronizationContext` решает, где выполнится код после `await`. В WPF, WinForms и MAUI контекст возвращает продолжение в поток UI. В ASP.NET Core и консольных приложениях контекста нет, и продолжения идут в пул потоков. Чтобы проверить поведение без UI, в модуле есть контекст с одним потоком — так работает поток UI:

```csharp
// A UI-like context: every continuation posted to it runs on one dedicated thread.
public sealed class SingleThreadContext : SynchronizationContext, IDisposable
{
    private readonly BlockingCollection<(SendOrPostCallback Callback, object? State)> _queue = new();
    private readonly Thread _thread;

    public SingleThreadContext()
    {
        _thread = new Thread(Pump) { IsBackground = true, Name = "single-thread-context" };
        _thread.Start();
    }

    public int ThreadId => _thread.ManagedThreadId;

    public override void Post(SendOrPostCallback d, object? state) => _queue.Add((d, state));

    public Task<T> Run<T>(Func<Task<T>> func)
    {
        var tcs = new TaskCompletionSource<T>(TaskCreationOptions.RunContinuationsAsynchronously);
        Post(async _ =>
        {
            try { tcs.SetResult(await func()); }
            catch (Exception e) { tcs.SetException(e); }
        }, null);
        return tcs.Task;
    }

    public void Dispose() => _queue.CompleteAdding();

    private void Pump()
    {
        SetSynchronizationContext(this);
        foreach (var (callback, state) in _queue.GetConsumingEnumerable()) callback(state);
    }
}
```

```csharp
// Where does the code after await run: on the context thread or on the pool?
public static Task<bool> ContinuesOnContextThread(SingleThreadContext ctx, bool continueOnCapturedContext) =>
    ctx.Run(async () =>
    {
        await Task.Delay(10).ConfigureAwait(continueOnCapturedContext);
        return Environment.CurrentManagedThreadId == ctx.ThreadId;
    });
```

С `ConfigureAwait(true)` (по умолчанию) продолжение выполнилось в потоке контекста, с `ConfigureAwait(false)` — в пуле. Библиотечный код, которому не нужен поток UI, пишет `ConfigureAwait(false)`: продолжение не ждёт занятый поток UI, и вызывающий код не попадёт во взаимоблокировку.

### Взаимоблокировка sync-over-async

```csharp
// .Result blocks the only context thread; the continuation of GetAsync needs that same thread.
public static async Task<string> SyncOverAsync(SingleThreadContext ctx, bool libraryUsesConfigureAwaitFalse, TimeSpan wait)
{
    Task<int> call = ctx.Run(() => Task.FromResult(GetAsync(libraryUsesConfigureAwaitFalse).Result));
    try { return (await call.WaitAsync(wait)).ToString(); }
    catch (TimeoutException) { return "deadlock"; }
}

private static async Task<int> GetAsync(bool configureAwaitFalse)
{
    await Task.Delay(10).ConfigureAwait(!configureAwaitFalse);
    return 42;
}
```

Если `.Result` блокирует единственный поток контекста, а продолжение `GetAsync` должно выполниться в том же потоке, оба ждут друг друга вечно: результат `"deadlock"`. С `ConfigureAwait(false)` в библиотеке продолжение уходит в пул, и вызов возвращает `"42"`. Настоящее исправление — не блокировать: `await` по всей цепочке («async all the way»). Подробно механизм разобран в [модуле 10](../10-async-await/advanced.ru.md#sync-over-async-и-deadlock).

### `ConfigureAwaitOptions` (.NET 8)

```csharp
// .NET 8: ConfigureAwaitOptions.
public static async Task<(bool Faulted, bool ForcedCompletedSync)> AwaitOptions()
{
    Task failing = Task.FromException(new InvalidOperationException("ignored"));
    await failing.ConfigureAwait(ConfigureAwaitOptions.SuppressThrowing); // no exception here

    using var release = new ManualResetEventSlim();
    Task forced = Forced(release);
    bool sync = forced.IsCompleted;
    release.Set();
    await forced;
    return (failing.IsFaulted, sync);

    static async Task Forced(ManualResetEventSlim release)
    {
        await Task.CompletedTask.ConfigureAwait(ConfigureAwaitOptions.ForceYielding); // yields anyway
        release.Wait();
    }
}
```

Результат — `(True, False)`: ошибка задачи проигнорирована без `try`, а `ForceYielding` уступил управление, хотя задача уже завершена.

| Флаг | Что делает |
|---|---|
| `None` | то же, что `ConfigureAwait(false)` |
| `ContinueOnCapturedContext` | то же, что `ConfigureAwait(true)` |
| `SuppressThrowing` | не бросать исключение задачи; только для `Task` без результата |
| `ForceYielding` | уступить управление, даже если задача уже завершена; как `Task.Yield`, но с выбором контекста |

## Отмена: таймаут, вызывающий, обратные вызовы

### Отличить таймаут от отмены вызывающим

```csharp
// Caller token + own timeout; tell the two apart afterwards.
public static async Task<string> Fetch(Func<CancellationToken, Task<string>> op, TimeSpan timeout,
    TimeProvider time, CancellationToken callerToken)
{
    using var timeoutCts = new CancellationTokenSource(timeout, time);
    using var linked = CancellationTokenSource.CreateLinkedTokenSource(callerToken, timeoutCts.Token);
    try
    {
        return await op(linked.Token);
    }
    catch (OperationCanceledException) when (timeoutCts.IsCancellationRequested && !callerToken.IsCancellationRequested)
    {
        return "timeout";
    }
}
```

Связанный источник `CreateLinkedTokenSource` отменяется, когда отменён любой из исходных токенов. После `OperationCanceledException` фильтр `when` смотрит, какой из источников сработал: свой таймаут превращается в ответ `"timeout"`, а отмена вызывающим пробрасывается дальше (`TaskCanceledException`). Конструктор `CancellationTokenSource(TimeSpan, TimeProvider)` позволяет проверить таймаут в тесте без ожидания.

### `Register`

```csharp
// Register runs the callback on Cancel (or immediately, if already canceled).
public static List<string> RegisterOrder()
{
    var log = new List<string>();
    using var cts = new CancellationTokenSource();
    using CancellationTokenRegistration r1 = cts.Token.Register(() => log.Add("first"));
    using CancellationTokenRegistration r2 = cts.Token.Register(() => log.Add("second"));
    cts.Cancel();                                       // callbacks run in reverse order
    cts.Token.Register(() => log.Add("late"));          // already canceled: runs now
    return log;
}
```

Результат — `[second, first, late]`: обратные вызовы выполняются в обратном порядке регистрации, синхронно в потоке, который вызвал `Cancel()`. Регистрация на уже отменённом токене выполняется сразу. Регистрацию нужно освобождать (`using`), иначе обратный вызов и всё, что он захватил, живут столько же, сколько источник токена.

### Типы исключений

```csharp
public static async Task<string[]> ExceptionTypes()
{
    var canceled = new CancellationToken(canceled: true);
    var names = new List<string>();
    try { await Task.Delay(1000, canceled); } catch (Exception e) { names.Add(e.GetType().Name); }
    try { canceled.ThrowIfCancellationRequested(); } catch (Exception e) { names.Add(e.GetType().Name); }
    Task notStarted = Task.Run(() => { }, canceled);   // the delegate never runs
    try { await notStarted; } catch (Exception e) { names.Add(e.GetType().Name); }
    names.Add(notStarted.Status.ToString());
    return names.ToArray();
}
```

Результат — `[TaskCanceledException, OperationCanceledException, TaskCanceledException, Canceled]`. `TaskCanceledException` — наследник `OperationCanceledException`, поэтому ловите базовый тип. `Task.Run` с уже отменённым токеном не запускает делегат вовсе, и задача сразу получает статус `Canceled`.

## Таймеры и `TimeProvider`

### `ITimer` вместо `System.Threading.Timer`

`TimeProvider.CreateTimer` (.NET 8) возвращает `ITimer` — таймер с тем же поведением, что у `System.Threading.Timer`, но подменяемый в тестах:

```csharp
// TimeProvider.CreateTimer: the testable version of System.Threading.Timer.
public sealed class Heartbeat : IDisposable
{
    private readonly ITimer _timer;
    private int _beats;

    public Heartbeat(TimeProvider time, TimeSpan period) =>
        _timer = time.CreateTimer(_ => Interlocked.Increment(ref _beats), null, period, period);

    public int Beats => Volatile.Read(ref _beats);

    public void Pause() => _timer.Change(Timeout.InfiniteTimeSpan, Timeout.InfiniteTimeSpan);

    public void Dispose() => _timer.Dispose();
}
```

Тест двигает поддельное время и проверяет число срабатываний без реального ожидания:

```csharp
[Fact]
public void Itimer_ticks_and_pauses()
{
    var time = new FakeTimeProvider();
    using var hb = new Timers.Heartbeat(time, TimeSpan.FromSeconds(1));
    time.Advance(TimeSpan.FromSeconds(3));
    Assert.Equal(3, hb.Beats);
    hb.Pause();
    time.Advance(TimeSpan.FromSeconds(3));
    Assert.Equal(3, hb.Beats);
}
```

`FakeTimeProvider` из пакета `Microsoft.Extensions.TimeProvider.Testing` выполняет обратные вызовы таймеров синхронно внутри `Advance`. Для async-кода продолжения могут понадобиться несколько шагов — в тестах модуля есть помощник `Fake.Drive`, который двигает время мелкими шагами до завершения задачи.

### `Task.Delay` и `CancellationTokenSource` с `TimeProvider`

```csharp
// Task.Delay and CancellationTokenSource accept a TimeProvider since .NET 8.
public static async Task<DateTimeOffset> RemindAt(TimeProvider time, TimeSpan after)
{
    await Task.Delay(after, time);
    return time.GetUtcNow();
}
```

С `FakeTimeProvider`, стоящим на 1 января 2026, `RemindAt(time, 1 час)` завершается ровно после `Advance(1 час)` и возвращает `01:00`. С .NET 8 провайдер времени принимают `Task.Delay`, `WaitAsync`, `CancellationTokenSource` и `PeriodicTimer`.

### `System.Timers.Timer`

```csharp
// System.Timers.Timer: an event-based wrapper; AutoReset=false fires once.
public static async Task<int> SystemTimersOnce()
{
    int fired = 0;
    var done = new TaskCompletionSource();
    using var timer = new System.Timers.Timer(TimeSpan.FromMilliseconds(20)) { AutoReset = false };
    timer.Elapsed += (_, _) => { Interlocked.Increment(ref fired); done.TrySetResult(); };
    timer.Start();
    await done.Task.WaitAsync(TimeSpan.FromSeconds(5));
    await Task.Delay(100);                 // would a second tick come? With AutoReset=false, no
    return fired;
}
```

С `AutoReset = false` событие срабатывает один раз (`1`). Особенности: обработчик `Elapsed` выполняется в пуле потоков и может перекрываться с предыдущим вызовом; исключение в обработчике **поглощается** — проверено в [экспертной теории](expert.ru.md#systemtimerstimer-глотает-исключения); `SynchronizingObject` переносит вызов в поток UI. В новом коде берите `PeriodicTimer`.

### Как выбрать таймер

| Свойство | `PeriodicTimer` | `System.Threading.Timer` / `ITimer` | `System.Timers.Timer` |
|---|---|---|---|
| модель | `await` в цикле | callback | событие |
| перекрытие тел | нет: следующий тик ждут после тела | да, если callback дольше периода | да |
| пропущенные тики | не копятся: ждёт не больше одного | callback на каждый тик | событие на каждый тик |
| исключение в теле | в вашем `async`-методе | необработанное: завершает процесс | поглощается |
| остановка | `Dispose()` или отмена токена | `Change(Infinite, Infinite)`, `Dispose()` | `Stop()`, `Dispose()` |
| `TimeProvider` | да | `TimeProvider.CreateTimer` | нет |

## Асинхронные потоки глубже

### LINQ

С .NET 10 операторы LINQ для `IAsyncEnumerable<T>` входят в платформу (`System.Linq.AsyncEnumerable`), отдельный пакет `System.Linq.Async` больше не нужен:

```csharp
// .NET 10: LINQ over IAsyncEnumerable is part of the framework.
public static ValueTask<List<int>> EvenSquares(int count) =>
    Pages(count).Where(p => p % 2 == 0).Select(p => p * p).ToListAsync();
```

`EvenSquares(6)` возвращает `[4, 16, 36]`. Есть `Where`, `Select`, `Take`, `ToListAsync`, `FirstAsync`, `CountAsync` и остальные операторы, в том числе асинхронные версии с `ValueTask`-делегатами.

### Отмена потока

```csharp
// WithCancellation passes a token to a stream obtained elsewhere.
public static async Task<int> CountUntilCanceled(IAsyncEnumerable<int> source, CancellationTokenSource cts, int cancelAfter)
{
    int n = 0;
    try
    {
        await foreach (int _ in source.WithCancellation(cts.Token))
            if (++n == cancelAfter) cts.Cancel();
    }
    catch (OperationCanceledException) { }
    return n;
}
```

Параметр с атрибутом `[EnumeratorCancellation]` получает токен, переданный через `WithCancellation`, — даже если поток создали без токена. `CountUntilCanceled` отменяет перебор после трёх элементов и возвращает `3`. `ConfigureAwait(false)` для потоков тоже есть: `await foreach (var x in source.ConfigureAwait(false))`.

`ToBlockingEnumerable()` превращает асинхронный поток в обычный `IEnumerable<T>`, блокируя поток на каждом элементе. Это та же блокировка, что `.Result`, — только для перехода в синхронный код, который нельзя переписать.

## Ограничение параллелизма вручную

`Parallel.ForEachAsync` подходит не всегда: иногда нужен результат каждой операции или общий лимит для разных мест кода. Тогда помогает `SemaphoreSlim`:

```csharp
// The same limit by hand: start everything, let a semaphore admit `degree` at a time.
public static async Task<int> PeakWithSemaphore(int items, int degree)
{
    using var gate = new SemaphoreSlim(degree);
    int current = 0, peak = 0;
    await Task.WhenAll(Enumerable.Range(0, items).Select(async _ =>
    {
        await gate.WaitAsync();
        try
        {
            InterlockedMax(ref peak, Interlocked.Increment(ref current));
            await Task.Delay(5);
            Interlocked.Decrement(ref current);
        }
        finally { gate.Release(); }
    }));
    return peak;
}
```

Пиковая параллельность — не больше 4, как и с `ForEachAsync`. Разница: здесь все задачи создаются сразу и ждут семафор, а `ForEachAsync` создаёт не больше `degree` рабочих задач и раздаёт им элементы. Для миллиона элементов это важно: миллион ожидающих задач — это память. Подробно о `SemaphoreSlim` — в [модуле 18a](../18a-synchronization-primitives/basics.ru.md).

## Лучшие практики

- `async` по всей цепочке: никаких `.Result`, `.Wait()`, `GetAwaiter().GetResult()` в коде, который может быть асинхронным.
- `CancellationToken` последним параметром у каждого долгого метода и передача его вниз.
- `ConfigureAwait(false)` в библиотеках; в приложениях ASP.NET Core он не нужен.
- `Task` по умолчанию, `ValueTask` — по замеру; `ValueTask` ждут сразу и один раз.
- `PeriodicTimer` для периодической работы; таймер в поле, а не в локальной переменной.
- `TimeProvider` вместо `DateTime.UtcNow` и голого `Task.Delay` — время можно подменить в тесте.
- Ограничение параллелизма для внешних вызовов: `Parallel.ForEachAsync` или `SemaphoreSlim`.
- Ни одной задачи «в никуда»: сохранить, дождаться или явно залогировать ошибку.

## Частые ошибки

| Ошибка | Последствие | Исправление |
|---|---|---|
| `Task.Factory.StartNew(async () => …)` | ждём только начала работы | `Task.Run(async () => …)` или `.Unwrap()` |
| два `await` одной `ValueTask` | `InvalidOperationException` или чужой результат | один `await` или `.AsTask()` |
| `WhenAny` без отмены проигравших | лишняя работа продолжается | общий `CancellationTokenSource`, `Cancel()` после победы |
| `WaitAsync(timeout)` вместо отмены | операция продолжает работать | токен с таймаутом для самой операции |
| `catch (TaskCanceledException)` | пропущены `OperationCanceledException` | `catch (OperationCanceledException)` |
| `new Timer(async _ => …)` | `async void`: исключение завершает процесс, вызовы перекрываются | `PeriodicTimer` в async-цикле |
| `await foreach` по потоку без токена | перебор нельзя остановить | `[EnumeratorCancellation]` и `WithCancellation` |
| `Task.WhenAll` по миллиону элементов | миллион задач в памяти, перегрузка сервиса | `Parallel.ForEachAsync` с лимитом |

## Сравнение с другими треками

| Вопрос | C# / .NET | JavaScript | Python asyncio | Rust (Tokio) | Go |
|---|---|---|---|---|---|
| Единица асинхронности | `Task` (горячая) | `Promise` (горячий) | корутина (холодная) + `Task` | `Future` (холодная, ленивая) | горутина |
| Где выполняется продолжение | пул потоков или контекст | один поток, цикл событий | один поток, цикл событий | рабочие потоки runtime | планировщик Go |
| Ждать все | `Task.WhenAll` | `Promise.all` | `asyncio.gather`, `TaskGroup` | `join!`, `JoinSet` | `sync.WaitGroup`, `errgroup` |
| Отмена | `CancellationToken` | `AbortController` | `task.cancel()` | `drop` future, `CancellationToken` | `context.Context` |
| Периодический таймер | `PeriodicTimer` | `setInterval` | цикл с `asyncio.sleep` | `tokio::time::interval` | `time.Ticker` |

Подробнее: [JavaScript](../../../javascript/modules/12-promises-and-async-await/overview.ru.md), [Python](../../../python/modules/14-asyncio/overview.ru.md), [Rust](../../../rust/modules/13-async-and-tokio/overview.ru.md), [Go](../../../golang/modules/09-goroutines-and-channels/overview.ru.md).

## Связанные материалы

- Назад: [базовая теория](basics.ru.md)
- Дальше: [экспертная теория](expert.ru.md)
- Рядом: [10 · Async/await](../10-async-await/advanced.ru.md), [18b · Справочник механизмов синхронизации](../18b-synchronization-catalog/advanced.ru.md), [16 · Модульное тестирование](../16-testing-unit/overview.ru.md)

## Источники

- [Understanding the whys, whats, and whens of ValueTask](https://devblogs.microsoft.com/dotnet/understanding-the-whys-whats-and-whens-of-valuetask/)
- [ConfigureAwait FAQ](https://devblogs.microsoft.com/dotnet/configureawait-faq/)
- [ConfigureAwaitOptions enum](https://learn.microsoft.com/dotnet/api/system.threading.tasks.configureawaitoptions)
- [Cancellation in managed threads](https://learn.microsoft.com/dotnet/standard/threading/cancellation-in-managed-threads)
- [FakeTimeProvider class](https://learn.microsoft.com/dotnet/api/microsoft.extensions.time.testing.faketimeprovider)
- [System.Timers.Timer class](https://learn.microsoft.com/dotnet/api/system.timers.timer)
- [System.Linq.AsyncEnumerable class](https://learn.microsoft.com/dotnet/api/system.linq.asyncenumerable)
