---
title: "Справочник механизмов синхронизации .NET: базовая теория"
lang: ru
track: csharp
kind: module
doc: basics
slug: 18b-synchronization-catalog
part: 3
tags: [synchronization, lock, monitor, interlocked, semaphore, mutex, reader-writer-lock, manual-reset-event, countdown-event, barrier, thread-local, async-local, lazy-initialization, concurrency]
versions: ".NET 11, C# 15"
status: verified
updated: 2026-12-22
---

# Справочник механизмов синхронизации .NET: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [18 · Многопоточность](../18-concurrency/basics.ru.md) — потоки, гонка данных, `lock`, `Interlocked` · **Время:** ~2 ч

[Модуль 18](../18-concurrency/overview.ru.md) объясняет, зачем нужна синхронизация, а [модуль 18a](../18a-synchronization-primitives/overview.ru.md) подробно разбирает `SemaphoreSlim` и асинхронные блокировки. Здесь собраны **все** механизмы синхронизации .NET 11: для каждого — что это, когда брать и минимальный пример. Сценарии — в [продвинутой теории](advanced.ru.md), внутреннее устройство и стоимость — в [экспертной](expert.ru.md). Примеры лежат в [code/Examples](code/Examples/Ex01_Locks.cs) и проверены тестами (`dotnet test` в `code/`).

## Карта механизмов

Механизмы делятся по задаче, которую решают:

| Задача | Механизмы |
|---|---|
| Взаимное исключение: в секции один поток | `lock` с `Lock` или `object`, `Monitor`, `SpinLock`, `Mutex`, `SemaphoreSlim(1, 1)` для `async` |
| Много читателей или один писатель | `ReaderWriterLockSlim`, `ConcurrentExclusiveSchedulerPair` |
| Ограничить число участников | `SemaphoreSlim`, `Semaphore`, `RateLimiter` ([модуль 18a](../18a-synchronization-primitives/expert.ru.md)) |
| Сигнал «можно идти» | `ManualResetEventSlim`, `AutoResetEvent`, `ManualResetEvent`, `Monitor.Wait`/`Pulse`, `TaskCompletionSource` |
| Дождаться N участников | `CountdownEvent`, `Barrier`, `Task.WhenAll` |
| Атомарная операция без блокировки | `Interlocked`, `Volatile` |
| Данные отдельно для каждого потока | `ThreadLocal<T>`, `[ThreadStatic]`, `AsyncLocal<T>` |
| Однократная инициализация | `Lazy<T>`, `LazyInitializer` |
| Передача данных между потоками | `Channel<T>`, `BlockingCollection<T>`, потокобезопасные коллекции ([06a](../06a-collections-catalog/basics.ru.md#потокобезопасные-коллекции)) |
| Остановка работы | `CancellationToken` |

Главное различие — **пространство пользователя или ядро ОС**. `lock`, `SpinLock`, `SemaphoreSlim`, `ManualResetEventSlim`, `ReaderWriterLockSlim` (суффикс *Slim*) работают внутри процесса и почти ничего не стоят, пока нет конкуренции. `Mutex`, `Semaphore`, `AutoResetEvent`, `ManualResetEvent` — объекты ядра: каждая операция — системный вызов, примерно в 20 раз дороже ([замер](expert.ru.md#стоимость)), зато их видят другие процессы.

## Взаимное исключение: `lock`

`lock` пускает в блок только один поток; остальные ждут. С .NET 9 для блокировки есть отдельный тип `System.Threading.Lock` — он быстрее `lock (object)`, и компилятор сам вызывает его методы:

```csharp
// The lock guards an invariant: balance never goes below zero, even with many threads.
public sealed class Account(decimal balance)
{
    private readonly Lock _lock = new(); // .NET 9+: a dedicated lock type, faster than lock(object)
    private decimal _balance = balance;

    public decimal Balance
    {
        get { lock (_lock) return _balance; }
    }

    public bool TryWithdraw(decimal amount)
    {
        lock (_lock)
        {
            if (_balance < amount) return false; // check and act under the same lock
            _balance -= amount;
            return true;
        }
    }

    public void Deposit(decimal amount)
    {
        lock (_lock) _balance += amount;
    }
}
```

Проверка и изменение стоят под **одной** блокировкой: иначе два потока могут оба увидеть достаточный баланс и оба снять деньги. Тест снимает по 1 ₽ в 2000 параллельных вызовах со счёта на 1000 ₽: успешных снятий ровно 1000, баланс 0.

Правила `lock`:

- блокируйте закрытый объект (`private readonly Lock _lock = new()`), а не `this`, тип или строку: их может заблокировать чужой код;
- внутри `lock` нельзя `await` — ошибка компиляции CS1996; для асинхронного кода — `SemaphoreSlim` ([ниже](#ограничить-число-участников-semaphoreslim));
- `Lock` реентерабелен: поток, который уже держит блокировку, может войти ещё раз.

У `Lock` есть и явные методы: `EnterScope()` для `using` и `TryEnter(timeout)`, если ждать бесконечно нельзя:

```csharp
// EnterScope returns a ref struct; `using` releases the lock even on exceptions.
public static int Reentrant()
{
    var gate = new Lock();
    using (gate.EnterScope())
    using (gate.EnterScope()) // Lock is reentrant for the owning thread
        return gate.IsHeldByCurrentThread ? 2 : 0;
}
```

```csharp
// TryEnter with a timeout: give up instead of waiting forever.
public static bool TryWhileHeldElsewhere(TimeSpan timeout)
{
    var gate = new Lock();
    using var held = new ManualResetEventSlim();
    using var release = new ManualResetEventSlim();
    var owner = new Thread(() =>
    {
        using (gate.EnterScope())
        {
            held.Set();
            release.Wait();
        }
    });
    owner.Start();
    held.Wait();
    var acquired = gate.TryEnter(timeout);
    if (acquired) gate.Exit();
    release.Set();
    owner.Join();
    return acquired;
}
```

`lock (object)` компилятор превращает в вызовы `Monitor.Enter` и `Monitor.Exit` в `try`/`finally`:

```csharp
// The classic pattern the compiler generates for lock(object).
public static int MonitorPattern(object gate, Func<int> body)
{
    var lockTaken = false;
    try
    {
        Monitor.Enter(gate, ref lockTaken);
        return body();
    }
    finally
    {
        if (lockTaken) Monitor.Exit(gate);
    }
}
```

## Атомарные операции: `Interlocked`

Для одной переменной блокировка не нужна. `Interlocked` выполняет операцию над `int`, `long` или ссылкой атомарно: `Increment`, `Decrement`, `Add`, `Exchange`, `CompareExchange`, `And`, `Or`.

```csharp
// volatile does not make ++ atomic: read, add and write are three steps.
private static volatile int s_volatile;
private static int s_interlocked;

public static (int Volatile, int Interlocked) Count(int threads, int perThread)
{
    s_volatile = 0;
    s_interlocked = 0;
    var workers = Enumerable.Range(0, threads).Select(_ => new Thread(() =>
    {
        for (var i = 0; i < perThread; i++)
        {
            s_volatile++;                                // lost updates
            Interlocked.Increment(ref s_interlocked);
        }
    })).ToList();
    workers.ForEach(t => t.Start());
    workers.ForEach(t => t.Join());
    return (s_volatile, s_interlocked);
}
```

В опыте с 4 потоками по 1 000 000 увеличений `volatile`-счётчик дал `2 098 912`, а `Interlocked` — ровно `4 000 000`. Ключевое слово `volatile` не делает `++` атомарным: чтение, сложение и запись — три шага, и потоки перезаписывают результаты друг друга.

## Ограничить число участников: `SemaphoreSlim`

Семафор — счётчик разрешений. `Wait`/`WaitAsync` забирает разрешение (или ждёт), `Release` возвращает. С `WaitAsync` это главный инструмент асинхронного кода: ограничить параллельные запросы или защитить секцию с `await`.

```csharp
// At most `limit` operations run at once; returns the peak concurrency actually observed.
public static async Task<int> PeakConcurrency(int jobs, int limit)
{
    using var semaphore = new SemaphoreSlim(limit, limit);
    int running = 0, peak = 0;

    async Task Job()
    {
        await semaphore.WaitAsync(); // before try: if the wait throws, there is nothing to release
        try
        {
            var now = Interlocked.Increment(ref running);
            Atomics.AtomicMax(ref peak, now);
            await Task.Delay(10);
            Interlocked.Decrement(ref running);
        }
        finally
        {
            semaphore.Release();
        }
    }

    await Task.WhenAll(Enumerable.Range(0, jobs).Select(_ => Job()));
    return peak;
}
```

`PeakConcurrency(30, 3)` никогда не возвращает больше 3. Порядок фиксирован: `WaitAsync` — **до** `try`, `Release` — в `finally`. Подробно, с подвохами, — в [модуле 18a](../18a-synchronization-primitives/basics.ru.md).

`SemaphoreSlim(1, 1)` — асинхронный аналог `lock`:

```csharp
// SemaphoreSlim(1, 1) is the standard async mutex: lock cannot contain await.
private static readonly SemaphoreSlim s_fileGate = new(1, 1);

public static async Task AppendAsync(List<string> log, string line)
{
    await s_fileGate.WaitAsync();
    try
    {
        await Task.Yield(); // simulated I/O while the "lock" is held
        log.Add(line);
    }
    finally
    {
        s_fileGate.Release();
    }
}
```

## Сигналы: события

Событие (event) — флаг, которого потоки ждут. Не путайте с событиями C# (`event`).

| Тип | Как работает |
|---|---|
| `ManualResetEventSlim` | ворота: `Set` открывает для всех, пока не вызван `Reset` |
| `AutoResetEvent` | турникет: `Set` пропускает ровно одного ожидающего и сам закрывается |
| `ManualResetEvent` | как `ManualResetEventSlim`, но объект ядра |
| `CountdownEvent` | открывается, когда счётчик дошёл до нуля |
| `Barrier` | N участников ждут друг друга в конце каждой фазы |

Ворота — запустить потоки одновременно:

```csharp
// ManualResetEventSlim is a gate: once set, it lets everyone through until Reset.
public static int StartTogether(int workers)
{
    using var start = new ManualResetEventSlim(false);
    var passed = 0;
    var threads = Enumerable.Range(0, workers).Select(_ => new Thread(() =>
    {
        start.Wait();
        Interlocked.Increment(ref passed);
    })).ToList();
    threads.ForEach(t => t.Start());
    start.Set(); // releases all waiters at once
    threads.ForEach(t => t.Join());
    return passed;
}
```

Дождаться N работников:

```csharp
// CountdownEvent: wait until N workers have reported.
public static int[] FanOut(int workers)
{
    var results = new int[workers];
    using var done = new CountdownEvent(workers);
    for (var i = 0; i < workers; i++)
    {
        var index = i;
        ThreadPool.QueueUserWorkItem(_ =>
        {
            results[index] = index * index;
            done.Signal();
        });
    }
    done.Wait();
    return results;
}
```

`AutoResetEvent` не считает сигналы: два `Set` подряд без ожидающих оставляют один сигнал.

```csharp
// AutoResetEvent lets exactly one waiter through per Set, then closes itself.
// It does not count: two Sets with no waiter leave a single signal.
public static (bool First, bool Second) AutoDoesNotCount()
{
    using var signal = new AutoResetEvent(false);
    signal.Set();
    signal.Set();
    return (signal.WaitOne(0), signal.WaitOne(0));
}
```

Результат: `(True, False)`. Если сигналы нужно считать — используйте семафор.

## Данные потока: `ThreadLocal<T>` и `AsyncLocal<T>`

Иногда синхронизация не нужна вовсе: у каждого потока своя копия данных.

- **`ThreadLocal<T>`** — значение на поток; с `trackAllValues: true` в конце можно собрать все значения.
- **`[ThreadStatic]`** — статическое поле, своё у каждого потока; инициализатор срабатывает только в одном потоке ([подвох](expert.ru.md#инициализатор-threadstatic)).
- **`AsyncLocal<T>`** — значение на логический поток выполнения: переходит через `await`, даже если продолжение выполняется в другом потоке. Так устроены `Activity.Current` и области логирования.

```csharp
// Each thread counts into its own slot without locks; Values combines them at the end.
public static (int Total, int Slots) LocalCounters(int threads, int perThread)
{
    using var local = new ThreadLocal<int>(() => 0, trackAllValues: true);
    var workers = Enumerable.Range(0, threads).Select(_ => new Thread(() =>
    {
        for (var i = 0; i < perThread; i++) local.Value++;
    })).ToList();
    workers.ForEach(t => t.Start());
    workers.ForEach(t => t.Join());
    return (local.Values.Sum(), local.Values.Count);
}
```

`LocalCounters(4, 10_000)` возвращает `(40000, 4)`: четыре потока, четыре ячейки, ни одной блокировки.

## Однократная инициализация: `Lazy<T>`

`Lazy<T>` вычисляет значение при первом обращении к `Value`. Режим по умолчанию (`ExecutionAndPublication`) гарантирует, что фабрика выполнится один раз, даже если `Value` запросили сразу 8 потоков:

```csharp
private static readonly Lazy<Settings> s_settings = new(() => Settings.Load());
public static Settings Current => s_settings.Value;
```

Режимы и подвох с кешированием исключения — в [продвинутой теории](advanced.ru.md#однократная-инициализация).

## Асинхронная координация

В асинхронном коде потоки не блокируют — ждут задачи:

| Задача | Механизм |
|---|---|
| Защитить секцию с `await` | `SemaphoreSlim(1, 1)` + `WaitAsync` |
| Превратить обратный вызов в `Task` | `TaskCompletionSource` |
| Производитель–потребитель | `Channel<T>` |
| Остановить много операций | `CancellationTokenSource.Cancel` |
| Дождаться всех | `Task.WhenAll` |

```csharp
// CancellationToken is a one-way broadcast signal: many listeners, one Cancel.
public static async Task<int> StopWorkers(int workers)
{
    using var cts = new CancellationTokenSource();
    var stopped = 0;
    var tasks = Enumerable.Range(0, workers).Select(_ => Task.Run(async () =>
    {
        try { await Task.Delay(Timeout.Infinite, cts.Token); }
        catch (OperationCanceledException) { Interlocked.Increment(ref stopped); }
    })).ToArray();
    await cts.CancelAsync();
    await Task.WhenAll(tasks);
    return stopped;
}
```

## Межпроцессная синхронизация: `Mutex`

`Mutex` с именем виден всем процессам компьютера. Классика — «запущена только одна копия программы»:

```csharp
// The classic "only one copy of the app" check. createdNew is false if the name already exists.
public static (bool FirstCreated, bool SecondCreated) SingleInstance(string name)
{
    using var first = new Mutex(initiallyOwned: false, name, out var firstCreated);
    using var second = new Mutex(initiallyOwned: false, name, out var secondCreated);
    return (firstCreated, secondCreated);
}
```

Второй `Mutex` с тем же именем открывает существующий объект: `createdNew == false`. Освободить мьютекс может только поток, который его захватил.

## Какой механизм выбрать

```mermaid
flowchart TD
    A[Общие данные между потоками] --> B{Можно не делить?}
    B -- да --> C[ThreadLocal / AsyncLocal / копия]
    B -- нет --> D{Одна переменная?}
    D -- да --> E[Interlocked]
    D -- нет --> F{Есть await внутри?}
    F -- да --> G[SemaphoreSlim 1,1 + WaitAsync]
    F -- нет --> H{Другие процессы?}
    H -- да --> I[Mutex с именем]
    H -- нет --> J{Читают намного чаще, чем пишут?}
    J -- да --> K[ReaderWriterLockSlim или неизменяемые данные]
    J -- нет --> L[lock с Lock]
```

Для очередей и словарей между потоками лучше готовая [потокобезопасная коллекция](../06a-collections-catalog/advanced.ru.md#потокобезопасные-коллекции-атомарно-но-не-всё) или `Channel<T>`: свои блокировки не нужны.

## Ошибки новичка

- ❌ `lock (this)` или `lock (typeof(X))` → ✅ закрытое поле `private readonly Lock _lock = new()`.
- ❌ `volatile` для счётчика → ✅ `Interlocked.Increment`.
- ❌ Проверка вне блокировки, изменение внутри → ✅ проверка и изменение под одной блокировкой.
- ❌ `await` внутри `lock` (не компилируется) или `.Wait()` вместо `await` → ✅ `SemaphoreSlim.WaitAsync`.
- ❌ `Release` не в `finally` → ✅ `try`/`finally`: исключение не должно оставлять блокировку захваченной.
- ❌ `Mutex` или `Semaphore` внутри одного процесса → ✅ `lock` или `SemaphoreSlim`: они в десятки раз дешевле.
- ❌ `AutoResetEvent` для подсчёта сигналов → ✅ `SemaphoreSlim`.

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md) — сценарии для каждого механизма
- Основы: [18 · Многопоточность](../18-concurrency/overview.ru.md), [10 · Async/await](../10-async-await/overview.ru.md)
- `SemaphoreSlim`, асинхронные блокировки, `RateLimiter`: [18a · Примитивы синхронизации](../18a-synchronization-primitives/overview.ru.md)
- Потокобезопасные коллекции: [06a · Справочник коллекций .NET](../06a-collections-catalog/overview.ru.md)
- Без привязки к языку: [синхронизация в ОС](../../../operating-systems/modules/04-synchronization/overview.ru.md), [взаимоблокировки](../../../operating-systems/modules/05-deadlocks/overview.ru.md)

## Источники

- [Overview of synchronization primitives](https://learn.microsoft.com/dotnet/standard/threading/overview-of-synchronization-primitives)
- [The lock statement](https://learn.microsoft.com/dotnet/csharp/language-reference/statements/lock)
- [`System.Threading.Lock` class](https://learn.microsoft.com/dotnet/api/system.threading.lock)
- [`Interlocked` class](https://learn.microsoft.com/dotnet/api/system.threading.interlocked)
- [`SemaphoreSlim` class](https://learn.microsoft.com/dotnet/api/system.threading.semaphoreslim)
- [EventWaitHandle, AutoResetEvent, CountdownEvent, ManualResetEvent](https://learn.microsoft.com/dotnet/standard/threading/eventwaithandle-autoresetevent-countdownevent-manualresetevent)
- [Lazy initialization](https://learn.microsoft.com/dotnet/framework/performance/lazy-initialization)
