---
title: "Примитивы синхронизации: экспертная теория"
lang: ru
track: csharp
kind: module
doc: expert
slug: 18a-synchronization-primitives
part: 3
tags: [semaphore,mutex,reader-writer-lock,async-lock,synchronization,rate-limiting,concurrency]
versions: ".NET 11, C# 15; System.Threading.RateLimiting 11.0.0"
status: verified
updated: 2026-12-01
---

# Примитивы синхронизации: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Под капотом

Есть два семейства. **Объекты ядра** (`Mutex`, `Semaphore`, `EventWaitHandle`, наследники `WaitHandle`) управляются операционной системой, бывают именованными и обходятся дороже. **Лёгкие** (`SemaphoreSlim`, `ManualResetEventSlim`, `Lock`, `ReaderWriterLockSlim`) работают внутри процесса. `SemaphoreSlim` перед тем как заблокировать поток может недолго крутиться (spin-wait). `SemaphoreSlim.WaitAsync` вместо блокировки потока возвращает задачу, которая завершится при `Release`.

## Справочник

| Тип | Асинхронное ожидание | Реентерабельность | Привязка к потоку | Между процессами |
|---|---|---|---|---|
| `Lock` / `Monitor` | нет | да | да | нет |
| `SemaphoreSlim` | `WaitAsync` | нет | нет | нет |
| `Semaphore` | нет | нет | нет | именованный, только Windows |
| `Mutex` | нет | да | да | именованный |
| `ReaderWriterLockSlim` | нет | по политике | да | нет |
| `ManualResetEventSlim` | нет | — | нет | нет |
| `AutoResetEvent` | нет | — | нет | именованный `EventWaitHandle`, только Windows |

| `SemaphoreSlim` | Поведение |
|---|---|
| `new(initial)` / `new(initial, max)` | без максимума или с ним |
| `Wait`, `WaitAsync` | перегрузки с таймаутом и токеном; с таймаутом возвращают `bool` |
| `Release()`, `Release(n)` | вернуть разрешения; сверх максимума — `SemaphoreFullException` |
| `CurrentCount` | свободные разрешения |
| `AvailableWaitHandle` | дескриптор для совместного ожидания; успешное ожидание на нём не уменьшает счётчик |
| потокобезопасность | всё, кроме `Dispose` |
| порядок ожидающих | **не гарантирован**: ни FIFO, ни LIFO |

`System.Threading.Lock` реентерабелен, у него есть `EnterScope()` и `TryEnter(...)`. Оператор `lock` использует его особым образом только когда тип выражения — именно `Lock`; приведённый к `object`, он будет использоваться через `Monitor`, и это уже другая блокировка.

| Тип | Основные члены |
|---|---|
| `Monitor` | `Enter`, `TryEnter`, `Exit`, `Wait`, `Pulse`, `PulseAll` |
| `Semaphore` | `WaitOne`, `Release(n)`; конструктор с именем |
| `Mutex` | `WaitOne(timeout)`, `ReleaseMutex`, `TryOpenExisting` |
| `ReaderWriterLockSlim` | `Enter/TryEnter/Exit` для `ReadLock`, `UpgradeableReadLock`, `WriteLock` |
| `ManualResetEventSlim` | `Set`, `Reset`, `Wait(timeout, token)`, `IsSet` |
| `CountdownEvent` | `Signal`, `AddCount`, `TryAddCount`, `Wait`, `Reset` |
| `Barrier` | `SignalAndWait`, `AddParticipant`, `RemoveParticipant`, действие после фазы |
| `WaitHandle` | `WaitOne`, статические `WaitAny`, `WaitAll` |

## Именованные объекты и ОС

- Именованные `Semaphore` и `EventWaitHandle` — возможность Windows.
- Именованный `Mutex` работает и на Unix; по умолчанию он ограничен создавшим его пользователем.
- В Windows префикс `Global\` делает мьютекс видимым во всех сеансах, `Local\` (по умолчанию) — только в своём.

## RateLimiter

Пакет `System.Threading.RateLimiting` даёт `ConcurrencyLimiter`, `TokenBucketRateLimiter`, `FixedWindowRateLimiter` и `SlidingWindowRateLimiter`. Общий интерфейс — `AttemptAcquire` (без ожидания) и `AcquireAsync`; результат — «аренда» с `IsAcquired`.

```csharp
public static class Limiters
{
    public static ConcurrencyLimiter Create(int permits, int queue) => new(new ConcurrencyLimiterOptions
    {
        PermitLimit = permits,
        QueueLimit = queue,
        QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
    });

    // Unlike a semaphore, the limiter refuses when the queue is full instead of growing it.
    public static async Task<bool> TryRunAsync(RateLimiter limiter, Func<Task> action, CancellationToken token = default)
    {
        using var lease = await limiter.AcquireAsync(1, token);
        if (!lease.IsAcquired) return false;
        await action();
        return true;
    }
}
```

[Ex07_RateLimiting.cs](code/Examples/Ex07_RateLimiting.cs)

Отличие от семафора: очередь ограничена, и при переполнении вы получаете отказ, а не растущее число ожидающих. В ASP.NET Core на этом построено [ограничение запросов](../../recipes/rate-limiting/overview.ru.md).

## Подвохи

### Лишний Release без максимума

`new SemaphoreSlim(1)` после лишнего `Release()` имеет `CurrentCount == 2`: защита «по одному» молча исчезла. С `new SemaphoreSlim(1, 1)` будет `SemaphoreFullException`.

### Нет реентерабельности

Второй `Wait(0)` на захваченном `SemaphoreSlim(1,1)` возвращает `false` даже в том же потоке. `WaitAsync` без таймаута в этом месте повиснет навсегда.

### Порядок не FIFO

Нельзя рассчитывать, что пришедший раньше пройдёт раньше. Если нужен порядок — очередь ([`Channel<T>`](../18-concurrency/advanced.ru.md)) или лимитер с `OldestFirst`.

### `Lazy<Task<T>>` кэширует ошибку

Второе обращение вернёт ту же упавшую задачу, фабрика не запустится (есть тест).

### Mutex и другой поток

`ReleaseMutex` из потока, не владеющего мьютексом, бросает `ApplicationException`. После `await` продолжение может оказаться в другом потоке.

### Повышение чтения до записи

`EnterWriteLock` при удерживаемом `EnterReadLock` бросает `LockRecursionException`.

### Release возвращает прежний счётчик, а lock по object — другая блокировка

```csharp
var semaphore = new SemaphoreSlim(0, 5);
Console.WriteLine(semaphore.Release(3));     // 0
Console.WriteLine(semaphore.CurrentCount);   // 3

var gate = new Lock();
object boxed = gate;
lock (boxed)                                 // warning CS9216
    Console.WriteLine(gate.IsHeldByCurrentThread);   // False
```

`Release` сообщает число разрешений **до** вызова. Приведённый к `object` экземпляр `Lock` блокируется через `Monitor`, поэтому не исключает тех, кто использует его как `Lock`.

### Неверное использование бросает исключения

`CountdownEvent.Signal` после достижения нуля — `InvalidOperationException`; `Monitor.Exit` без захвата — `SynchronizationLockException`. Проверено тестами [ReferenceFactsTests](code/Tests/Tests.cs).

### Повторы при отказе лимитера

Получив отказ, не повторяйте сразу: увеличивайте паузу и добавляйте случайный разброс, иначе клиенты придут снова одновременно.

## SpinLock и SpinWait

`SpinLock` ждёт активно и годится только для очень коротких участков, где засыпание дороже самой работы. Это изменяемая структура: не храните её в `readonly`-поле и не копируйте.

```csharp
public sealed class SpinCounter
{
    // SpinLock is a mutable struct: never mark the field readonly and never copy it.
    private SpinLock _lock = new(enableThreadOwnerTracking: false);
    private long _value;

    public long Value => Interlocked.Read(ref _value);

    public void Increment()
    {
        var taken = false;
        try
        {
            _lock.Enter(ref taken);
            _value++;
        }
        finally
        {
            if (taken) _lock.Exit();
        }
    }

    // SpinWait yields progressively instead of burning a core in a tight loop.
    public static void Until(ref int flag)
    {
        var spinner = new SpinWait();
        while (Volatile.Read(ref flag) == 0) spinner.SpinOnce();
    }
}
```

[Ex08_Other.cs](code/Examples/Ex08_Other.cs)

Повторный захват не поддерживается: при включённом отслеживании владельца он бросает `LockRecursionException`, без него поток зависнет. `SpinWait` постепенно уступает процессор. Берите эти типы только после измерений: обычно `lock` лучше.

## Interlocked и Volatile

Одну переменную можно обновить без блокировки циклом «сравнить и заменить» (compare-and-swap):

```csharp
public static class Atomic
{
    // Compare-and-swap loop: retry if another thread changed the value in between.
    public static void Max(ref int target, int candidate)
    {
        var seen = Volatile.Read(ref target);
        while (candidate > seen)
        {
            var previous = Interlocked.CompareExchange(ref target, candidate, seen);
            if (previous == seen) return;
            seen = previous;
        }
    }
}
```

[Ex08_Other.cs](code/Examples/Ex08_Other.cs)

`CompareExchange` возвращает прежнее значение: если оно не то, что вы видели, повторяйте. Два связанных поля так не защитить. Подробнее о модели памяти — [модуль 18](../18-concurrency/expert.ru.md).

## LazyInitializer

Ленивая инициализация поля без отдельного объекта `Lazy<T>`:

```csharp
public sealed class Cache
{
    private Dictionary<string, int>? _map;

    // Under a race the factory may run more than once; only one result is published.
    public Dictionary<string, int> Map => LazyInitializer.EnsureInitialized(ref _map, () => []);
}
```

[Ex08_Other.cs](code/Examples/Ex08_Other.cs)

В этой перегрузке при гонке может быть создано несколько экземпляров, но сохранён только один. Если фабрика должна выполниться ровно раз, берите `Lazy<T>`. Сам словарь из примера не становится потокобезопасным.

## ThreadLocal

Каждый поток копит свой результат, и блокировка не нужна:

```csharp
public static class PerThread
{
    public static int Sum(int[] values)
    {
        using var partial = new ThreadLocal<int>(() => 0, trackAllValues: true);
        Parallel.ForEach(values, value => partial.Value += value);
        return partial.Values.Sum();
    }
}
```

[Ex08_Other.cs](code/Examples/Ex08_Other.cs)

`Values` доступно только при `trackAllValues: true`. `ThreadLocal<T>` не следует за `await` на другой поток; для этого есть `AsyncLocal<T>`.

## BlockingCollection

Блокирующая очередь «производитель — потребитель»:

```csharp
public static class Pipeline
{
    public static int Run(int items, int capacity)
    {
        using var queue = new BlockingCollection<int>(capacity);
        var consumer = Task.Run(() => queue.GetConsumingEnumerable().Sum());

        for (var i = 1; i <= items; i++) queue.Add(i);   // blocks while the queue is full
        queue.CompleteAdding();                          // lets the consumer finish

        return consumer.GetAwaiter().GetResult();
    }
}
```

[Ex08_Other.cs](code/Examples/Ex08_Other.cs)

Ожидание здесь занимает поток. В асинхронном коде используйте [`Channel<T>`](../18-concurrency/advanced.ru.md).

## Parallel.ForEachAsync

Асинхронный цикл с ограничением параллелизма без ручного семафора:

```csharp
public static class Bounded
{
    public static async Task<int> SumAsync(IEnumerable<int> source, int degree, CancellationToken token = default)
    {
        var sum = 0;
        var options = new ParallelOptions { MaxDegreeOfParallelism = degree, CancellationToken = token };
        await Parallel.ForEachAsync(source, options, async (item, itemToken) =>
        {
            await Task.Yield();
            Interlocked.Add(ref sum, item);
        });
        return sum;
    }
}
```

[Ex08_Other.cs](code/Examples/Ex08_Other.cs)

Перегрузки без `ParallelOptions` выполняют не больше `ProcessorCount` операций одновременно. Для ввода-вывода задавайте степень явно.

## Компромиссы и альтернативы

Часто лучшая синхронизация — отсутствие общего состояния: неизменяемые данные, `Channel<T>` (один владелец состояния), `Parallel.ForEachAsync` с `MaxDegreeOfParallelism`, `ConcurrentDictionary`, `Interlocked`. Между несколькими машинами примитивы из этого модуля не работают.

## Вопросы с собеседований

**1. Чем `SemaphoreSlim` отличается от `lock`?**

<details><summary>Ответ</summary>

Допускает N участников, умеет ждать асинхронно, не привязан к потоку и не реентерабелен.

</details>

**2. `SemaphoreSlim` против `Semaphore`?**

<details><summary>Ответ</summary>

Первый лёгкий и внутрипроцессный, с `WaitAsync`; второй — объект ядра, может быть именованным.

</details>

**3. Зачем второй аргумент конструктора?**

<details><summary>Ответ</summary>

Максимум: лишний `Release` станет ошибкой.

</details>

**4. Почему `WaitAsync` до `try`?**

<details><summary>Ответ</summary>

Если ожидание отменено, `finally` не должен освобождать неполученное разрешение.

</details>

**5. Подвох: гарантирует ли семафор очередь?**

<details><summary>Ответ</summary>

Нет.

</details>

**6. Почему `Mutex` нельзя использовать с `await`?**

<details><summary>Ответ</summary>

Он привязан к потоку, а продолжение может выполняться в другом.

</details>

**7. Что значит `AbandonedMutexException`?**

<details><summary>Ответ</summary>

Предыдущий владелец завершился, не освободив; мьютекс уже ваш, но данные подозрительны.

</details>

**8. Как сделать блокировку по ключу?**

<details><summary>Ответ</summary>

Словарь семафоров со счётчиком пользователей и удалением записи последним.

</details>

**9. Зачем `RunContinuationsAsynchronously`?**

<details><summary>Ответ</summary>

Чтобы код ожидающих не выполнялся внутри `TrySetResult` на потоке сигналящего.

</details>

**10. Когда `ReaderWriterLockSlim` хуже `lock`?**

<details><summary>Ответ</summary>

При коротких критических секциях или частых записях его накладные расходы не окупаются.

</details>

**11. Как ограничить число одновременных HTTP-запросов и отказывать при перегрузке?**

<details><summary>Ответ</summary>

`ConcurrencyLimiter` с `QueueLimit`.

</details>

**12. Подвох: можно ли вызывать `Dispose` семафора одновременно с другими методами?**

<details><summary>Ответ</summary>

Нет, `Dispose` не потокобезопасен.

</details>

## Шпаргалка

- `await s.WaitAsync(ct); try { ... } finally { s.Release(); }`
- `new SemaphoreSlim(n, n)`.
- Поток-привязанные: `Lock`, `Mutex`, `ReaderWriterLockSlim` — не через `await`.
- Порядок ожидающих не гарантирован.

## Связанные материалы

- [Многопоточность: модель памяти и lock-free](../18-concurrency/expert.ru.md)
- [Распределённый rate limiter](../../../system-design/recipes/distributed-rate-limiter/overview.ru.md)
- Все механизмы синхронизации — назначение, устройство, стоимость: [18b · Справочник механизмов синхронизации .NET](../18b-synchronization-catalog/overview.ru.md)

## Источники

- [SemaphoreSlim.Release](https://learn.microsoft.com/dotnet/api/system.threading.semaphoreslim.release)
- [Lock](https://learn.microsoft.com/dotnet/api/system.threading.lock)
- [System.Threading.RateLimiting](https://learn.microsoft.com/dotnet/api/system.threading.ratelimiting)
- [Semaphore](https://learn.microsoft.com/dotnet/api/system.threading.semaphore)
- [Semaphore and SemaphoreSlim](https://learn.microsoft.com/dotnet/standard/threading/semaphore-and-semaphoreslim)
- [SpinLock](https://learn.microsoft.com/dotnet/api/system.threading.spinlock)
- [LazyInitializer.EnsureInitialized](https://learn.microsoft.com/dotnet/api/system.threading.lazyinitializer.ensureinitialized)
- [Parallel.ForEachAsync](https://learn.microsoft.com/dotnet/api/system.threading.tasks.parallel.foreachasync)
