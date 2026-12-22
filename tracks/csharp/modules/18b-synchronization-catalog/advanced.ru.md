---
title: "Справочник механизмов синхронизации .NET: продвинутая теория"
lang: ru
track: csharp
kind: module
doc: advanced
slug: 18b-synchronization-catalog
part: 3
tags: [synchronization, monitor, condition-variable, reader-writer-lock, barrier, countdown-event, mutex, compare-and-swap, task-completion-source, async-local, lazy-initialization]
versions: ".NET 11, C# 15"
status: verified
updated: 2026-12-22
---

# Справочник механизмов синхронизации .NET: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md). Здесь — сравнение механизмов по свойствам и сценарии, в которых каждый из них нужен. Асинхронная блокировка, блокировка по ключу и `RateLimiter` подробно разобраны в [модуле 18a](../18a-synchronization-primitives/advanced.ru.md), взаимоблокировки — в [модуле 18](../18-concurrency/advanced.ru.md#взаимоблокировки).

## Свойства механизмов

| Механизм | Привязан к потоку | `await` | Между процессами | Повторный вход | Таймаут | `CancellationToken` | Без конкуренции, нс |
|---|---|---|---|---|---|---|---|
| `Interlocked.Increment` | — | — | — | — | — | — | 7 |
| `lock` с `Lock` | да | нет | нет | да | `TryEnter` | нет | 27 |
| `lock (object)`, `Monitor` | да | нет | нет | да | `TryEnter` | нет | 31 |
| `SpinLock` | только с `enableThreadOwnerTracking` | нет | нет | нет: исключение или зависание | `TryEnter` | нет | 27 |
| `ReaderWriterLockSlim` | да | нет | нет | только с `SupportsRecursion` | `TryEnter*Lock` | нет | 25 |
| `SemaphoreSlim` | нет | `WaitAsync` | нет | нет | да | да | 58 |
| `ManualResetEventSlim` | нет | нет | нет | — | да | да | 27 (`Set` + `Reset`) |
| `CountdownEvent`, `Barrier` | нет | нет | нет | — | да | да | — |
| `Mutex` | да | нет | да, с именем | да | да | нет | 660 |
| `Semaphore` | нет | нет | да, с именем | нет | да | нет | 600 |
| `AutoResetEvent`, `ManualResetEvent` | нет | нет | да, с именем | — | да | нет | 580 (`Set` + `WaitOne`) |

Числа — пара «захватить и отпустить» в одном потоке, Release-сборка, .NET 11, наша машина (20 логических процессоров); методика — в [экспертной теории](expert.ru.md#стоимость). «Привязан к потоку» означает, что освободить может только захвативший поток, — и поэтому такой механизм нельзя держать через `await`: продолжение может выполниться в другом потоке.

На Linux имя поддерживает только `Mutex`. Именованные `Semaphore` и `EventWaitHandle` бросают `PlatformNotSupportedException: The named version of this synchronization primitive is not supported on this platform.`, те же объекты без имени создаются как обычно, а именованный `Mutex` (в том числе с префиксом `Global\`) работает (проверено на Ubuntu 24.04 в WSL, .NET 11). Для macOS документация указывает то же ограничение.

## Условная переменная: `Monitor.Wait` и `PulseAll`

`Monitor.Wait` атомарно отпускает блокировку и засыпает; `Pulse` будит одного ожидающего, `PulseAll` — всех. Проснувшийся поток снова захватывает блокировку и **заново проверяет условие в цикле**: пока он ждал блокировку, состояние могло измениться.

```csharp
// A one-shot gate: threads wait until Open() is called. Wait() re-checks the condition in a loop,
// because a waiter may wake up spuriously or after another thread changed the state.
public sealed class Latch
{
    private readonly object _gate = new();
    private bool _open;

    public void Open()
    {
        lock (_gate)
        {
            _open = true;
            Monitor.PulseAll(_gate); // wake every waiter; they re-acquire the lock one by one
        }
    }

    public bool Wait(TimeSpan timeout)
    {
        lock (_gate)
        {
            var deadline = Environment.TickCount64 + (long)timeout.TotalMilliseconds;
            while (!_open)
            {
                var left = deadline - Environment.TickCount64;
                if (left <= 0 || !Monitor.Wait(_gate, (int)left)) return _open;
            }
            return true;
        }
    }
}
```

У `Monitor` нет памяти: `Pulse`, когда никто не ждёт, теряется.

```csharp
// A Pulse with no waiter is lost: Monitor has no memory, unlike an event or a semaphore.
public static bool PulseBeforeWait()
{
    var gate = new object();
    lock (gate) Monitor.Pulse(gate);
    lock (gate) return Monitor.Wait(gate, 50); // false: nobody pulses again
}
```

`PulseBeforeWait()` возвращает `false`: `Wait` проспал свои 50 мс. Поэтому сигнал всегда сопровождается флагом (`_open`), а ожидание проверяет флаг. Если нужен сигнал «с памятью», берите `ManualResetEventSlim` или `SemaphoreSlim`.

`Wait` и `Pulse` вне `lock` по тому же объекту бросают `SynchronizationLockException`. Для `System.Threading.Lock` условной переменной нет — используйте `lock (object)`.

## Много читателей, один писатель

`ReaderWriterLockSlim` пускает параллельно сколько угодно читателей, а писателя — одного. Третий режим — **обновляемое чтение** (upgradeable read): его может держать один поток одновременно с читателями, и только он может перейти к записи, не отпуская блокировку.

```csharp
// Many readers at once, one writer. The upgradeable read lock lets "check, then maybe write"
// happen without releasing the lock in between. Only one thread may hold it at a time.
public sealed class ReadMostlyCache<TKey, TValue>(Func<TKey, TValue> load) where TKey : notnull
{
    private readonly ReaderWriterLockSlim _lock = new(); // NoRecursion by default
    private readonly Dictionary<TKey, TValue> _items = new();
    public int Loads { get; private set; }

    public TValue Get(TKey key)
    {
        _lock.EnterReadLock();
        try
        {
            if (_items.TryGetValue(key, out var value)) return value; // the fast path: shared
        }
        finally
        {
            _lock.ExitReadLock();
        }

        _lock.EnterUpgradeableReadLock();
        try
        {
            if (_items.TryGetValue(key, out var value)) return value; // another thread loaded it
            value = load(key);
            _lock.EnterWriteLock();
            try
            {
                _items[key] = value;
                Loads++;
            }
            finally
            {
                _lock.ExitWriteLock();
            }
            return value;
        }
        finally
        {
            _lock.ExitUpgradeableReadLock();
        }
    }
}
```

Тест: 1000 параллельных вызовов `Get` по 10 ключам загрузили каждый ключ ровно один раз. Запросить запись, держа обычное чтение, нельзя: `LockRecursionException` с подсказкой «use an upgrade lock in place of the read lock».

`ReaderWriterLockSlim` окупается, только если чтение под блокировкой долгое или читателей очень много: захват на чтение стоит столько же, сколько `lock`. Для данных, которые редко меняются, обычно лучше [неизменяемый снимок с заменой ссылки](../06a-collections-catalog/advanced.ru.md#неизменяемые-коллекции-как-работать-быстро) — читатели не берут никаких блокировок.

В асинхронном коде то же даёт `ConcurrentExclusiveSchedulerPair`: задачи на `ConcurrentScheduler` выполняются параллельно, задача на `ExclusiveScheduler` — одна, когда параллельных нет.

```csharp
// Async-friendly reader/writer: tasks on ConcurrentScheduler run in parallel,
// a task on ExclusiveScheduler runs alone. Returns the peak number of tasks seen together.
public static async Task<(int ReadersPeak, int DuringWrite)> Run()
{
    var pair = new ConcurrentExclusiveSchedulerPair();
    var readers = new TaskFactory(pair.ConcurrentScheduler);
    var writers = new TaskFactory(pair.ExclusiveScheduler);
    int active = 0, peak = 0, duringWrite = -1;
    using var allStarted = new CountdownEvent(3);

    var reads = Enumerable.Range(0, 3).Select(_ => readers.StartNew(() =>
    {
        Atomics.AtomicMax(ref peak, Interlocked.Increment(ref active));
        allStarted.Signal();
        allStarted.Wait(TimeSpan.FromSeconds(5)); // all three readers are inside together
        Interlocked.Decrement(ref active);
    })).ToArray();
    await Task.WhenAll(reads);

    await writers.StartNew(() => duringWrite = Volatile.Read(ref active));
    pair.Complete();
    await pair.Completion;
    return (peak, duringWrite);
}
```

Тест: три читателя были внутри одновременно, во время записи — ни одного. Ограничение: исключительность действует только для синхронных участков кода. Пока эксклюзивная задача ждёт `await`, она не выполняется, и планировщик может запустить другие задачи.

## Сигналы между потоками

| Задача | Механизм |
|---|---|
| запустить всех одновременно | `ManualResetEventSlim` |
| дождаться N работников | `CountdownEvent` |
| N участников идут по фазам вместе | `Barrier` |
| передать ход ровно одному | `AutoResetEvent` или `SemaphoreSlim(0)` |
| ждать условия над общим состоянием | `Monitor.Wait`/`PulseAll` |

`Barrier` вызывает действие после каждой фазы — ровно один раз, когда пришёл последний участник:

```csharp
// Barrier: N participants meet after each phase; the post-phase action runs once per phase.
public static IReadOnlyList<string> Phases(int participants, int phases)
{
    var log = new List<string>();
    using var barrier = new Barrier(participants, b => log.Add($"phase {b.CurrentPhaseNumber} done"));
    var threads = Enumerable.Range(0, participants).Select(_ => new Thread(() =>
    {
        for (var p = 0; p < phases; p++) barrier.SignalAndWait(); // work for phase p, then wait for the others
    })).ToList();
    threads.ForEach(t => t.Start());
    threads.ForEach(t => t.Join());
    return log;
}
```

`Phases(3, 3)` возвращает `phase 0 done`, `phase 1 done`, `phase 2 done`. Если действие бросит исключение, все участники получат `BarrierPostPhaseException`. Число участников можно менять на ходу: `AddParticipant`, `RemoveParticipant`.

`CountdownEvent.Signal()` сверх счётчика бросает `InvalidOperationException` («decrement the event's count below zero»); добавить работу на ходу — `AddCount`, `TryAddCount`.

## `Mutex`: владелец и брошенный мьютекс

У мьютекса есть владелец — поток, который его захватил. Освободить может только он, иначе `ApplicationException`:

```csharp
// Only the owner thread may release a mutex.
public static string ReleaseFromOtherThread()
{
    using var mutex = new Mutex();
    mutex.WaitOne();
    string result = "";
    var other = new Thread(() =>
    {
        try { mutex.ReleaseMutex(); result = "released"; }
        catch (ApplicationException e) { result = e.GetType().Name; }
    });
    other.Start();
    other.Join();
    mutex.ReleaseMutex();
    return result;
}
```

Если поток завершился, не освободив мьютекс, мьютекс считается **брошенным** (abandoned): следующий ожидающий получает его вместе с `AbandonedMutexException`. Это предупреждение: данные, которые защищал мьютекс, могли остаться в несогласованном состоянии.

```csharp
// A thread that exits while owning a mutex abandons it: the next waiter gets the mutex
// together with AbandonedMutexException — a signal that the protected state may be broken.
public static string Abandoned()
{
    using var mutex = new Mutex();
    var owner = new Thread(() => mutex.WaitOne()); // never released
    owner.Start();
    owner.Join();
    try
    {
        mutex.WaitOne();
        return "acquired";
    }
    catch (AbandonedMutexException)
    {
        mutex.ReleaseMutex(); // we own it now
        return "abandoned";
    }
}
```

`Mutex` реентерабелен: владелец может захватить его повторно и должен столько же раз вызвать `ReleaseMutex`. Внутри одного процесса `Mutex` не нужен: `lock` в 25 раз дешевле.

## Атомарные операции: CAS-цикл и публикация

`Interlocked.CompareExchange(ref x, new, expected)` записывает `new`, только если в `x` всё ещё `expected`, и возвращает то, что там было. Цикл вокруг него делает атомарным любое «прочитать — вычислить — записать»:

```csharp
// A compare-and-swap loop: any "read, compute, write" can be made atomic this way.
public static int AtomicMax(ref int target, int value)
{
    var current = Volatile.Read(ref target);
    while (value > current)
    {
        var seen = Interlocked.CompareExchange(ref target, value, current);
        if (seen == current) return value; // our write won
        current = seen;                    // someone else changed it: retry with the new value
    }
    return current;
}
```

Тест: `Parallel.For` по 10 000 значениям оставил максимум `9999`. Функция в цикле может выполниться несколько раз, поэтому она должна быть чистой. Тот же приём для ссылок на неизменяемые объекты — в [упражнении 5](exercises.ru.md).

Битовые флаги — `Interlocked.Or` и `Interlocked.And` (.NET 5+): они возвращают **прежнее** значение, по нему видно, кто первым установил флаг.

```csharp
// Interlocked.Or / And (.NET 5+) set and clear bits atomically and return the old value.
public static (int Before, int After) SetFlag(ref int flags, int flag)
{
    var before = Interlocked.Or(ref flags, flag);
    return (before, Volatile.Read(ref flags));
}
```

**Безопасная публикация.** Компилятор и процессор могут переставлять чтения и записи. Если один поток заполняет данные и поднимает флаг, а другой проверяет флаг и читает данные, нужен порядок: `Volatile.Write` для флага (запись с семантикой release: предыдущие записи не уйдут за неё) и `Volatile.Read` (чтение с семантикой acquire: последующие чтения не уйдут перед него).

```csharp
// Safe publication: the writer fills the data, then sets the flag with release semantics;
// the reader checks the flag with acquire semantics and only then reads the data.
public sealed class Publication
{
    private int[] _data = [];
    private bool _ready;

    public void Publish(int[] data)
    {
        _data = data;
        Volatile.Write(ref _ready, true); // earlier writes cannot move after this one
    }

    public int[]? TryRead() =>
        Volatile.Read(ref _ready) ? _data : null; // later reads cannot move before this one
}
```

`lock`, `Interlocked` и все примитивы синхронизации ставят полные барьеры сами; `Volatile` нужен, только когда вы обходитесь без них. Подробнее о модели памяти — в [модуле 18](../18-concurrency/expert.ru.md#модель-памяти-volatile-volatile-и-барьеры).

## Асинхронная координация

**`TaskCompletionSource`** превращает обратный вызов, событие или сигнал в `Task`. По умолчанию продолжения ожидающего кода выполняются **синхронно в потоке, который вызвал `SetResult`**: этот поток может надолго застрять в чужом коде или поймать взаимоблокировку, если держит блокировку. Флаг `RunContinuationsAsynchronously` отправляет продолжения в пул потоков:

```csharp
// TaskCompletionSource turns a callback or an event into a Task.
// RunContinuationsAsynchronously keeps the awaiting code off the thread that calls SetResult.
public static bool ContinuationRunsOnSetter(TaskCreationOptions options)
{
    var tcs = new TaskCompletionSource(options);
    var continuationThread = 0;
    var continuation = tcs.Task.ContinueWith(
        _ => continuationThread = Environment.CurrentManagedThreadId,
        TaskContinuationOptions.ExecuteSynchronously);
    var setter = new Thread(() => tcs.SetResult());
    setter.Start();
    setter.Join();
    continuation.Wait();
    return continuationThread == setter.ManagedThreadId;
}
```

`ContinuationRunsOnSetter(None)` возвращает `true`, с флагом — `false`. Создавайте `TaskCompletionSource` с этим флагом, если не уверены, что синхронное продолжение безопасно.

**`Channel<T>`** — асинхронная очередь производитель–потребитель. Ограниченный канал (`CreateBounded`) заставляет производителя ждать, когда буфер полон, — естественное обратное давление (backpressure):

```csharp
// A bounded channel: the producer waits (asynchronously) when the buffer is full.
public static async Task<int> SumThroughChannel(int count, int capacity)
{
    var channel = Channel.CreateBounded<int>(new BoundedChannelOptions(capacity)
    {
        SingleReader = true,
        FullMode = BoundedChannelFullMode.Wait,
    });

    var producer = Task.Run(async () =>
    {
        for (var i = 1; i <= count; i++) await channel.Writer.WriteAsync(i);
        channel.Writer.Complete();
    });

    var sum = 0;
    await foreach (var item in channel.Reader.ReadAllAsync()) sum += item;
    await producer;
    return sum;
}
```

`SingleReader = true` и `SingleWriter = true` разрешают каналу более быструю реализацию, если вы гарантируете одного читателя или писателя. Подробнее — в [модуле 18](../18-concurrency/advanced.ru.md#производитель-и-потребитель-channelt).

## Данные логического потока: `AsyncLocal<T>`

`AsyncLocal<T>` хранится в контексте выполнения (`ExecutionContext`), который копируется при `await`, `Task.Run` и запуске потока. Значение переходит **вниз** — в вызываемые асинхронные методы, но изменение внутри них **не возвращается** к вызывающему:

```csharp
// AsyncLocal flows into awaited calls, but a change made inside them does not flow back.
private static readonly AsyncLocal<string?> s_requestId = new();

public static async Task<(string? Inside, string? After)> FlowDown()
{
    s_requestId.Value = "outer";
    var inside = await Inner();
    return (inside, s_requestId.Value);

    static async Task<string?> Inner()
    {
        await Task.Yield();
        var seen = s_requestId.Value;  // "outer": inherited
        s_requestId.Value = "inner";   // visible only here and below
        return seen;
    }
}
```

`FlowDown()` возвращает `("outer", "outer")`. Так и задумано: параллельные ветви не видят изменений друг друга. Не храните в `AsyncLocal` изменяемый объект, общий для ветвей: изменения его содержимого увидят все.

## Однократная инициализация

| Режим `Lazy<T>` | Сколько раз выполнится фабрика | Исключение фабрики |
|---|---|---|
| `ExecutionAndPublication` (по умолчанию) | один раз | кешируется: каждый `Value` бросает его снова |
| `PublicationOnly` | каждым потоком, который успел; сохраняется первый результат | не кешируется: следующий `Value` пробует снова |
| `None` | без синхронизации; только для одного потока | кешируется |

```csharp
// ExecutionAndPublication runs the factory once; PublicationOnly lets every racing thread run it
// and keeps the first result. Returns how many times the factory ran with `threads` racing threads.
public static int FactoryRuns(LazyThreadSafetyMode mode, int threads)
{
    var runs = 0;
    using var start = new Barrier(threads);
    var lazy = new Lazy<int>(() =>
    {
        Interlocked.Increment(ref runs);
        Thread.Sleep(50); // wide window for the race
        return 1;
    }, mode);
    var workers = Enumerable.Range(0, threads).Select(_ => new Thread(() =>
    {
        start.SignalAndWait();
        _ = lazy.Value;
    })).ToList();
    workers.ForEach(t => t.Start());
    workers.ForEach(t => t.Join());
    return runs;
}
```

В опыте с 8 потоками фабрика выполнилась 1 раз с `ExecutionAndPublication` и 8 раз с `PublicationOnly`. Кеширование исключения — частая ловушка: если первая загрузка конфигурации упала из-за сети, `Lazy` будет бросать эту ошибку до перезапуска процесса.

```csharp
// With ExecutionAndPublication an exception from the factory is cached: every later Value rethrows it.
public static (string First, string Second) CachedFailure()
{
    var attempts = 0;
    var lazy = new Lazy<int>(() => throw new InvalidOperationException($"attempt {++attempts}"));
    string Try() { try { return lazy.Value.ToString(); } catch (InvalidOperationException e) { return e.Message; } }
    return (Try(), Try());
}
```

Результат: `("attempt 1", "attempt 1")` — фабрика больше не вызывалась. Если ошибку нужно повторять, используйте `PublicationOnly` или свой код с `Interlocked.CompareExchange`. Для асинхронной загрузки — `Lazy<Task<T>>` и его подвохи в [модуле 18a](../18a-synchronization-primitives/advanced.ru.md#асинхронная-ленивая-инициализация).

`LazyInitializer.EnsureInitialized` делает то же для поля, не создавая объект `Lazy<T>`:

```csharp
// LazyInitializer: lazy initialization of a field without allocating a Lazy<T> object.
private static Dictionary<string, int>? s_table;
private static object? s_tableLock;
private static bool s_tableReady;

public static int TableSize() =>
    LazyInitializer.EnsureInitialized<Dictionary<string, int>>(ref s_table, ref s_tableReady, ref s_tableLock,
        () => new Dictionary<string, int> { ["a"] = 1, ["b"] = 2 }).Count;
```

## Лучшие практики

- Сначала избегайте общего изменяемого состояния: неизменяемые данные, копия на поток, передача сообщений через `Channel<T>`.
- Одна переменная — `Interlocked`; секция без `await` — `lock` с `Lock`; секция с `await` — `SemaphoreSlim(1, 1)`.
- Держите блокировку как можно короче и не вызывайте под ней чужой код: обработчики событий, виртуальные методы, `SetResult` без `RunContinuationsAsynchronously`.
- Захватывайте несколько блокировок всегда в одном порядке ([упражнение 4](exercises.ru.md)).
- Ожидание без таймаута и отмены — только там, где зависание невозможно; в остальных местах `TryEnter(timeout)`, `Wait(timeout, token)`, `WaitAsync(token)`.
- Объекты ядра (`Mutex`, `Semaphore`, `EventWaitHandle`) — только для межпроцессной синхронизации или `WaitHandle.WaitAny`.

## Частые ошибки

- ❌ `Monitor.Wait` без цикла проверки условия → ✅ `while (!condition) Monitor.Wait(gate)`.
- ❌ `Pulse` без флага состояния → ✅ сначала изменить флаг под блокировкой, потом `Pulse`.
- ❌ Запрос записи под обычной блокировкой чтения `ReaderWriterLockSlim` → ✅ `EnterUpgradeableReadLock`.
- ❌ `TaskCompletionSource` без `RunContinuationsAsynchronously`, а `SetResult` — под блокировкой → ✅ флаг или `SetResult` после выхода из `lock`.
- ❌ `Lazy<T>` для загрузки, которая может временно упасть → ✅ `PublicationOnly` или повторная попытка.
- ❌ Ожидание `AsyncLocal`-значения, установленного во вложенном `await`-методе → ✅ вернуть значение результатом.
- ❌ Игнорировать `AbandonedMutexException` → ✅ проверить и восстановить защищаемые данные.

## Сравнение с другими треками

| .NET | Go | Python | Rust |
|---|---|---|---|
| `lock` / `Lock` | `sync.Mutex` | `threading.Lock`, `RLock` | `std::sync::Mutex` |
| `ReaderWriterLockSlim` | `sync.RWMutex` | — | `RwLock` |
| `Monitor.Wait`/`Pulse` | `sync.Cond` | `threading.Condition` | `Condvar` |
| `SemaphoreSlim` | буферизованный канал | `threading.Semaphore`, `asyncio.Semaphore` | `tokio::sync::Semaphore` |
| `CountdownEvent` | `sync.WaitGroup` | — | — |
| `Barrier` | — | `threading.Barrier` | `Barrier` |
| `ManualResetEventSlim` | закрытие канала | `threading.Event` | — |
| `Interlocked` | `sync/atomic` | — (GIL) | `AtomicUsize` и др. |
| `Lazy<T>` | `sync.Once` | — | `OnceLock`, `LazyLock` |
| `ThreadLocal<T>` | — | `threading.local` | `thread_local!` |
| `AsyncLocal<T>` | `context.Context` | `contextvars` | — |
| `Channel<T>` | `chan` | `queue.Queue`, `asyncio.Queue` | `mpsc` |

Подробнее: [Go: синхронизация и context](../../../golang/modules/10-synchronization-and-context/overview.ru.md), [Python: потоки и процессы](../../../python/modules/15-concurrency/overview.ru.md), [Rust: многопоточность](../../../rust/modules/12-concurrency/overview.ru.md).

## Связанные материалы

- Дальше: [экспертная теория](expert.ru.md) — устройство, стоимость, подвохи, вопросы с собеседований
- Асинхронные блокировки, блокировка по ключу, `RateLimiter`: [18a · Примитивы синхронизации](../18a-synchronization-primitives/advanced.ru.md)
- Взаимоблокировки, `Parallel`, PLINQ: [18 · Многопоточность](../18-concurrency/advanced.ru.md)
- Неизменяемые снимки и потокобезопасные коллекции: [06a · Справочник коллекций .NET](../06a-collections-catalog/advanced.ru.md)
- Взаимоблокировки без привязки к языку: [ОС: взаимоблокировки](../../../operating-systems/modules/05-deadlocks/overview.ru.md)
- Асинхронность: [10a · Справочник асинхронности .NET](../10a-async-catalog/overview.ru.md)

## Источники

- [`Monitor.Wait`](https://learn.microsoft.com/dotnet/api/system.threading.monitor.wait)
- [`ReaderWriterLockSlim` class](https://learn.microsoft.com/dotnet/api/system.threading.readerwriterlockslim)
- [`ConcurrentExclusiveSchedulerPair` class](https://learn.microsoft.com/dotnet/api/system.threading.tasks.concurrentexclusiveschedulerpair)
- [`Barrier` class](https://learn.microsoft.com/dotnet/api/system.threading.barrier)
- [`Mutex` class](https://learn.microsoft.com/dotnet/api/system.threading.mutex)
- [`TaskCreationOptions.RunContinuationsAsynchronously`](https://learn.microsoft.com/dotnet/api/system.threading.tasks.taskcreationoptions)
- [`AsyncLocal<T>` class](https://learn.microsoft.com/dotnet/api/system.threading.asynclocal-1)
- [`LazyThreadSafetyMode` enum](https://learn.microsoft.com/dotnet/api/system.threading.lazythreadsafetymode)
- [Named synchronization primitives](https://learn.microsoft.com/dotnet/standard/threading/overview-of-synchronization-primitives#waithandle-class-and-lightweight-synchronization-types)
