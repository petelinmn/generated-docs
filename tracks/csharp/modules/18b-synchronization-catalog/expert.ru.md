---
title: "Справочник механизмов синхронизации .NET: экспертная теория"
lang: ru
track: csharp
kind: module
doc: expert
slug: 18b-synchronization-catalog
part: 3
tags: [synchronization, lock, monitor, memory-model, interlocked, spin-lock, semaphore, mutex, reader-writer-lock, barrier, thread-local, async-local]
versions: ".NET 11, C# 15"
status: verified
updated: 2026-12-22
---

# Справочник механизмов синхронизации .NET: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [продвинутую теорию](advanced.ru.md). Здесь — как каждый механизм устроен внутри, сколько стоит, полный справочник, подвохи с реальным выводом и вопросы с собеседований.

> Закрытые поля (`_owningThreadId`, `m_waitHandle` и т. п.) — детали реализации .NET 11. Они прочитаны отражением в [Ex12_Internals.cs](code/Examples/Ex12_Internals.cs) и проверены тестами `SyncInternalsTests`; в другой версии runtime они могут отличаться.

## Под капотом

### Два уровня: пространство пользователя и ядро

Каждый механизм сначала пытается обойтись без операционной системы: атомарная инструкция процессора, затем короткое активное ожидание (spinning). Только если ресурс не освободился, поток **блокируется** — засыпает на объекте ядра и не тратит процессор. Пробуждение потока — это переключение контекста: единицы микросекунд.

```mermaid
flowchart LR
    A[Захват] --> B{Свободно?<br/>одна атомарная операция}
    B -- да --> C[Вошли: ~25 нс]
    B -- нет --> D[Короткое ожидание<br/>SpinWait]
    D --> E{Освободилось?}
    E -- да --> C
    E -- нет --> F[Сон на объекте ядра<br/>микросекунды]
    F --> C
```

Механизмы *Slim*, `Lock` и `Monitor` проходят весь этот путь. `Mutex`, `Semaphore`, `AutoResetEvent` и `ManualResetEvent` — сразу объекты ядра: каждая операция — системный вызов даже без конкуренции.

### `Monitor` и заголовок объекта

`lock (object)` хранит состояние блокировки в самом объекте. В заголовке каждого объекта CoreCLR есть слово, в котором умещается **тонкая блокировка** (thin lock): номер потока-владельца и счётчик повторных входов. Если появляется конкуренция, вызывается `Monitor.Wait` или слово уже занято хеш-кодом, блокировка «раздувается» (inflation) до **блока синхронизации** (sync block) — отдельной структуры во внутренней таблице runtime с очередью ожидающих.

Формат проверен опытом: программа читала 32-битное слово заголовка прямо перед указателем на MethodTable объекта (x64, .NET 11, управляемый номер потока `2`):

```text
fresh:            0x00000000
lock:             0x00000002   thin lock: thread id in the low 16 bits
nested lock:      0x00010002   recursion counter starts at bit 16
after unlock:     0x00000000
GetHashCode():    0x0E1B46D2   bits 26 and 27 set, the hash 0x21B46D2 in the low 26 bits
lock after hash:  0x08000001   bit 27 only: the low bits are now a sync block index (1)
after contention: 0x08000002   a waiting thread inflated another object to sync block 2
```

Хеш-код переживает раздувание: после `lock` `GetHashCode()` вернул то же значение — он переехал в sync block. Раскладка битов совпадает с константами в исходном коде runtime (`syncblk.h`).

### `System.Threading.Lock`

Появился в .NET 9. Это отдельный объект с полями `_owningThreadId`, `_state`, `_recursionCount`, `_spinCount`, `_waiterStartTimeMs`, `_waitEventOrCondition`. Реализация полностью на C#, без заголовка объекта и таблицы блоков синхронизации, поэтому захват быстрее: 27 нс против 31 нс у `lock (object)` в нашем замере.

```csharp
    // System.Threading.Lock keeps the owner's managed thread id and a recursion count.
    // CS9216 fires on any conversion of a Lock to object, not only inside lock(...): here it is intended.
#pragma warning disable CS9216
    public static (int Owner, uint Recursion) LockState()
    {
        var gate = new Lock();
        using (gate.EnterScope())
        using (gate.EnterScope())
            return ((int)Field(gate, "_owningThreadId")!, (uint)Field(gate, "_recursionCount")!);
    }
#pragma warning restore CS9216
```

Внутри двух вложенных `EnterScope` поле `_owningThreadId` равно `Environment.CurrentManagedThreadId`, а `_recursionCount` — `1`: первый вход не считается повторным. Число итераций ожидания подстраивается под нагрузку (статические поля `s_maxSpinCount`, `s_minSpinCountForAdaptiveSpin`).

Компилятор распознаёт тип: `lock (x)`, где `x` — `Lock`, превращается в `using (x.EnterScope())`. Если `Lock` преобразован в `object` или интерфейс, `lock` по нему — это снова `Monitor`, и компилятор предупреждает CS9216. Предупреждение срабатывает при **любом** таком преобразовании, например при передаче `Lock` в параметр типа `object`.

### Атомарные операции и модель памяти

`Interlocked` компилируется в одну инструкцию процессора: на x64 — с префиксом `lock` (`lock xadd`, `lock cmpxchg`), на ARM64 — атомарные инструкции LSE или пара `ldaxr`/`stlxr`. Каждая такая операция — **полный барьер** памяти: ни чтения, ни записи не переносятся через неё.

Модель памяти .NET разрешает компилятору и процессору переставлять обычные чтения и записи, не меняя результат для одного потока. `Volatile.Read` — чтение с семантикой acquire (последующие операции не переносятся перед ним), `Volatile.Write` — запись с семантикой release (предыдущие не переносятся после). На x64 обычные загрузки и сохранения уже почти так упорядочены, поэтому `Volatile` там почти ничего не стоит; на ARM64 это отдельные инструкции `ldar`/`stlr`. Поэтому код без барьеров, который «работает на моей машине», может ломаться на ARM-сервере.

`Interlocked.MemoryBarrier()` — полный барьер без операции; `Interlocked.MemoryBarrierProcessWide()` заставляет все процессоры выполнить барьер (дорого, для асимметричных схем синхронизации).

### `SpinLock` и `SpinWait`

`SpinLock` — структура с одним полем `int _owner`. Без отслеживания владельца в нём хранится счётчик, с отслеживанием (`enableThreadOwnerTracking: true`) — номер потока, поэтому только во втором режиме повторный вход распознаётся (`LockRecursionException`), а в первом поток просто зависает на самом себе.

`SpinWait` — счётчик итераций: первые итерации крутят `Thread.SpinWait` с растущим числом пауз, затем начинают уступать процессор (`Thread.Yield`, `Thread.Sleep(0)`, `Thread.Sleep(1)`). Граница — `SpinWait.SpinCountForSpinBeforeWait = 35`: после стольких итераций высокоуровневые примитивы переходят к блокировке.

### `SemaphoreSlim`

| Поле | Назначение |
|---|---|
| `m_currentCount`, `m_maxCount` | счётчик разрешений и максимум |
| `m_lockObjAndDisposed` | объект для `Monitor`: под ним меняется счётчик, на нём спят синхронные `Wait` |
| `m_waitCount`, `m_countOfWaitersPulsedToWake` | синхронные ожидающие |
| `m_asyncHead`, `m_asyncTail` | двусвязный список асинхронных ожидающих: каждый узел `TaskNode` — наследник `Task<bool>`, его и возвращает `WaitAsync` |
| `m_waitHandle` | `ManualResetEvent`, создаётся только при обращении к `AvailableWaitHandle` |

```csharp
// SemaphoreSlim and ManualResetEventSlim create a kernel event only when someone asks for a WaitHandle.
public static (bool Before, bool After) SemaphoreWaitHandleIsLazy()
{
    using var semaphore = new SemaphoreSlim(1);
    var before = Field(semaphore, "m_waitHandle") is not null;
    _ = semaphore.AvailableWaitHandle;
    return (before, Field(semaphore, "m_waitHandle") is not null);
}

public static (bool Before, bool After) EventWaitHandleIsLazy()
{
    using var gate = new ManualResetEventSlim();
    var before = Field(gate, "m_eventObj") is not null;
    _ = gate.WaitHandle;
    return (before, Field(gate, "m_eventObj") is not null);
}
```

`SemaphoreWaitHandleIsLazy()` возвращает `(False, True)`: объект ядра появился только после обращения к `AvailableWaitHandle`. Асинхронные ожидающие освобождаются с головы списка, синхронные — через `Monitor`; общего порядка между ними нет.

### `ManualResetEventSlim`, `CountdownEvent`, `Barrier`

`ManualResetEventSlim` хранит в одном `int m_combinedState` флаг «установлено», число ожидающих и число итераций ожидания: значение `18350080` — это `35 << 19`. `Wait` сначала крутится `SpinCount` итераций (35 на многоядерной машине, 1 на одноядерной), затем блокируется на внутреннем объекте `m_lock` — в .NET 11 это `Lock`. Объект ядра `m_eventObj` создаётся, только если кто-то запросил `WaitHandle` (`EventWaitHandleIsLazy()` → `(False, True)`).

Высокоуровневые примитивы собраны из него:

```csharp
// Higher-level primitives are built from lower-level ones.
public static IReadOnlyList<string> BuildingBlocks() =>
[
    $"ManualResetEventSlim.m_lock: {typeof(ManualResetEventSlim).GetField("m_lock", Private)!.FieldType.Name}",
    $"CountdownEvent._event: {typeof(CountdownEvent).GetField("_event", Private)!.FieldType.Name}",
    $"Barrier._oddEvent: {typeof(Barrier).GetField("_oddEvent", Private)!.FieldType.Name}",
    $"SpinLock._owner: {typeof(SpinLock).GetField("_owner", Private)!.FieldType.Name}",
    $"Mutex handle: {typeof(WaitHandle).GetField("_waitHandle", Private)!.FieldType.Name}",
];
```

- `CountdownEvent` — счётчик `_currentCount` и `ManualResetEventSlim _event`, который устанавливается, когда счётчик дошёл до нуля.
- `Barrier` — упакованный в один `int` счётчик участников (всего и пришедших), номер фазы `long _currentPhase` и **два** события `_oddEvent` и `_evenEvent`, чередующиеся по чётности фазы. Пока опоздавшие участники выходят из ожидания фазы n по одному событию, другое уже сброшено для фазы n + 1.

### `ReaderWriterLockSlim`

Счётчики читателей и писателей (`_owners`, `_numWriteWaiters`, `_numReadWaiters` и др.) защищены внутренним спин-локом `_spinLock`. События ядра для ожидания (`_writeEvent`, `_readEvent`, `_upgradeEvent`, `_waitUpgradeEvent`) создаются при первой необходимости. Каждый поток хранит в `[ThreadStatic]`-поле `t_rwc` список `ReaderWriterCount` — сколько раз он держит каждый экземпляр блокировки. Поэтому блокировка привязана к потоку, обнаруживает рекурсию и не работает через `await`.

### Объекты ядра

`Mutex`, `Semaphore`, `EventWaitHandle` (база `AutoResetEvent` и `ManualResetEvent`) наследуют `WaitHandle` и хранят только `SafeWaitHandle _waitHandle` — дескриптор объекта ОС. На Windows это объекты ядра: каждая операция — системный вызов (около 600 нс в нашем замере), зато `WaitHandle.WaitAny` и `WaitAll` ждут сразу нескольких (до 64 дескрипторов), а с именем объект виден другим процессам.

В Linux таких объектов ядра нет, и runtime реализует их сам. Именованный `Mutex` — это файл в разделяемой памяти: пока один процесс держал `learn-18b-x`, в его память был отображён файл `/run/user/1000/.dotnet/shm/session1036/learn-18b-x` (то есть `$XDG_RUNTIME_DIR/.dotnet/shm/session<номер сеанса>/<имя>`). Второй процесс получил `WaitOne(0) == False`, а после освобождения мьютекса первым — `WaitOne(5000) == True` (проверено на Ubuntu 24.04 в WSL, .NET 11). Каталог принадлежит пользователю, поэтому по умолчанию такой мьютекс виден только процессам этого пользователя.

### `TaskCompletionSource`, `CancellationTokenSource`, данные потока

- `TaskCompletionSource` — обёртка над одним полем `Task _task`: `SetResult` завершает задачу и запускает её продолжения.
- `CancellationTokenSource` — состояние `_state`; список обратных вызовов `_registrations`, таймер `_timer` и объект ядра `_kernelEvent` создаются только по требованию.
- `ThreadLocal<T>` — номер ячейки (`_idComplement`) в массиве, который каждый поток хранит в `[ThreadStatic]`-поле; с `trackAllValues: true` ячейки ещё связаны в список (`_linkedSlot`) для `Values`.
- `AsyncLocal<T>` — ключ в неизменяемом словаре внутри `ExecutionContext`. Запись создаёт новый словарь (copy-on-write) в текущем контексте; вызывающий метод держит ссылку на старый контекст и изменения не видит.
- `Lazy<T>` — `_state` (режим и сохранённое исключение), `_factory` и `_value`; после успешного вычисления фабрика обнуляется.

### Стоимость

Пара «захватить и отпустить» без конкуренции, 2 000 000 повторений (объекты ядра — 200 000), Release-сборка, .NET 11, 20 логических процессоров, лучший из двух прогонов:

| Механизм | нс |
|---|---|
| `Interlocked.Increment` | 7.2 |
| `ReaderWriterLockSlim`, чтение / запись | 25.2 / 25.0 |
| `lock` с `Lock` | 26.8 |
| `SpinLock` | 27.0 |
| `ManualResetEventSlim.Set` + `Reset` | 26.9 |
| `lock (object)` | 31.2 |
| `SemaphoreSlim.Wait` / `WaitAsync` | 57.7 / 58.8 |
| `AutoResetEvent.Set` + `WaitOne` | 576 |
| `Semaphore` | 596 |
| `Mutex` | 656 |

С конкуренцией картина другая: 4 потока по 500 000 операций заняли 47 мс с `Interlocked`, 294 мс с `SemaphoreSlim` и 483 мс с `lock` по `Lock`. Под конкуренцией стоимость определяют ожидание и передача строки кэша между ядрами, а не сам примитив; результат сильно зависит от машины и длины секции. Для своих решений измеряйте BenchmarkDotNet ([модуль 19](../19-performance/overview.ru.md)).

## Справочник

### Все механизмы

| Тип | Пространство имён | Появился | Уровень | Основные операции |
|---|---|---|---|---|
| `lock`, `Monitor` | `System.Threading` | .NET Framework 1.1 | пользователь → ядро | `Enter`, `TryEnter`, `Exit`, `Wait`, `Pulse`, `PulseAll`, `IsEntered` |
| `Lock` | то же | .NET 9 | пользователь → ядро | `Enter`, `TryEnter`, `EnterScope`, `Exit`, `IsHeldByCurrentThread` |
| `Interlocked` | то же | 1.1; `And`/`Or` — .NET 5 | процессор | `Increment`, `Decrement`, `Add`, `Exchange`, `CompareExchange`, `And`, `Or`, `Read`, `MemoryBarrier` |
| `Volatile` | то же | 4.5 | процессор | `Read`, `Write` |
| `SpinLock`, `SpinWait` | то же | 4.0 | пользователь | `Enter`, `TryEnter`, `Exit`; `SpinOnce`, `SpinUntil` |
| `SemaphoreSlim` | то же | 4.0 | пользователь → ядро | `Wait`, `WaitAsync`, `Release`, `CurrentCount` |
| `ReaderWriterLockSlim` | то же | 3.5 | пользователь → ядро | `Enter/TryEnter/Exit` + `ReadLock`, `UpgradeableReadLock`, `WriteLock` |
| `ManualResetEventSlim` | то же | 4.0 | пользователь → ядро | `Set`, `Reset`, `Wait`, `IsSet` |
| `CountdownEvent` | то же | 4.0 | пользователь → ядро | `Signal`, `AddCount`, `TryAddCount`, `Wait`, `Reset` |
| `Barrier` | то же | 4.0 | пользователь → ядро | `SignalAndWait`, `AddParticipant`, `RemoveParticipant`, `CurrentPhaseNumber` |
| `Mutex` | то же | 1.1 | ядро | `WaitOne`, `ReleaseMutex`, `OpenExisting`, `TryOpenExisting` |
| `Semaphore` | то же | 2.0 | ядро | `WaitOne`, `Release` |
| `AutoResetEvent`, `ManualResetEvent`, `EventWaitHandle` | то же | 1.1 / 2.0 | ядро | `Set`, `Reset`, `WaitOne` |
| `WaitHandle` | то же | 1.1 | ядро | `WaitAny`, `WaitAll`, `SignalAndWait` |
| `Lazy<T>`, `LazyInitializer` | `System`, `System.Threading` | 4.0 | — | `Value`, `IsValueCreated`; `EnsureInitialized` |
| `ThreadLocal<T>` | `System.Threading` | 4.0 | — | `Value`, `Values`, `IsValueCreated` |
| `AsyncLocal<T>` | то же | 4.6 | — | `Value`, обработчик изменения |
| `TaskCompletionSource`, `TaskCompletionSource<T>` | `System.Threading.Tasks` | 4.0; необобщённый — .NET 5 | — | `SetResult`, `TrySetResult`, `SetException`, `SetCanceled` |
| `CancellationTokenSource` | `System.Threading` | 4.0; `CancelAsync` — .NET 8 | — | `Cancel`, `CancelAfter`, `CreateLinkedTokenSource` |
| `ConcurrentExclusiveSchedulerPair` | `System.Threading.Tasks` | 4.5 | — | `ConcurrentScheduler`, `ExclusiveScheduler`, `Complete` |
| `Channel<T>` | `System.Threading.Channels` | .NET Core 3.0 | — | `CreateBounded`, `CreateUnbounded`, `Writer`, `Reader` |
| `RateLimiter` | `System.Threading.RateLimiting` | .NET 7 | — | см. [модуль 18a](../18a-synchronization-primitives/expert.ru.md) |
| `ReaderWriterLock` | `System.Threading` | 1.1, устарел | ядро | используйте `ReaderWriterLockSlim` |

### Исключения неверного использования

| Действие | Исключение и сообщение |
|---|---|
| `Monitor.Wait` вне `lock` | `SynchronizationLockException`: Object synchronization method was called from an unsynchronized block of code. |
| `Monitor.Exit`, `Lock.Exit`, `SpinLock.Exit` не владельцем | `SynchronizationLockException`: The calling thread does not hold the lock. |
| `SemaphoreSlim.Release` сверх максимума | `SemaphoreFullException`: Adding the specified count to the semaphore would cause it to exceed its maximum count. |
| повторное чтение `ReaderWriterLockSlim` | `LockRecursionException`: Recursive read lock acquisitions not allowed in this mode. |
| запись при удерживаемом чтении | `LockRecursionException`: Write lock may not be acquired with read lock held. … |
| повторный `SpinLock.Enter` с отслеживанием | `LockRecursionException`: The calling thread already holds the lock. |
| `ReleaseMutex` не владельцем | `ApplicationException`: Object synchronization method was called from an unsynchronized block of code. |
| ожидание брошенного мьютекса | `AbandonedMutexException`: The wait completed due to an abandoned mutex. |
| `CountdownEvent.Signal` при нуле | `InvalidOperationException`: Invalid attempt made to decrement the event's count below zero. |
| исключение в действии `Barrier` | `BarrierPostPhaseException`: The postPhaseAction failed with an exception. |

### Ошибки компиляции

| Код | Когда |
|---|---|
| CS1996 | `await` внутри `lock` — и по `object`, и по `Lock` |
| CS0185 | `lock` по значимому типу (`int`, структура) |
| CS0206 | `Interlocked.Increment(ref obj.Property)`: свойство нельзя передать по `ref` |
| CS9216 (предупреждение) | `Lock` преобразован в `object` или интерфейс: `lock` будет на `Monitor` |

### Ожидание с таймаутом и отменой

- Таймаут — `int` миллисекунд или `TimeSpan`; бесконечность — `Timeout.Infinite` (`-1`) или `Timeout.InfiniteTimeSpan`. Методы с таймаутом возвращают `bool`: `false` значит «не дождались».
- `CancellationToken` принимают все *Slim*-примитивы, `CountdownEvent.Wait`, `Barrier.SignalAndWait`, `SemaphoreSlim.WaitAsync`; при отмене — `OperationCanceledException`. Объекты ядра токен не принимают: используйте `WaitHandle.WaitAny([handle, token.WaitHandle])`.
- Любой `Task` можно ждать с отменой и таймаутом: `task.WaitAsync(timeout, token)` (.NET 6).

## Подвохи

### `SpinLock` в `readonly`-поле

```csharp
static readonly SpinLock s_broken = new(enableThreadOwnerTracking: true);
var taken = false;
s_broken.Enter(ref taken);   // taken = true, but on a copy
s_broken.Exit();             // SynchronizationLockException
```

`SynchronizationLockException: The calling thread does not hold the lock.` Каждый вызов метода у `readonly`-поля структуры работает с защитной копией: захвачена одна копия, а освобождается другая. Поле `SpinLock` не должно быть `readonly`, и его нельзя передавать по значению.

### `SpinLock` без отслеживания зависает на себе

```csharp
var spin = new SpinLock(enableThreadOwnerTracking: false);
bool first = false, second = false;
spin.Enter(ref first);
spin.TryEnter(50, ref second);   // second = false after 50 ms
```

Без отслеживания `SpinLock` не знает владельца: повторный `Enter` того же потока ждёт сам себя вечно (`TryEnter` с таймаутом вернул `false`). `SpinLock` не реентерабелен ни в каком режиме.

### Потерянный `Pulse`

```csharp
var gate = new object();
lock (gate) Monitor.Pulse(gate);
lock (gate) Console.WriteLine(Monitor.Wait(gate, 50));   // False
```

Сигнал без ожидающих теряется. Состояние (флаг) хранится отдельно, `Wait` — в цикле по флагу ([пример](advanced.ru.md#условная-переменная-monitorwait-и-pulseall)).

### `AutoResetEvent` не считает

```csharp
var signal = new AutoResetEvent(false);
signal.Set();
signal.Set();
Console.WriteLine($"{signal.WaitOne(0)} {signal.WaitOne(0)}");   // True False
```

Событие — флаг, а не счётчик. Для подсчёта — `SemaphoreSlim`.

### `Lazy<T>` кеширует исключение

```csharp
var attempts = 0;
var lazy = new Lazy<int>(() => throw new InvalidOperationException($"attempt {++attempts}"));
// lazy.Value → "attempt 1", lazy.Value again → "attempt 1"
```

В режиме по умолчанию фабрика больше не вызывается: второе обращение бросает то же исключение. Повторяемую ошибку даёт `LazyThreadSafetyMode.PublicationOnly`.

### Инициализатор `[ThreadStatic]`

```csharp
static class PerThread
{
    [ThreadStatic] public static int Value = 42;
    static PerThread() { }
}
// main thread: 42, another thread: 0
```

Инициализатор — часть статического конструктора, а он выполняется один раз, в потоке, который первым обратился к классу. Остальные потоки видят `default`: когда главный поток первым прочитал `Value`, он получил 42, а другой поток — 0; когда первым был другой поток, наоборот — главный 0, другой 42 (проверено). Для значения по умолчанию на каждый поток — `ThreadLocal<T>` с фабрикой.

### `AsyncLocal` не возвращается из вызова

```csharp
s_requestId.Value = "outer";
await Inner();                          // sets s_requestId.Value = "inner"
Console.WriteLine(s_requestId.Value);   // outer
```

Изменение действует внутри `Inner` и его вызовов. Значение, нужное вызывающему, возвращайте результатом.

### Синхронные продолжения `TaskCompletionSource`

```csharp
var tcs = new TaskCompletionSource();
tcs.Task.ContinueWith(_ => Work(), TaskContinuationOptions.ExecuteSynchronously);
tcs.SetResult();   // Work() runs here, on this thread, before SetResult returns
```

В опыте продолжение выполнилось в потоке, вызвавшем `SetResult`; с `TaskCreationOptions.RunContinuationsAsynchronously` — в другом. Если `SetResult` вызывается под блокировкой, а продолжение пытается её взять, получится взаимоблокировка.

### `volatile` не делает `++` атомарным

```csharp
static volatile int s_count;
// 4 threads × 1 000 000 times: s_count++;
// result: 2 098 912 (Interlocked.Increment: 4 000 000)
```

`volatile` упорядочивает чтения и записи, но `++` — это чтение, сложение и запись, и между ними вклиниваются другие потоки.

### `Lock` как `object`

```csharp
Lock gate = new();
object o = gate;   // warning CS9216
lock (o) { }       // Monitor on the Lock object, not Lock.Enter
```

Код компилируется и работает, но блокировка по `o` и по `gate` — разные механизмы, и они друг друга не исключают. Храните `Lock` в поле типа `Lock`.

## Чек-лист code review

1. **Что защищено.** Для каждой блокировки понятно, какие поля и какой инвариант она охраняет; проверка и действие («если нет — добавить», «если хватает — списать») под одной блокировкой.
2. **Освобождение.** `Release`, `Exit`, `ReleaseMutex`, `ExitWriteLock` — в `finally`; `WaitAsync` — до `try`.
3. **Нет `await` под привязанным к потоку механизмом.** `Monitor`, `Lock`, `Mutex`, `ReaderWriterLockSlim`, `SpinLock` не удерживаются через `await`; в асинхронном коде — `SemaphoreSlim`.
4. **Нет чужого кода под блокировкой.** События, обратные вызовы, виртуальные методы, `SetResult` без `RunContinuationsAsynchronously` вызываются после выхода.
5. **Порядок и таймауты.** Несколько блокировок берутся в одном порядке; ожидания имеют таймаут или токен отмены.
6. **Правильный уровень.** Нет `Mutex`/`Semaphore`/`AutoResetEvent` там, где хватает примитивов внутри процесса; нет блокировки там, где хватает `Interlocked` или неизменяемых данных.
7. **Повторная проверка после ожидания.** После `WaitAsync` или `Monitor.Wait` состояние проверяется заново: пока поток ждал, другой мог уже сделать работу.

### Пример ревью

Изменение: провайдер токена доступа запрашивает токен один раз и отдаёт его всем.

```csharp
public sealed class TokenProvider(Func<Task<string>> fetch)
{
    private string? _token;
    private readonly SemaphoreSlim _gate = new(1);

    public async Task<string> GetAsync()
    {
        if (_token != null) return _token;
        await _gate.WaitAsync();
        var token = await fetch();
        _token = token;
        _gate.Release();
        return token;
    }
}
```

Замечания ревьюера:

- 🔴 **Строки 10–13:** `Release` не в `finally`. Если `fetch` бросит исключение, семафор останется занятым навсегда: в опыте после одной ошибки сети следующий вызов не завершился и за секунду — все последующие запросы зависают.
- 🔴 **Строки 9–11:** после `WaitAsync` нет повторной проверки `_token`. Все, кто пришёл до первого ответа, стоят в очереди и по очереди снова вызывают `fetch`: 10 одновременных вызовов дали 10 запросов токена вместо одного.
- 🟡 **Строка 4:** `new SemaphoreSlim(1)` без максимума: лишний `Release` молча превратит его в семафор на 2 участника. Нужно `new(1, 1)`.
- 🟡 **Сигнатура:** нет `CancellationToken` — вызывающий не может перестать ждать.

Исправленный код:

```csharp
public sealed class TokenProvider(Func<Task<string>> fetch)
{
    private string? _token;
    private readonly SemaphoreSlim _gate = new(1, 1);

    public async Task<string> GetAsync(CancellationToken cancellationToken = default)
    {
        if (Volatile.Read(ref _token) is { } cached) return cached;
        await _gate.WaitAsync(cancellationToken);
        try
        {
            if (_token is { } loaded) return loaded; // another caller fetched it while we waited
            var token = await fetch();
            Volatile.Write(ref _token, token);
            return token;
        }
        finally
        {
            _gate.Release();
        }
    }
}
```

В опыте: 10 одновременных вызовов — 1 запрос токена; после ошибки первой попытки вторая вернула токен. Ловушка для ревьюера: чтение `_token` **до** семафора — не гонка данных. Запись ссылки атомарна, строка неизменяема, а `Volatile.Read` гарантирует, что увидим полностью созданный объект; в худшем случае поток просто пойдёт ждать семафор.

## Компромиссы и альтернативы

| Задача | По умолчанию | Когда другое |
|---|---|---|
| Секция без `await` | `lock` с `Lock` | `Interlocked` — одна переменная; `SpinLock` — секция из нескольких инструкций при высокой конкуренции, после замера; `ReaderWriterLockSlim` — долгое чтение, много читателей |
| Секция с `await` | `SemaphoreSlim(1, 1)` | асинхронная блокировка по ключу ([18a](../18a-synchronization-primitives/advanced.ru.md)); актор/канал — одна задача владеет состоянием |
| Общие данные, редко меняются | неизменяемый снимок + `Interlocked.Exchange` | `ReaderWriterLockSlim`, если копирование слишком дорого |
| Ждать событие | `TaskCompletionSource` (async), `ManualResetEventSlim` (потоки) | `Monitor.Wait` — сложное условие над общим состоянием |
| Дождаться N | `Task.WhenAll` | `CountdownEvent` — потоки или заранее неизвестные задачи; `Barrier` — повторяющиеся фазы |
| Между процессами | `Mutex` с именем | файл-блокировка (`FileShare.None`), блокировка в БД или Redis — между машинами |
| Ограничить нагрузку | `SemaphoreSlim` | `RateLimiter` — отказ вместо ожидания, лимит в секунду |

## Вопросы с собеседований

<details>
<summary>1. Чем <code>System.Threading.Lock</code> отличается от <code>lock (object)</code>?</summary>

`Lock` (.NET 9) — отдельный тип с собственным состоянием (владелец, счётчик повторов, адаптивное ожидание), реализованный на C#. `lock (object)` использует `Monitor`: тонкую блокировку в заголовке объекта, которая при конкуренции раздувается до блока синхронизации. `Lock` быстрее (27 против 31 нс в замере) и не позволяет случайно заблокировать чужой объект. Компилятор превращает `lock` по `Lock` в `EnterScope`; если привести `Lock` к `object`, получится снова `Monitor` и предупреждение CS9216. Условной переменной (`Wait`/`Pulse`) у `Lock` нет.
</details>

<details>
<summary>2. Почему внутри <code>lock</code> нельзя <code>await</code>?</summary>

`Monitor` и `Lock` привязаны к потоку: освободить блокировку должен тот же поток. После `await` продолжение может выполниться в другом потоке, и `Exit` бросил бы `SynchronizationLockException`; кроме того, блокировка держалась бы на всё время ожидания. Компилятор запрещает это ошибкой CS1996. В асинхронном коде используют `SemaphoreSlim(1, 1)` с `WaitAsync`.
</details>

<details>
<summary>3. Делает ли <code>volatile</code> операцию <code>++</code> потокобезопасной?</summary>

Нет. `volatile` даёт порядок и видимость отдельных чтений и записей, но `++` — это три шага. В опыте 4 потока по миллиону увеличений дали 2 098 912 вместо 4 000 000. Нужен `Interlocked.Increment` или блокировка.
</details>

<details>
<summary>4. Как сделать атомарной операцию, для которой нет метода в <code>Interlocked</code>?</summary>

CAS-циклом: прочитать текущее значение, вычислить новое и записать через `Interlocked.CompareExchange(ref x, next, current)`; если вернулось не `current` — значит, кто-то успел изменить, повторить с новым значением. Функция в цикле должна быть чистой: она может выполниться несколько раз. Так устроены `ImmutableInterlocked.Update` и atomic max из примеров.
</details>

<details>
<summary>5. Чем <code>SemaphoreSlim</code> отличается от <code>Semaphore</code>, а <code>ManualResetEventSlim</code> — от <code>ManualResetEvent</code>?</summary>

*Slim*-версии работают в пространстве пользователя: атомарные операции, короткое ожидание, затем блокировка на внутреннем объекте; объект ядра создают лениво, только если запросили `WaitHandle`. Они в 10–20 раз дешевле (58 против 596 нс в замере), а `SemaphoreSlim` умеет `WaitAsync`. Версии без *Slim* — объекты ядра: работают между процессами (с именем) и с `WaitHandle.WaitAny`/`WaitAll`.
</details>

<details>
<summary>6. Почему <code>Monitor.Wait</code> всегда вызывают в цикле?</summary>

Между `Pulse` и моментом, когда проснувшийся поток снова захватит блокировку, другой поток может изменить состояние; кроме того, `PulseAll` будит всех, а условие выполнилось, может быть, для одного. Поэтому после пробуждения условие проверяют заново: `while (!condition) Monitor.Wait(gate)`. А сигнал без ожидающих теряется — значит, состояние должно храниться в поле, а не в самом факте `Pulse`.
</details>

<details>
<summary>7. Что такое брошенный мьютекс?</summary>

Мьютекс, поток-владелец которого завершился, не вызвав `ReleaseMutex`. Следующий ожидающий получает мьютекс вместе с `AbandonedMutexException` — сигналом, что защищённые данные могли остаться в промежуточном состоянии. После исключения поток уже владеет мьютексом и должен его освободить.
</details>

<details>
<summary>8. Зачем у <code>ReaderWriterLockSlim</code> режим обновляемого чтения?</summary>

Чтобы «проверить, потом при необходимости записать» без разрыва. Если бы два читателя одновременно захотели перейти к записи, каждый ждал бы, пока другой отпустит чтение, — взаимоблокировка. Поэтому переход из обычного чтения запрещён (`LockRecursionException`), а обновляемое чтение может держать только один поток: он читает вместе с остальными и единственный может перейти к записи.
</details>

<details>
<summary>9. <code>AutoResetEvent</code> или <code>SemaphoreSlim(0)</code> для передачи сигналов?</summary>

`AutoResetEvent` — флаг: несколько `Set` без ожидающих оставляют один сигнал. `SemaphoreSlim` считает: каждый `Release` пропустит одного `Wait`. Если сигналы нельзя терять (каждый — единица работы), нужен семафор. Кроме того, `SemaphoreSlim` дешевле и поддерживает `WaitAsync`.
</details>

<details>
<summary>10. Почему <code>TaskCompletionSource</code> создают с <code>RunContinuationsAsynchronously</code>?</summary>

Без флага продолжения `await` выполняются синхронно в потоке, который вызвал `SetResult`. Этот поток может застрять в чужом коде, а если он держит блокировку, продолжение, которое пытается её взять, даст взаимоблокировку. С флагом продолжения уходят в пул потоков (в опыте — другой поток).
</details>

<details>
<summary>11. Чем <code>ThreadLocal&lt;T&gt;</code> отличается от <code>AsyncLocal&lt;T&gt;</code>?</summary>

`ThreadLocal` — значение на физический поток: после `await` продолжение может оказаться в другом потоке и увидеть чужое значение. `AsyncLocal` — значение на логический поток выполнения: хранится в `ExecutionContext` и переходит через `await`, `Task.Run`, запуск потоков. Изменение `AsyncLocal` внутри вызванного метода не возвращается к вызывающему.
</details>

<details>
<summary>12. Какой режим <code>Lazy&lt;T&gt;</code> выбрать, если фабрика может временно падать?</summary>

`PublicationOnly`: исключение не кешируется, следующий `Value` попробует снова. Цена — при гонке фабрика выполнится несколькими потоками (в опыте 8 раз из 8), сохранится первый результат. Режим по умолчанию `ExecutionAndPublication` выполняет фабрику один раз, но кеширует и исключение.
</details>

<details>
<summary>13. Подвох: почему <code>SpinLock</code> в <code>readonly</code>-поле не работает?</summary>

`SpinLock` — изменяемая структура. Обращение к методу `readonly`-поля структуры работает с защитной копией: `Enter` захватывает одну копию, `Exit` освобождает другую, незахваченную, — `SynchronizationLockException`. Поле не должно быть `readonly`, структуру нельзя копировать.
</details>

<details>
<summary>14. Подвох: почему поле <code>[ThreadStatic] static int x = 42;</code> в другом потоке равно 0?</summary>

Инициализатор статического поля — часть статического конструктора, а он выполняется один раз — в потоке, который первым обратился к типу. Остальные потоки получают `default`. Для начального значения в каждом потоке — `ThreadLocal<T>` с фабрикой.
</details>

<details>
<summary>15. Нужен ли <code>Volatile</code>, если код использует <code>lock</code>?</summary>

Нет. Захват и освобождение блокировки — барьеры: всё, что записано под блокировкой, видно следующему владельцу. `Volatile.Read`/`Write` нужны в коде без блокировок: флаг публикации, двойная проверка, lock-free структуры. На x64 их отсутствие часто незаметно, на ARM64 код ломается.
</details>

<details>
<summary>16. Как избежать взаимоблокировки при переводе денег между двумя счетами?</summary>

Захватывать блокировки счетов всегда в одном глобальном порядке, например по возрастанию `Id`, независимо от направления перевода. Тогда цикл ожидания «A ждёт B, B ждёт A» невозможен. Дополнительно — `TryEnter` с таймаутом и повтор. Решение — [упражнение 4](exercises.ru.md).
</details>

<details>
<summary>17. Почему объекты ядра в десятки раз дороже <code>lock</code>?</summary>

Каждая операция с `Mutex`, `Semaphore` или `EventWaitHandle` — системный вызов с переходом в ядро и обратно, даже если объект свободен (около 600 нс в замере). `lock` и *Slim*-примитивы без конкуренции обходятся одной атомарной инструкцией в пространстве пользователя (около 25 нс) и уходят в ядро только при настоящем ожидании.
</details>

## Шпаргалка

| Нужно | Бери |
|---|---|
| счётчик, флаг, замена ссылки | `Interlocked` |
| секция без `await` | `lock` с `private readonly Lock` |
| секция с `await` | `SemaphoreSlim(1, 1)`, `WaitAsync` до `try`, `Release` в `finally` |
| не больше N одновременно | `SemaphoreSlim(N, N)` |
| редко пишут, часто читают | неизменяемый снимок или `ReaderWriterLockSlim` |
| ждать условие над состоянием | `Monitor.Wait` в цикле + `PulseAll` |
| запустить всех сразу | `ManualResetEventSlim` |
| дождаться N | `Task.WhenAll`, `CountdownEvent` |
| фазы | `Barrier` |
| обратный вызов → `Task` | `TaskCompletionSource(RunContinuationsAsynchronously)` |
| очередь между потоками | `Channel<T>` |
| остановить всё | `CancellationTokenSource` |
| своё значение в потоке / в async-потоке | `ThreadLocal<T>` / `AsyncLocal<T>` |
| вычислить один раз | `Lazy<T>`, `LazyInitializer` |
| одна копия программы | `Mutex` с именем |

## Связанные материалы

- Пререквизиты: [продвинутая теория](advanced.ru.md), [18 · Многопоточность](../18-concurrency/expert.ru.md)
- `SemaphoreSlim`, `RateLimiter`, `Parallel.ForEachAsync`: [18a · Примитивы синхронизации](../18a-synchronization-primitives/expert.ru.md)
- Измерение: [19 · Производительность](../19-performance/overview.ru.md)
- Потокобезопасные и неизменяемые коллекции: [06a · Справочник коллекций .NET](../06a-collections-catalog/expert.ru.md)
- Без привязки к языку: [ОС: синхронизация](../../../operating-systems/modules/04-synchronization/overview.ru.md), [ОС: взаимоблокировки](../../../operating-systems/modules/05-deadlocks/overview.ru.md)

## Источники

- [`System.Threading.Lock` source (dotnet/runtime)](https://github.com/dotnet/runtime/blob/main/src/libraries/System.Private.CoreLib/src/System/Threading/Lock.cs)
- [`SemaphoreSlim` source](https://github.com/dotnet/runtime/blob/main/src/libraries/System.Private.CoreLib/src/System/Threading/SemaphoreSlim.cs)
- [`ManualResetEventSlim` source](https://github.com/dotnet/runtime/blob/main/src/libraries/System.Private.CoreLib/src/System/Threading/ManualResetEventSlim.cs)
- [Sync block and thin lock (`syncblk.h`)](https://github.com/dotnet/runtime/blob/main/src/coreclr/vm/syncblk.h)
- [.NET memory model](https://github.com/dotnet/runtime/blob/main/docs/design/specs/Memory-model.md)
- [Overview of synchronization primitives](https://learn.microsoft.com/dotnet/standard/threading/overview-of-synchronization-primitives)
- [Managed threading best practices](https://learn.microsoft.com/dotnet/standard/threading/managed-threading-best-practices)
- [The lock statement and `System.Threading.Lock`](https://learn.microsoft.com/dotnet/csharp/language-reference/statements/lock)
