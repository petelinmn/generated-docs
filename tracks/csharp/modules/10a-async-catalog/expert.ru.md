---
title: "Справочник асинхронности .NET: экспертная теория"
lang: ru
track: csharp
kind: module
doc: expert
slug: 10a-async-catalog
part: 2
tags: [async-await, task, valuetask, ivaluetasksource, async-state-machine, async-method-builder, synchronization-context, timers, periodic-timer, time-provider, async-streams]
versions: ".NET 11, C# 15"
status: draft
updated: 2026-12-20
---

# Справочник асинхронности .NET: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md), [10 · Async/await: экспертная теория](../10-async-await/expert.ru.md) · **Время:** ~4 ч

Как устроены машина состояний и её builder, кешированные задачи, шаблон awaiter, `IValueTaskSource` и пуловый builder, таймеры; сколько стоит каждая операция; справочник API, флагов и исключений; подвохи с проверенным выводом; code review; вопросы с собеседований. Числа получены на .NET 11.0.1, x64, Windows 11, сборка Release.

## Под капотом

### Машина состояний

Компилятор превращает async-метод во вложенный тип, реализующий `IAsyncStateMachine`, и метод-заглушку, которая создаёт его и вызывает `MoveNext()`. Общая схема преобразования — в [модуле 10](../10-async-await/expert.ru.md#как-компилятор-превращает-async-метод). Здесь — что видно через рефлексию:

```csharp
public static async Task<int> TwoAwaits()
{
    await Task.Yield();
    await Task.Yield();
    return 1;
}

// The compiler emits a nested type implementing IAsyncStateMachine.
public static (bool IsValueType, string[] Fields) StateMachineOf(string method)
{
    Type sm = typeof(AsyncInternals).GetMethod(method)!.GetCustomAttribute<AsyncStateMachineAttribute>()!.StateMachineType;
    string[] fields = sm.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
        .Select(f => f.Name).Order(StringComparer.Ordinal).ToArray();
    return (sm.IsValueType, fields);
}
```

Для `TwoAwaits` результат — поля `<>1__state`, `<>t__builder`, `<>u__1`:

| Поле | Назначение |
|---|---|
| `<>1__state` | где остановился метод: `-1` — выполняется, `0`, `1`, … — номер точки `await`, `-2` — завершён |
| `<>t__builder` | builder (`AsyncTaskMethodBuilder<int>`): создаёт задачу и завершает её |
| `<>u__1` | awaiter незавершённой операции; один слот на каждый тип awaiter в методе |
| `<>s__N`, `<x>5__N` | локальные переменные и временные значения, живые после `await` (в этом методе их нет) |

В сборке Release машина состояний — **структура**, в Debug — **класс** (для Edit and Continue): тест `State_machine_shape` проверяет оба варианта через `#if DEBUG`. Поэтому замеры выделений нужно делать только в Release.

### Builder и коробка

Пока метод выполняется синхронно, структура машины живёт на стеке. На первом `await` незавершённой операции builder упаковывает её в объект `AsyncStateMachineBox<TStateMachine>`, который одновременно является задачей `Task<T>`, возвращаемой вызывающему. Это одно выделение на весь вызов, сколько бы `await` ни было потом: для `TwoAwaits` — 96 байт.

| Как завершился async-метод | Что выделено (Release) |
|---|---|
| синхронно, `Task` без результата | ничего: `Task.CompletedTask` |
| синхронно, `Task<T>` с кешируемым результатом | ничего: кешированная задача |
| синхронно, `Task<int>` со значением 500 | `Task<int>`, 72 байта |
| асинхронно | коробка машины состояний, 96 байт для `TwoAwaits` |
| синхронно, `ValueTask<T>` | ничего: результат внутри структуры |

### Кешированные задачи

```csharp
// An async method that finishes synchronously returns a cached task for some values.
public static async Task<int> Sync(int value) { await Task.CompletedTask; return value; }

public static bool SameTaskTwice(int value) => ReferenceEquals(Sync(value), Sync(value));
```

| Результат | Одна и та же задача при двух вызовах |
|---|---|
| `int` от `-1` до `8` | да |
| `int` `-2`, `9`, `500` | нет |
| `bool` (`true`, `false`) | да |
| `null` для ссылочного типа | да |
| `Task` без результата | да (`Task.CompletedTask`) |

Кеш есть внутри `AsyncTaskMethodBuilder<T>`. `Task.FromResult` использует его только для части типов, поэтому стабильность ссылки не стоит закладывать в логику.

```csharp
public static long BytesPerCall(Func<Task> call, int iterations = 1000)
{
    call().GetAwaiter().GetResult();       // warm up
    long before = GC.GetAllocatedBytesForCurrentThread();
    for (int i = 0; i < iterations; i++) call().GetAwaiter().GetResult();
    return (GC.GetAllocatedBytesForCurrentThread() - before) / iterations;
}
```

### Шаблон awaiter

`await x` компилируется не через интерфейс, а по шаблону: у `x` должен быть метод `GetAwaiter()` (можно методом расширения), а у awaiter — `IsCompleted`, `GetResult()` и `OnCompleted(Action)` из `INotifyCompletion`. Если awaiter реализует `ICriticalNotifyCompletion`, builder вызывает `UnsafeOnCompleted`, не захватывая `ExecutionContext` второй раз. Поэтому ожидать можно что угодно:

```csharp
// Anything with GetAwaiter() can be awaited — even a TimeSpan.
public static class TimeSpanAwaiterExtensions
{
    public static TaskAwaiter GetAwaiter(this TimeSpan delay) => Task.Delay(delay).GetAwaiter();
}
```

```csharp
public static async Task<bool> AwaitTimeSpan()
{
    await TimeSpan.FromMilliseconds(1);
    return true;
}
```

`await TimeSpan.FromMilliseconds(1)` компилируется и ждёт — в Windows около 10–15 мс из-за разрешения таймера. Логика сгенерированного кода такая: `IsCompleted` → если `true`, сразу `GetResult()` (синхронный путь); иначе сохранить awaiter в поле, записать номер состояния, вызвать `AwaitUnsafeOnCompleted` и вернуть управление.

### `IValueTaskSource`

`ValueTask` может обернуть не только `Task`, но и любой объект с интерфейсом `IValueTaskSource`. Такой объект переиспользуют: одна операция завершилась — тот же объект обслуживает следующую. Так устроены `Socket.ReceiveAsync`, `PipeReader.ReadAsync` и `Channel<T>.Reader.ReadAsync`. Реализацию упрощает структура `ManualResetValueTaskSourceCore<T>`:

```csharp
// One reusable source: every WaitAsync returns a ValueTask over the same object, so a wait allocates nothing.
public sealed class ReusableSignal : IValueTaskSource
{
    private ManualResetValueTaskSourceCore<bool> _core = new() { RunContinuationsAsynchronously = true };

    public ValueTask WaitAsync() => new(this, _core.Version);

    public void Set() => _core.SetResult(true);

    void IValueTaskSource.GetResult(short token)
    {
        _core.GetResult(token);
        _core.Reset();                         // ready for the next WaitAsync
    }

    ValueTaskSourceStatus IValueTaskSource.GetStatus(short token) => _core.GetStatus(token);

    void IValueTaskSource.OnCompleted(Action<object?> continuation, object? state, short token,
        ValueTaskSourceOnCompletedFlags flags) => _core.OnCompleted(continuation, state, token, flags);
}
```

`Version` — номер текущей операции. `ValueTask` хранит его как `token`, и если код обратится к источнику со старым номером (второй `await`), ядро бросит `InvalidOperationException`. Именно поэтому `ValueTask` нельзя ждать дважды. Замер: ожидание и установка `ReusableSignal` — 74 нс и 0 байт, такая же пара с `TaskCompletionSource` — 75 нс и 88 байт.

### Пуловый builder

Атрибут `[AsyncMethodBuilder]` заменяет builder метода. `PoolingAsyncValueTaskMethodBuilder<T>` (.NET 6) берёт коробку машины состояний из пула вместо нового объекта:

```csharp
// The state machine box is taken from a pool instead of being allocated per call.
[AsyncMethodBuilder(typeof(PoolingAsyncValueTaskMethodBuilder<>))]
public static async ValueTask<int> PooledAsync(int x)
{
    await Task.Yield();
    return x + 1;
}

public static async ValueTask<int> RegularAsync(int x)
{
    await Task.Yield();
    return x + 1;
}
```

В замере с обёрткой-лямбдой обычный `async ValueTask<int>` с `Task.Yield` выделил 205 байт на вызов, пуловый — 101: коробка машины состояний не выделяется. Но время выросло с 1,7 до 2,7 мкс: у пула своя цена. Пуловый builder оправдан, только если замер показывает давление на сборщик мусора, и только для `ValueTask`, который ждут ровно один раз.

### `ExecutionContext`

На каждом `await` builder захватывает `ExecutionContext` — контейнер `AsyncLocal<T>`, культуры и контекста безопасности — и восстанавливает его в продолжении. Если значения `AsyncLocal` не менялись, захват стоит одну проверку ссылки. Как значения `AsyncLocal` текут в вызываемые методы и почему не возвращаются обратно, разобрано в [справочнике синхронизации](../18b-synchronization-catalog/advanced.ru.md#данные-логического-потока-asynclocalt). `ExecutionContext.SuppressFlow()` отключает перенос, например для фоновых таймеров, которым не нужны данные запроса.

### Таймеры внутри

`Task.Delay`, `System.Threading.Timer`, `PeriodicTimer`, `System.Timers.Timer` и `CancellationTokenSource` с таймаутом построены на одной очереди таймеров runtime (`TimerQueue`), которую обслуживает один нативный таймер. Точность ограничена разрешением системного таймера: в Windows по умолчанию 15,6 мс. Замер: `Task.Delay(1)`, `Delay(5)` и `Delay(15)` длились по 15,6–16,7 мс, `Delay(16)` — 30 мс, `Delay(50)` — 62 мс.

> ⚠️ Проверить: в .NET Core очередей таймеров несколько (по числу процессоров), чтобы уменьшить конкуренцию за блокировку; описание основано на исходном коде runtime и может меняться между версиями.

Очередь хранит внутренний объект таймера, а не сам `Timer`. Когда на `Timer` не остаётся ссылок, сборщик мусора собирает его, финализатор останавливает внутренний таймер, и тики прекращаются ([подвох](#таймер-без-ссылки-останавливается)).

### Стоимость

Замеры: от 40 до 1 миллиона итераций после прогрева; память — `GC.GetTotalAllocatedBytes(precise: true)` на одну итерацию.

| Операция | Время | Выделено |
|---|---|---|
| `await` async-метода, завершённого синхронно (`Task`) | 36 нс | 0 |
| то же, `Task<int>` со значением 500 | 46 нс | 72 Б |
| async-метод с двумя `Task.Yield` | 1,9 мкс | 96 Б |
| попадание в кеш: `ValueTask<string>` / `Task.FromResult` | 44 / 80 нс | 0 / 72 Б |
| `await Task.Run(() => {})` | 1,5 мкс | 64 Б |
| `await Task.Yield()` | 1,3 мкс | 96 Б |
| ожидание + установка: `ReusableSignal` / `TaskCompletionSource` | 74 / 75 нс | 0 / 88 Б |
| `new CancellationTokenSource()` + `Dispose` | 23 нс | 48 Б |
| то же с таймаутом | 150 нс | 144 Б |
| `CreateLinkedTokenSource` + `Dispose` | 77 нс | 64 Б |
| `token.Register` + `Dispose` | 74 нс | 0 |
| `Task.WhenAll` по 100 завершённым задачам | 2,2 мкс | 112 Б |
| `new Timer` + `Dispose` / `new PeriodicTimer` + `Dispose` | 175 / 221 нс | 144 / 224 Б |
| `Task.Delay(1)` фактически | 15,6 мс | 169 Б |

Главные выводы: синхронный путь async-метода почти бесплатен; асинхронный стоит микросекунды из-за перехода в пул потоков; таймеры точны только до 15,6 мс в Windows.

## Справочник

### `Task`: статические члены

| Член | Назначение |
|---|---|
| `Run` | вычисление в пуле потоков; разворачивает async-делегат |
| `Delay` | задача, завершающаяся через время; перегрузки с токеном и `TimeProvider` |
| `WhenAll`, `WhenAny`, `WhenEach` (.NET 9) | комбинаторы; перегрузки с `params ReadOnlySpan<Task>` (.NET 9) |
| `FromResult`, `FromException`, `FromCanceled`, `CompletedTask` | готовые задачи |
| `Yield` | awaitable, который всегда уступает управление |
| `Factory` | `TaskFactory`: `StartNew`, `FromAsync` (обёртка старого шаблона `Begin`/`End`) |
| `WaitAll`, `WaitAny` | блокирующее ожидание — только в синхронном коде |
| `CurrentId` | номер текущей задачи (отладка) |

### `Task`: члены экземпляра

| Член | Назначение |
|---|---|
| `Status`, `IsCompleted`, `IsCompletedSuccessfully`, `IsFaulted`, `IsCanceled` | состояние |
| `Exception` | `AggregateException` со всеми ошибками или `null` |
| `Result` (`Task<T>`) | результат с блокировкой; ошибки в `AggregateException` |
| `GetAwaiter()` | awaiter для `await`; `GetAwaiter().GetResult()` бросает исходное исключение |
| `ConfigureAwait(bool)`, `ConfigureAwait(ConfigureAwaitOptions)` | где продолжить, бросать ли исключение |
| `WaitAsync(timeout / token / TimeProvider)` (.NET 6) | ограничить ожидание |
| `ContinueWith(…, TaskContinuationOptions)` | продолжение без `await`; в прикладном коде почти не нужно |
| `Wait()` | блокирующее ожидание |
| `AsyncState`, `Id`, `CreationOptions` | служебные |

### `TaskCreationOptions`

| Флаг | Что делает |
|---|---|
| `None` | по умолчанию |
| `LongRunning` | отдельный поток вместо пула |
| `PreferFairness` | очередь FIFO в глобальной очереди пула, а не в локальной очереди потока |
| `RunContinuationsAsynchronously` | продолжения никогда не выполняются синхронно в потоке, завершившем задачу |
| `AttachedToParent`, `DenyChildAttach` | дочерние задачи (`Task.Run` запрещает присоединение) |
| `HideScheduler` | внутри задачи `TaskScheduler.Current` выглядит как `Default` |

`TaskContinuationOptions` для `ContinueWith` добавляет условия (`OnlyOnRanToCompletion`, `OnlyOnFaulted`, `OnlyOnCanceled`, `NotOn…`), `ExecuteSynchronously` и `LazyCancellation`.

### Исключения и поведение

| Ситуация | Что происходит (.NET 11) |
|---|---|
| `await` задачи с ошибкой | бросается исходное исключение (первое из `InnerExceptions`) |
| `task.Wait()`, `task.Result` | `AggregateException` со всеми ошибками |
| `task.GetAwaiter().GetResult()` | исходное исключение без обёртки |
| `await` отменённой задачи | `TaskCanceledException` (наследник `OperationCanceledException`) |
| `token.ThrowIfCancellationRequested()` | `OperationCanceledException` |
| `WaitAsync(timeout)` не дождался | `TimeoutException` |
| второй `await` пуловой `ValueTask` | `InvalidOperationException: Operation is not valid due to the current state of the object.` |
| `GetAwaiter().GetResult()` на незавершённой пуловой `ValueTask` | `InvalidOperationException` |
| исключение в `async void` | необработанное исключение в пуле: процесс завершается |
| исключение в callback `System.Threading.Timer` | процесс завершается |
| исключение в `Elapsed` у `System.Timers.Timer` | поглощается, таймер работает дальше |
| ошибка задачи, которую никто не ждал | после сборки мусора — событие `TaskScheduler.UnobservedTaskException`; процесс не завершается |

### Версии

| Возможность | Версия |
|---|---|
| `ValueTask`, `IAsyncEnumerable`, `IAsyncDisposable`, `await foreach`, `await using` | .NET Core 3.0 / C# 8 |
| `PeriodicTimer`, `WaitAsync`, `Parallel.ForEachAsync`, `PoolingAsyncValueTaskMethodBuilder` | .NET 6 |
| `TimeProvider`, `ITimer`, `ConfigureAwaitOptions` | .NET 8 |
| `Task.WhenEach`, `params ReadOnlySpan<Task>` в комбинаторах | .NET 9 |
| `System.Linq.AsyncEnumerable` в платформе | .NET 10 |

## Подвохи

### Таймер без ссылки останавливается

```csharp
int ticks = 0;
void StartUnrooted() { new Timer(_ => Interlocked.Increment(ref ticks), null, 0, 10); }
StartUnrooted(); await Task.Delay(100); int before = ticks; GC.Collect(); GC.WaitForPendingFinalizers(); GC.Collect(); await Task.Delay(300); Console.WriteLine($"unrooted timer ticks: before GC {before}, 300ms after GC {ticks - before}");
```

Вывод: `unrooted timer ticks: before GC 8, 300ms after GC 0` — и в Release, и в Debug. На таймер никто не ссылается, сборщик мусора его собирает, и тики прекращаются. Храните таймер в поле объекта, который живёт столько же, сколько работа.

### `System.Timers.Timer` глотает исключения

```csharp
var st = new System.Timers.Timer(10) { AutoReset = false }; int afterThrow = 0; st.Elapsed += (_, _) => { afterThrow = 1; throw new InvalidOperationException("boom"); }; st.Start(); await Task.Delay(200); Console.WriteLine($"System.Timers.Timer threw in Elapsed, process alive: {afterThrow}");
```

Вывод: `System.Timers.Timer threw in Elapsed, process alive: 1`. Ошибка исчезает бесследно. У `System.Threading.Timer` наоборот: исключение в callback завершает процесс (`Unhandled exception. System.InvalidOperationException: tick failed`).

### `async void` завершает процесс

```csharp
async void Fire() { await Task.Yield(); throw new InvalidOperationException("boom"); }
Fire(); await Task.Delay(500); Console.WriteLine("still alive");
```

`still alive` не выводится: `Unhandled exception. System.InvalidOperationException: boom`, и процесс завершается. Исключение из `async void` после первого `await` бросается в `SynchronizationContext` или в пул потоков, где его никто не ловит. Лямбда `async _ => …`, переданная в `Timer` или в событие, тоже `async void`.

### `Task.Delay(1)` — это 15,6 мс

Минимальная пауза ограничена разрешением системного таймера. В Windows `Task.Delay(1)` длится 15,6 мс, а `Task.Delay(16)` — 30 мс. Для коротких точных интервалов `Task.Delay` не подходит; для ограничения частоты — `PeriodicTimer` или `System.Threading.RateLimiting`.

### `ValueTask` нельзя ждать дважды и нельзя блокировать

```csharp
var vt = Awaitables.PooledAsync(1); await vt; try { await vt; Console.WriteLine("second await ok"); } catch (Exception e) { Console.WriteLine("second await: " + e.GetType().Name); }
var vt2 = Awaitables.PooledAsync(1); try { vt2.GetAwaiter().GetResult(); Console.WriteLine("blocking ok"); } catch (Exception e) { Console.WriteLine("blocking GetResult: " + e.GetType().Name); }
```

Вывод: `second await: InvalidOperationException` и `blocking GetResult: InvalidOperationException`. Для `ValueTask`, обёрнутой вокруг `Task`, оба вызова сработали бы — ошибка проявится, только когда реализация перейдёт на пул.

### `.Result` бросает `AggregateException`

```csharp
try { _ = Task.FromException<int>(new InvalidOperationException("z")).Result; } catch (Exception e) { Console.WriteLine($".Result: {e.GetType().Name}"); }
try { Task.FromException<int>(new InvalidOperationException("z")).GetAwaiter().GetResult(); } catch (Exception e) { Console.WriteLine($"GetAwaiter().GetResult(): {e.GetType().Name}"); }
```

Вывод: `.Result: AggregateException` и `GetAwaiter().GetResult(): InvalidOperationException`. `catch (InvalidOperationException)` вокруг `.Result` ничего не поймает.

### Debug выделяет память даже на синхронном пути

В Debug машина состояний — класс, и любой вызов async-метода выделяет её: `Sync(5)` в Debug — 40 байт, в Release — 0. Тест `Sync_completion_allocates_only_for_uncached_results` учитывает это через `#if !DEBUG`. Профилируйте выделения только в Release.

### Ненаблюдаемая ошибка задачи не видна

```csharp
int unobserved = 0; TaskScheduler.UnobservedTaskException += (_, e) => { unobserved++; e.SetObserved(); };
void Fire() { _ = Task.Run(() => throw new InvalidOperationException("lost")); }
Fire(); await Task.Delay(100); GC.Collect(); GC.WaitForPendingFinalizers(); GC.Collect(); await Task.Delay(50); Console.WriteLine($"unobserved events: {unobserved}");
```

Вывод: `unobserved events: 1`. Событие приходит только после сборки мусора, то есть через непредсказуемое время, а процесс продолжает работать. Задача «в никуда» (`_ = DoAsync()`) прячет ошибки: такие задачи сохраняют, ждут или явно логируют их исключение.

### Порядок исключений `WhenAll`

В .NET 11 `InnerExceptions` идут в порядке завершения задач, а не в порядке аргументов: проверено пятью запусками ([продвинутая теория](advanced.ru.md#ошибки-whenall)). Не опирайтесь на то, что первая ошибка относится к первой задаче.

## Чек-лист code review

1. Нет `.Result`, `.Wait()`, `GetAwaiter().GetResult()` в коде, который может быть асинхронным.
2. Нет `async void`, кроме обработчиков событий UI; async-лямбды не уходят в `Action`, `TimerCallback` или события.
3. Каждый долгий метод принимает `CancellationToken` и передаёт его вниз; `CancellationTokenSource` освобождается.
4. Таймеры хранятся в полях и освобождаются; периодическая async-работа — через `PeriodicTimer`.
5. Независимые операции идут параллельно (`WhenAll`), а количество одновременных внешних вызовов ограничено.
6. `ValueTask` ждут сразу и один раз; `StartNew` не используется с async-делегатом.
7. Время берётся из `TimeProvider`, чтобы код можно было проверить тестом.

### Пример ревью

Задача: сервис раз в 100 мс запрашивает цену и хранит историю, а `Latest` отдаёт текущую цену.

```csharp
public class PriceWatcher
{
    public List<decimal> Prices { get; } = new();

    public void Start(Func<Task<decimal>> fetch)
    {
        var timer = new Timer(async _ => Prices.Add(await fetch()), null, 0, 100);
    }

    public decimal Latest(Func<Task<decimal>> fetch) => fetch().Result;
}
```

Замечания ревьюера:

1. **Таймер в локальной переменной.** После сборки мусора он останавливается: в запуске было 4 цены до `GC.Collect()` и 0 за 500 мс после.
2. **Async-лямбда в `TimerCallback` — это `async void`.** Одна ошибка `fetch` завершает процесс: `Unhandled exception. System.Net.Http.HttpRequestException: price service down`.
3. **Перекрытие вызовов.** Если `fetch` дольше 100 мс, callback-и идут параллельно и пишут в `List<T>` без синхронизации.
4. **Нет остановки и отмены.** Таймер нельзя выключить, `fetch` нельзя прервать.
5. **`.Result` в `Latest`** блокирует поток и в UI-приложении приводит к взаимоблокировке.
6. **Изменяемый `List` наружу.** Вызывающий код может менять историю во время записи.
7. **Время из системы.** Поведение нельзя проверить тестом без реального ожидания.

Исправленный код:

```csharp
public sealed class PriceWatcher(TimeProvider time) : IAsyncDisposable
{
    private readonly CancellationTokenSource _stop = new();
    private readonly ConcurrentQueue<decimal> _prices = new();
    private Task _loop = Task.CompletedTask;
    private int _errors;

    public IReadOnlyCollection<decimal> Prices => _prices;
    public int Errors => Volatile.Read(ref _errors);

    public void Start(Func<CancellationToken, Task<decimal>> fetch, TimeSpan period) =>
        _loop = RunAsync(fetch, period, _stop.Token);

    public Task<decimal> LatestAsync(Func<CancellationToken, Task<decimal>> fetch, CancellationToken ct) => fetch(ct);

    private async Task RunAsync(Func<CancellationToken, Task<decimal>> fetch, TimeSpan period, CancellationToken ct)
    {
        using var timer = new PeriodicTimer(period, time);
        try
        {
            while (await timer.WaitForNextTickAsync(ct))
            {
                try { _prices.Enqueue(await fetch(ct)); }
                catch (Exception e) when (e is not OperationCanceledException) { Interlocked.Increment(ref _errors); }
            }
        }
        catch (OperationCanceledException) { }
    }

    public async ValueTask DisposeAsync()
    {
        _stop.Cancel();
        await _loop;
        _stop.Dispose();
    }
}
```

Проверка с `FakeTimeProvider`: четыре тика, второй запрос падает. Результат — цены `[1, 3, 4]` и `errors 1`, а после `DisposeAsync` новых цен нет, хотя время сдвинуто ещё на 5 секунд. Цикл держит ссылку на таймер, тела не перекрываются, ошибка учтена и не роняет процесс.

## Компромиссы и альтернативы

| Выбор | За | Против |
|---|---|---|
| `Task` против `ValueTask` | можно ждать много раз, хранить, комбинировать | объект на каждый асинхронный результат |
| `ValueTask` + `IValueTaskSource` | ноль выделений на горячем пути | строгие правила использования, сложная реализация |
| `PeriodicTimer` против `System.Threading.Timer` | без перекрытия, ошибки в обычном async-коде, отмена токеном | нужен цикл и задача, которую надо хранить и ждать |
| `Parallel.ForEachAsync` против `SemaphoreSlim` + `WhenAll` | фиксированное число рабочих задач, просто | нет результата на элемент; лимит не делится между местами кода |
| `IAsyncEnumerable<T>` против `Task<List<T>>` | данные по мере прихода, меньше памяти | вызывающий держит ресурс, пока перебирает |
| `Channel<T>` против `IAsyncEnumerable<T>` | несколько производителей и потребителей, буфер, обратное давление | больше кода; подробнее — в [18b](../18b-synchronization-catalog/advanced.ru.md) |
| async против потоков | тысячи ожиданий без тысяч потоков | долгие вычисления всё равно занимают поток; накладные расходы на переход |

## Вопросы с собеседований

<details>
<summary>1. Чем `Task` отличается от потока?</summary>

Поток — ресурс ОС со стеком в мегабайт. `Task` — объект, описывающий операцию и её результат; он может вообще не занимать поток (ожидание ввода-вывода) или выполняться в потоке пула. Тысячи одновременно ожидающих задач — норма, тысячи потоков — нет.

</details>

<details>
<summary>2. Когда возвращать `ValueTask`, а когда `Task`?</summary>

`Task` по умолчанию. `ValueTask` — для горячих методов, которые часто завершаются синхронно (кеш, буфер), когда замер показал вред от выделений: при попадании в кеш 0 байт против 72. Цена — правила: ждать один раз, не блокировать, не ждать из нескольких мест.

</details>

<details>
<summary>3. Что не так с `Task.Factory.StartNew(async () => …)`? (вопрос с подвохом)</summary>

Возвращается `Task<Task>`: внешняя задача завершается на первом `await` внутри лямбды, поэтому `await` ждёт только начала работы. Плюс `StartNew` по умолчанию использует `TaskScheduler.Current`, а не `Default`. Нужен `Task.Run` (разворачивает сам) или `.Unwrap()`.

</details>

<details>
<summary>4. Почему `.Result` приводит к взаимоблокировке в UI-приложении, но не в ASP.NET Core?</summary>

В UI есть `SynchronizationContext` с одним потоком: продолжение должно выполниться в нём, а этот поток заблокирован `.Result`. В ASP.NET Core контекста нет, продолжение идёт в пул — взаимоблокировки нет, но поток пула всё равно заблокирован, и под нагрузкой это ведёт к исчерпанию пула.

</details>

<details>
<summary>5. Что делает `ConfigureAwait(false)` и где он нужен?</summary>

Говорит продолжению не возвращаться в захваченный `SynchronizationContext`/`TaskScheduler`, а выполняться где придётся (обычно в пуле). Нужен в библиотеках: они не знают, есть ли у вызывающего UI-контекст, и не должны его занимать. В коде приложения ASP.NET Core контекста нет, и `ConfigureAwait(false)` ничего не меняет.

</details>

<details>
<summary>6. Какое исключение бросит `await Task.WhenAll(a, b)`, если обе упали?</summary>

Одно — исключение первой упавшей задачи (в .NET 11 — по времени завершения). Все ошибки — в `whenAllTask.Exception.InnerExceptions`. `.Wait()` и `.Result` бросили бы `AggregateException` со всеми.

</details>

<details>
<summary>7. Чем `WaitAsync(timeout)` отличается от `CancellationTokenSource(timeout)`?</summary>

`WaitAsync` прекращает только ожидание: операция продолжает работать и тратить ресурсы. Токен с таймаутом, переданный в операцию, останавливает саму работу. Обычно нужен токен; `WaitAsync` — когда операция не принимает токен.

</details>

<details>
<summary>8. Как отличить таймаут от отмены вызывающим?</summary>

Свой `CancellationTokenSource` с таймаутом и связанный источник с токеном вызывающего. В `catch (OperationCanceledException) when (timeoutCts.IsCancellationRequested && !callerToken.IsCancellationRequested)` — это таймаут; иначе отмена вызывающим, и исключение пробрасывают.

</details>

<details>
<summary>9. Какой таймер выбрать для периодической async-работы и почему?</summary>

`PeriodicTimer`: тело выполняется в обычном async-цикле, поэтому не перекрывается само с собой, исключения видны, остановка — отменой токена, пропущенные тики не копятся (ждёт не больше одного), время подменяется через `TimeProvider`. `System.Threading.Timer` с async-лямбдой — это `async void` с перекрытием вызовов.

</details>

<details>
<summary>10. Почему таймер может перестать срабатывать без `Dispose`? (вопрос с подвохом)</summary>

Очередь таймеров не держит таймер живым. Если на `System.Threading.Timer` нет ссылок, сборщик мусора его собирает, и тики прекращаются: в замере 8 тиков до `GC.Collect()` и 0 после. Таймер нужно хранить в поле.

</details>

<details>
<summary>11. Как устроена машина состояний async-метода и когда она выделяет память?</summary>

Компилятор создаёт структуру (в Debug — класс) с полями состояния, builder-а, awaiter-ов и живых локальных переменных. Пока метод завершается синхронно, она на стеке, и выделений нет (или выделяется только `Task<T>` для некешируемого результата). На первом настоящем ожидании builder упаковывает её в коробку, которая и есть возвращаемая `Task` — одно выделение на вызов.

</details>

<details>
<summary>12. Что нужно, чтобы тип можно было `await`?</summary>

Метод `GetAwaiter()` (можно расширением), возвращающий тип с `IsCompleted`, `GetResult()` и `OnCompleted` из `INotifyCompletion` (лучше ещё `UnsafeOnCompleted` из `ICriticalNotifyCompletion`). Интерфейс у самого типа не нужен: можно сделать `await TimeSpan`.

</details>

<details>
<summary>13. Зачем `IValueTaskSource` и `ManualResetValueTaskSourceCore`?</summary>

Чтобы асинхронная операция, которая повторяется много раз (чтение из сокета, канала), не выделяла объект на каждое ожидание: один источник переиспользуется, а `ValueTask` указывает на него с номером версии. Ядро `ManualResetValueTaskSourceCore` реализует хранение результата, продолжения и проверку версии. Замер: 0 байт против 88 у `TaskCompletionSource`.

</details>

<details>
<summary>14. Что произойдёт с исключением задачи, которую никто не ждал?</summary>

Ничего заметного: после сборки мусора финализатор поднимет событие `TaskScheduler.UnobservedTaskException`, процесс продолжит работу (с .NET 4.5). Ошибка теряется. Поэтому задачи «в никуда» запрещают или оборачивают в метод, который логирует исключение.

</details>

<details>
<summary>15. Как протестировать код с `Task.Delay` и таймерами без ожидания?</summary>

Принимать `TimeProvider` и передавать его в `Task.Delay`, `PeriodicTimer`, `CancellationTokenSource`, `WaitAsync` и `CreateTimer`. В тесте — `FakeTimeProvider` из `Microsoft.Extensions.TimeProvider.Testing`: `Advance` двигает время и синхронно запускает таймеры. Тесты модуля проверяют повтор с экспоненциальной задержкой, debounce и таймауты за миллисекунды.

</details>

<details>
<summary>16. Чем `Parallel.ForEachAsync` лучше `Task.WhenAll(items.Select(...))` для 100 000 элементов?</summary>

`WhenAll` создаёт 100 000 задач сразу и запускает все операции одновременно — перегрузка сервиса и памяти. `ForEachAsync` создаёт столько рабочих задач, сколько задано в `MaxDegreeOfParallelism` (по умолчанию число ядер), и раздаёт им элементы по одному.

</details>

## Шпаргалка

| Задача | Решение |
|---|---|
| готовый результат | `Task.FromResult(x)`, `Task.CompletedTask` |
| вычисление в фоне | `await Task.Run(() => Compute())` |
| всё параллельно | `await Task.WhenAll(tasks)` |
| по мере готовности | `await foreach (var t in Task.WhenEach(tasks))` |
| таймаут работы | `using var cts = new CancellationTokenSource(timeout, time)` |
| таймаут ожидания | `await task.WaitAsync(timeout)` |
| библиотечный `await` | `.ConfigureAwait(false)` |
| игнорировать ошибку | `.ConfigureAwait(ConfigureAwaitOptions.SuppressThrowing)` |
| пауза | `await Task.Delay(t, time, ct)` |
| периодическая работа | `while (await timer.WaitForNextTickAsync(ct))` с `PeriodicTimer` |
| тестируемый таймер | `time.CreateTimer(…)` |
| поток данных | `async IAsyncEnumerable<T>` + `[EnumeratorCancellation]` |
| лимит параллелизма | `Parallel.ForEachAsync(items, new ParallelOptions { MaxDegreeOfParallelism = n }, …)` |
| асинхронное освобождение | `await using var x = …` |

## Связанные материалы

- Назад: [продвинутая теория](advanced.ru.md)
- Самопроверка: [квиз](quiz.ru.md), [упражнения](exercises.ru.md)
- Рядом: [10 · Async/await](../10-async-await/expert.ru.md), [18 · Многопоточность](../18-concurrency/expert.ru.md) — пул потоков, [18b · Справочник механизмов синхронизации](../18b-synchronization-catalog/expert.ru.md), [19 · Производительность](../19-performance/expert.ru.md)
- Аналоги: [JavaScript: цикл событий](../../../javascript/modules/13-event-loop-and-concurrency/overview.ru.md), [Rust: async и Tokio](../../../rust/modules/13-async-and-tokio/overview.ru.md)

## Источники

- [How async/await really works in C#](https://devblogs.microsoft.com/dotnet/how-async-await-really-works/)
- [Understanding the whys, whats, and whens of ValueTask](https://devblogs.microsoft.com/dotnet/understanding-the-whys-whats-and-whens-of-valuetask/)
- [IValueTaskSource interface](https://learn.microsoft.com/dotnet/api/system.threading.tasks.sources.ivaluetasksource)
- [ManualResetValueTaskSourceCore struct](https://learn.microsoft.com/dotnet/api/system.threading.tasks.sources.manualresetvaluetasksourcecore-1)
- [PoolingAsyncValueTaskMethodBuilder class](https://learn.microsoft.com/dotnet/api/system.runtime.compilerservices.poolingasyncvaluetaskmethodbuilder-1)
- [TaskScheduler.UnobservedTaskException event](https://learn.microsoft.com/dotnet/api/system.threading.tasks.taskscheduler.unobservedtaskexception)
- [TaskCreationOptions enum](https://learn.microsoft.com/dotnet/api/system.threading.tasks.taskcreationoptions)
- [Timer class: remarks](https://learn.microsoft.com/dotnet/api/system.threading.timer)
