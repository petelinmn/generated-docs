---
title: "Справочник асинхронности .NET: базовая теория"
lang: ru
track: csharp
kind: module
doc: basics
slug: 10a-async-catalog
part: 2
tags: [async-await, task, valuetask, task-combinators, synchronization-context, cancellation-token, timers, periodic-timer, time-provider, async-streams, iasyncenumerable, async-disposable]
versions: ".NET 11, C# 15"
status: verified
updated: 2026-12-22
---

# Справочник асинхронности .NET: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [10 · Async/await](../10-async-await/basics.ru.md) — `Task`, `await`, исключения, отмена · **Время:** ~2 ч

[Модуль 10](../10-async-await/overview.ru.md) объясняет, как работает `async`/`await`. Здесь собраны **все** инструменты асинхронности .NET 11: типы задач, способы запуска, комбинаторы, контексты, отмена, пять таймеров и `TimeProvider`, асинхронные потоки, асинхронное освобождение ресурсов и ограничение параллелизма. Для каждого — что это, когда брать и минимальный пример. Тонкости и сценарии — в [продвинутой теории](advanced.ru.md), внутреннее устройство и замеры — в [экспертной](expert.ru.md). Примитивы координации (`TaskCompletionSource`, `Channel<T>`, `SemaphoreSlim`) разобраны в [справочнике синхронизации](../18b-synchronization-catalog/basics.ru.md). Примеры лежат в [code/Examples](code/Examples/Ex01_TaskTypes.cs) и проверены тестами (`dotnet test` в `code/`).

## Карта инструментов

| Задача | Инструменты |
|---|---|
| Представить асинхронную операцию | `Task`, `Task<T>`, `ValueTask`, `ValueTask<T>` |
| Готовая задача без работы | `Task.CompletedTask`, `Task.FromResult`, `Task.FromException`, `Task.FromCanceled` |
| Запустить вычисление в фоне | `Task.Run`, `Task.Factory.StartNew` с `LongRunning` |
| Ждать несколько задач | `Task.WhenAll`, `Task.WhenAny`, `Task.WhenEach`, `WaitAsync` |
| Управлять продолжением | `ConfigureAwait(false)`, `ConfigureAwaitOptions`, `Task.Yield`, `SynchronizationContext`, `TaskScheduler` |
| Отменить | `CancellationToken`, `CancellationTokenSource`, `CreateLinkedTokenSource`, `Register` |
| Ждать время | `Task.Delay`, `PeriodicTimer`, `System.Threading.Timer`, `System.Timers.Timer`, `TimeProvider` и `ITimer` |
| Поток данных | `IAsyncEnumerable<T>`, `await foreach`, `System.Linq.AsyncEnumerable` |
| Освободить ресурс асинхронно | `IAsyncDisposable`, `await using` |
| Ограничить параллелизм | `Parallel.ForEachAsync`, `SemaphoreSlim` |

## Типы задач

`Task` — асинхронная операция без результата, `Task<T>` — с результатом. Это классы: каждая задача — объект в куче. `ValueTask` и `ValueTask<T>` — структуры, которые либо держат готовый результат, либо оборачивают `Task`. Они нужны, когда метод часто завершается синхронно, например при попадании в кеш (подробнее — в [продвинутой теории](advanced.ru.md#valuetask-когда-и-по-каким-правилам)).

Для случаев, когда результат уже известен, есть готовые задачи:

```csharp
public static TaskStatus[] ReadyMade() => [
    Task.CompletedTask.Status,
    Task.FromResult(42).Status,
    Task.FromException(new InvalidOperationException()).Status,
    Task.FromCanceled(new CancellationToken(canceled: true)).Status];
```

Результат — `[RanToCompletion, RanToCompletion, Faulted, Canceled]`.

| Статус | Что значит |
|---|---|
| `Created` | задача создана конструктором и не запущена («холодная») |
| `WaitingForActivation` | задача async-метода или обещание: ждёт события, никто её не «запускает» |
| `WaitingToRun`, `Running` | делегат стоит в очереди планировщика или выполняется |
| `WaitingForChildrenToComplete` | делегат закончил, ждёт присоединённые дочерние задачи |
| `RanToCompletion` | успешно |
| `Faulted` | исключение, оно лежит в `task.Exception` |
| `Canceled` | отменена |

```csharp
public static async Task<TaskStatus[]> Lifecycle()
{
    var gate = new TaskCompletionSource();
    Task running = Task.Run(async () => await gate.Task);
    TaskStatus before = running.Status;    // WaitingForActivation or Running
    gate.SetResult();
    await running;
    Task cold = new(() => { });            // a cold task: nobody started it
    return [before, running.Status, cold.Status];
}
```

Результат — `[WaitingForActivation, RanToCompletion, Created]`. Задачи, которые возвращают async-методы и `Task.Run`, уже «горячие»: работа идёт. Конструктор `new Task(...)` создаёт холодную задачу, которую нужно запустить через `Start()`. В прикладном коде он почти никогда не нужен.

## Запуск работы

Async-метод начинает выполняться синхронно в вызывающем потоке и возвращает задачу на первом `await` незавершённой операции. Для ввода-вывода (сеть, файлы, база) отдельный поток не нужен: пока операция идёт, ни один поток не занят.

`Task.Run` отправляет вычисление в пул потоков. Это нужно для работы, которая занимает процессор, чтобы не блокировать UI или поток запроса:

```csharp
// CPU-bound work off the caller's thread; Task.Run unwraps async lambdas.
public static Task<long> SumAsync(int n) => Task.Run(() =>
{
    long sum = 0;
    for (int i = 1; i <= n; i++) sum += i;
    return sum;
});
```

`SumAsync(100)` возвращает `5050`. Не оборачивайте в `Task.Run` асинхронный ввод-вывод (`Task.Run(() => httpClient.GetAsync(url))`): поток пула займётся только тем, что запустит операцию. Поток лучше не занимать вовсе: метод уже асинхронный.

## Ожидание нескольких задач

`Task.WhenAll` ждёт все задачи и возвращает результаты в том порядке, в каком задачи были переданы:

```csharp
public static async Task<int[]> LoadAll(IEnumerable<int> ids) =>
    await Task.WhenAll(ids.Select(async id => { await Task.Yield(); return id * 10; }));
```

`LoadAll([1, 2, 3])` возвращает `[10, 20, 30]`. Все три операции идут одновременно, общее время — время самой долгой.

`Task.WhenEach` (.NET 9) отдаёт задачи по мере завершения — удобно показывать результаты, не дожидаясь самого медленного:

```csharp
// .NET 9: handle tasks in completion order, not in start order.
public static async Task<List<string>> InCompletionOrder(params Task<string>[] tasks)
{
    var order = new List<string>();
    await foreach (Task<string> t in Task.WhenEach(tasks))
        order.Add(await t);
    return order;
}
```

Если вторая задача завершилась раньше первой, порядок в списке — сначала вторая. `Task.WhenAny` возвращает первую завершившуюся задачу; на нём строят гонки и таймауты ([продвинутая теория](advanced.ru.md#комбинаторы-ошибки-гонки-таймауты)).

| Комбинатор | Возвращает | Когда |
|---|---|---|
| `WhenAll` | задачу, которая завершится после всех | независимые операции: загрузить всё параллельно |
| `WhenAny` | первую завершившуюся задачу | гонка реплик, таймаут, «кто быстрее» |
| `WhenEach` | `IAsyncEnumerable<Task<T>>` в порядке завершения | обрабатывать результаты по мере готовности |
| `task.WaitAsync(timeout)` | задачу, которая бросит `TimeoutException` | ограничить время ожидания чужой задачи |

## Отмена

Отмена в .NET кооперативная: вызывающий код просит остановиться через `CancellationToken`, а операция сама проверяет токен и останавливается. Токен даёт `CancellationTokenSource`:

```csharp
public static int CountUntilCanceled(CancellationToken token, int max)
{
    int i = 0;
    for (; i < max; i++)
    {
        if (token.IsCancellationRequested) break;   // polling: no exception
    }
    return i;
}
```

С отменённым токеном цикл сразу выходит, `CountUntilCanceled(canceled, 100)` возвращает `0`. Опрос `IsCancellationRequested` подходит, когда нужно остановиться без исключения. Обычно же вызывают `token.ThrowIfCancellationRequested()` или передают токен дальше — в `Task.Delay`, `HttpClient`, `DbCommand`, и они бросают `OperationCanceledException`.

Правила:

- принимайте `CancellationToken` последним параметром каждого асинхронного метода, который может долго работать;
- передавайте его во все вызовы ниже;
- `CancellationTokenSource` — `IDisposable`, создавайте его в `using`;
- таймаут — конструктор `new CancellationTokenSource(TimeSpan)` или `CancelAfter`.

## Таймеры

В .NET пять таймеров. Для нового кода нужны два: `Task.Delay` для одной паузы и `PeriodicTimer` для повторяющейся работы.

| Таймер | Как работает | Когда брать |
|---|---|---|
| `Task.Delay` | задача, которая завершится через заданное время | одна пауза в async-коде: повтор, ожидание |
| `PeriodicTimer` (.NET 6) | `await timer.WaitForNextTickAsync()` в цикле | периодическая работа в async-коде; тело не перекрывается само с собой |
| `System.Threading.Timer` | callback в пуле потоков по расписанию | низкоуровневый таймер без async; callback может перекрываться |
| `System.Timers.Timer` | событие `Elapsed`, `AutoReset`, `SynchronizingObject` | старый код, компоненты; глотает исключения обработчика |
| UI-таймеры (`DispatcherTimer`, `System.Windows.Forms.Timer`) | событие в потоке UI | обновление интерфейса в WPF и WinForms |

`PeriodicTimer` в цикле ждёт следующий тик, а тело выполняется между ожиданиями:

```csharp
// One tick at a time: a slow body never runs concurrently with itself.
public static async Task<int> PollUntil(Func<bool> done, TimeSpan period, TimeProvider time, CancellationToken ct = default)
{
    using var timer = new PeriodicTimer(period, time);
    int ticks = 0;
    while (await timer.WaitForNextTickAsync(ct))
    {
        ticks++;
        if (done()) break;
    }
    return ticks;
}
```

Параметр `TimeProvider` (.NET 8) — абстракция времени. В рабочем коде передают `TimeProvider.System`, а в тестах — `FakeTimeProvider`, у которого время двигается вручную. Тест модуля прогоняет три тика за доли секунды, без реального ожидания ([продвинутая теория](advanced.ru.md#таймеры-и-timeprovider)).

## Асинхронные потоки

`IAsyncEnumerable<T>` — последовательность, элементы которой приходят асинхронно: страницы API, строки из базы, сообщения из очереди. Её производят методом с `yield return` и `await`, а потребляют через `await foreach`:

```csharp
// Pages are fetched lazily: nothing runs until someone enumerates.
public static async IAsyncEnumerable<int> Pages(int count, Action<int>? onFetch = null,
    [EnumeratorCancellation] CancellationToken ct = default)
{
    for (int page = 1; page <= count; page++)
    {
        ct.ThrowIfCancellationRequested();
        await Task.Yield();                // pretend I/O
        onFetch?.Invoke(page);
        yield return page;
    }
}
```

```csharp
public static async Task<int> SumFirst(int take)
{
    int sum = 0, n = 0;
    await foreach (int page in Pages(100))
    {
        sum += page;
        if (++n == take) break;            // break disposes the enumerator: no more fetches
    }
    return sum;
}
```

`SumFirst(3)` возвращает `6`: после третьей страницы `break` останавливает перебор, и четвёртая страница не загружается. Поток ленив: пока никто не начал перебор, метод не выполняется вовсе.

## Асинхронное освобождение ресурсов

Если освобождение ресурса требует ввода-вывода (сбросить буфер, закрыть соединение), тип реализует `IAsyncDisposable`, а вызывающий код пишет `await using`:

```csharp
public sealed class Connection(string name, List<string> log) : IAsyncDisposable, IDisposable
{
    public async ValueTask DisposeAsync()
    {
        await Task.Yield();                    // flush buffers, send "goodbye"
        log.Add($"{name}: async dispose");
    }

    public void Dispose() => log.Add($"{name}: sync dispose");
}
```

```csharp
public static async Task<List<string>> Order()
{
    var log = new List<string>();
    await using (var a = new Connection("a", log))
    await using (var b = new Connection("b", log))
    {
        log.Add("work");
    }                                      // disposed in reverse order: b, then a
    using (var c = new Connection("c", log)) { }   // plain using calls Dispose()
    return log;
}
```

Результат — `[work, b: async dispose, a: async dispose, c: sync dispose]`: ресурсы освобождаются в обратном порядке, а обычный `using` вызывает синхронный `Dispose`. Если тип реализует оба интерфейса, в асинхронном коде нужен `await using`.

## Ограничение параллелизма

Запустить тысячу запросов через `WhenAll` сразу — значит перегрузить сервер или исчерпать соединения. `Parallel.ForEachAsync` (.NET 6) обрабатывает коллекцию асинхронно, но не больше заданного числа элементов одновременно:

```csharp
public static async Task<int> PeakWithForEachAsync(int items, int degree)
{
    int current = 0, peak = 0;
    await Parallel.ForEachAsync(Enumerable.Range(0, items),
        new ParallelOptions { MaxDegreeOfParallelism = degree },
        async (_, ct) =>
        {
            int now = Interlocked.Increment(ref current);
            InterlockedMax(ref peak, now);
            await Task.Delay(5, ct);
            Interlocked.Decrement(ref current);
        });
    return peak;
}
```

Для 40 элементов и `MaxDegreeOfParallelism = 4` одновременно работают не больше 4. Без параметра степень параллелизма равна числу ядер процессора.

## Какой инструмент выбрать

| Нужно | Берите | Не берите |
|---|---|---|
| вычисление, не блокирующее UI или запрос | `Task.Run` | `Task.Factory.StartNew` без причины |
| асинхронный ввод-вывод | async-метод библиотеки (`GetAsync`, `ReadAsync`) | `Task.Run` поверх синхронного вызова |
| несколько независимых операций | `Task.WhenAll` | `await` по очереди |
| результаты по мере готовности | `Task.WhenEach` | цикл с `WhenAny` и удалением из списка |
| пауза | `await Task.Delay(t, ct)` | `Thread.Sleep` в async-коде |
| периодическая работа | `PeriodicTimer` | `System.Threading.Timer` с async-лямбдой |
| ограничить время | `CancellationTokenSource(timeout)` или `WaitAsync` | `Task.WhenAny` с `Task.Delay` вручную |
| поток данных из API или базы | `IAsyncEnumerable<T>` | `Task<List<T>>` для больших объёмов |
| N операций, но не больше K одновременно | `Parallel.ForEachAsync` | `WhenAll` по всей коллекции |
| тестируемое время | `TimeProvider` | `DateTime.UtcNow` и `Task.Delay` без провайдера |

## Ошибки новичка

- **`.Result` и `.Wait()` в async-коде.** Блокируют поток, а в контексте UI или старом ASP.NET приводят к взаимоблокировке. Только `await`.
- **`async void`.** Исключение из такого метода нельзя поймать снаружи, и оно завершает процесс. `async void` допустим только для обработчиков событий.
- **Последовательные `await` для независимых операций.** Три запроса по 100 мс — 300 мс вместо 100. Запустите все, затем `WhenAll`.
- **Нет `CancellationToken`.** Операцию нельзя остановить, когда пользователь ушёл или запрос отменён.
- **`Thread.Sleep` вместо `Task.Delay`.** Блокирует поток пула на всё время паузы.
- **Таймер без ссылки.** `new Timer(...)` в локальной переменной сборщик мусора уничтожит, и таймер остановится ([подвох](expert.ru.md#таймер-без-ссылки-останавливается)).

## Связанные материалы

- Пререквизиты: [10 · Async/await](../10-async-await/basics.ru.md)
- Дальше: [продвинутая теория](advanced.ru.md)
- Рядом: [18b · Справочник механизмов синхронизации](../18b-synchronization-catalog/basics.ru.md) — `TaskCompletionSource`, `Channel<T>`, `AsyncLocal<T>`, [18a · Примитивы синхронизации](../18a-synchronization-primitives/basics.ru.md) — `SemaphoreSlim`, [09a · Дата и время](../09a-date-and-time/basics.ru.md) — `TimeProvider`
- Аналоги: [Python: asyncio](../../../python/modules/14-asyncio/overview.ru.md), [JavaScript: промисы и async/await](../../../javascript/modules/12-promises-and-async-await/overview.ru.md), [Rust: async и Tokio](../../../rust/modules/13-async-and-tokio/overview.ru.md), [Go: горутины и каналы](../../../golang/modules/09-goroutines-and-channels/overview.ru.md)

## Источники

- [Task-based asynchronous pattern (TAP)](https://learn.microsoft.com/dotnet/standard/asynchronous-programming-patterns/task-based-asynchronous-pattern-tap)
- [Task.WhenEach method](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task.wheneach)
- [Timers in .NET](https://learn.microsoft.com/dotnet/standard/threading/timers)
- [PeriodicTimer class](https://learn.microsoft.com/dotnet/api/system.threading.periodictimer)
- [TimeProvider class](https://learn.microsoft.com/dotnet/api/system.timeprovider)
- [Generate and consume async streams](https://learn.microsoft.com/dotnet/csharp/asynchronous-programming/generate-consume-asynchronous-stream)
- [Implement a DisposeAsync method](https://learn.microsoft.com/dotnet/standard/garbage-collection/implementing-disposeasync)
- [Parallel.ForEachAsync method](https://learn.microsoft.com/dotnet/api/system.threading.tasks.parallel.foreachasync)
