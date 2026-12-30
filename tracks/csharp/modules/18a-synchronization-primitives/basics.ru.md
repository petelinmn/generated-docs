---
title: "Примитивы синхронизации: базовая теория"
lang: ru
track: csharp
kind: module
doc: basics
slug: 18a-synchronization-primitives
part: 3
tags: [semaphore,mutex,reader-writer-lock,async-lock,synchronization,rate-limiting,concurrency]
versions: ".NET 11, C# 15; System.Threading.RateLimiting 11.0.0 (код проверен запуском на .NET 10 SDK, C# 14)"
status: verified
updated: 2026-12-30
---

# Примитивы синхронизации: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [async/await](../10-async-await/basics.ru.md), [многопоточность: гонки и `lock`](../18-concurrency/basics.ru.md) · **Время:** ~2 ч

## О чём этот модуль

Когда несколько задач работают одновременно, им приходится договариваться о доступе к общему: счётчику, файлу, соединению с базой, чужому API с лимитом запросов. В [прошлом модуле](../18-concurrency/basics.ru.md) для этого был `lock`: он пускает **одного** участника и ждёт его, блокируя поток. Но `lock` нельзя совмещать с `await`, и он не умеет «пустить не больше трёх».

Здесь разбирается основной инструмент для асинхронного кода — `SemaphoreSlim` — и карта остальных примитивов. К концу модуля читатель умеет:

- выбрать примитив под задачу из таблицы ниже;
- ограничить число одновременных операций;
- ждать разрешение с таймаутом и отменой, не теряя и не размножая разрешения;
- объяснить, почему без синхронизации счётчик теряет обновления.

## Какую задачу решает каждый примитив

Аналогия: парковка. `lock` — одно место и шлагбаум; семафор — парковка на N мест: заезжает тот, для кого есть место, остальные ждут у въезда, а уезжая, водитель освобождает место. Мьютекс на уровне системы — единственный ключ от гаража на весь дом.

```mermaid
flowchart LR
    T1[задача 1] --> S{{семафор: 3 разрешения}}
    T2[задача 2] --> S
    T3[задача 3] --> S
    T4[задача 4<br/>ждёт] -.-> S
    S --> R[(общий ресурс)]
```

| Задача | Примитив |
|---|---|
| один участник, синхронный код | `lock` на `System.Threading.Lock` |
| один участник вокруг `await` | `SemaphoreSlim(1, 1)` |
| не больше N одновременно | `SemaphoreSlim(N)` |
| много читателей, один писатель | `ReaderWriterLockSlim` |
| один владелец на весь компьютер | именованный `Mutex` |
| ждать сигнала | `TaskCompletionSource`, `ManualResetEventSlim` |
| дождаться N событий | `CountdownEvent`, `Task.WhenAll` |
| этапы, общие для участников | `Barrier` |
| лимит с очередью и отказом | `RateLimiter` |

Почти все строки таблицы разбирает [продвинутый уровень](advanced.ru.md); устройство и стоимость каждого механизма описывает [справочник 18b](../18b-synchronization-catalog/overview.ru.md). Здесь — основа, на которой строится остальное.

## Блокирующее и асинхронное ожидание

Поток операционной системы — дорогой ресурс: у веб-сервера их несколько десятков, а запросов тысячи. Когда `lock` или `Wait()` ждёт, поток стоит и ничего не делает, а если таких потоков наберётся много, сервер перестанет обслуживать новые запросы. `await` устроен иначе: ожидающая задача отдаёт поток обратно в пул и продолжится, когда освободится нужное. Поэтому в асинхронном коде ожидают через `WaitAsync`, а не через `Wait`.

Второе ограничение `lock`: его владелец привязан к потоку. После `await` продолжение может выполниться уже на другом потоке, и «отпустить» замок оттуда нельзя; компилятор запрещает `await` внутри `lock`. У семафора владельца нет: разрешение можно вернуть с любого потока, поэтому он работает с `await`.

## Почему общий счётчик теряет обновления

Запись `counter++` выглядит одной операцией, но состоит из трёх: прочитать значение, прибавить единицу, записать обратно. Если два потока прочитали `5`, оба запишут `6`, и одно прибавление пропадёт. Это **гонка данных** (data race). Защита — сделать трёх шагов неделимыми: пустить в этот участок кода одного участника за раз. Семафор на `(1, 1)` делает именно это, а для простых счётчиков есть ещё `Interlocked.Increment`, который выполняет операцию атомарно на уровне процессора.

## SemaphoreSlim

**Семафор** — это счётчик разрешений. `Wait`/`WaitAsync` забирает одно разрешение и ждёт, если их нет; `Release` возвращает. `new SemaphoreSlim(3, 3)` — три свободных разрешения из трёх возможных (второй аргумент — максимум). Версия `WaitAsync` не блокирует поток во время ожидания, поэтому подходит для кода с `await`.

Три правила:

1. `WaitAsync` — до `try`, `Release` — в `finally`: если ожидание не удалось, освобождать нечего.
2. Освобождать только то, что получили: после таймаута или отмены `Release` не вызывают.
3. Задавать максимум: без него лишний `Release` молча увеличит лимит.

Класс `Gate` оборачивает семафор: `TryRunAsync` выполняет действие, если разрешение удалось получить за время `timeout`, и возвращает `false`, если нет.

```csharp
// Example: SemaphoreSlim beyond the basics - timeouts, cancellation and a result per job.
// Module: csharp/18a-synchronization-primitives (basics)
// Tests: dotnet test --filter "FullyQualifiedName~Gate"
namespace Examples;

#region gate
public sealed class Gate(int permits) : IDisposable
{
    private readonly SemaphoreSlim _semaphore = new(permits, permits);

    public int Free => _semaphore.CurrentCount;

    // Returns false when no permit became free in time; nothing has to be released then.
    public async Task<bool> TryRunAsync(Func<Task> action, TimeSpan timeout, CancellationToken token = default)
    {
        if (!await _semaphore.WaitAsync(timeout, token)) return false;
        try
        {
            await action();
            return true;
        }
        finally
        {
            _semaphore.Release();   // only after a successful wait
        }
    }

    public void Dispose() => _semaphore.Dispose();
}
#endregion

#region throttle
public static class Throttled
{
    // Results keep the order of the input, although the jobs finish in any order.
    public static async Task<TResult[]> SelectAsync<T, TResult>(
        IEnumerable<T> source, int maxConcurrency,
        Func<T, CancellationToken, Task<TResult>> selector, CancellationToken token = default)
    {
        using var semaphore = new SemaphoreSlim(maxConcurrency);
        var tasks = source.Select(async item =>
        {
            await semaphore.WaitAsync(token);
            try { return await selector(item, token); }
            finally { semaphore.Release(); }
        });
        // WhenAll finishes only after every task has, so disposing the semaphore is safe.
        return await Task.WhenAll(tasks);
    }
}
#endregion
```

- `WaitAsync(timeout, token)` возвращает `false`, если разрешение не освободилось, и бросает `OperationCanceledException` при отмене.
- `CurrentCount` — только для наблюдения: к следующей строке значение может измениться.
- Класс `Throttled` во втором блоке файла ограничивает параллелизм: задачи для всех элементов создаются сразу, но выполняют работу только `maxConcurrency` из них. Результаты идут в порядке входных элементов, хотя задачи завершаются в любом порядке.

## Таймаут и отмена: что считать успехом

У `WaitAsync` три исхода, и код должен различать каждый. Разрешение получено: можно работать и обязательно вернуть его в `finally`. Время вышло: метод вернул `false`, разрешения у вызывающего нет, возвращать нечего, нужно решить, что делать с отказом (повторить позже, вернуть клиенту ответ «сервис занят», пропустить задачу). Операция отменена: бросается `OperationCanceledException`, разрешения тоже нет. Типичная ошибка — вызвать `Release` во всех трёх случаях: после отказа семафор получит лишнее разрешение, и предел перестанет работать. В `Gate.TryRunAsync` этого нет по построению: `Release` стоит внутри `try`, который начинается только после успешного `WaitAsync`.

## Запускаемый пример

Программа проверяет четыре вещи: предел параллелизма в `Throttled`, отказ `Gate` по таймауту, разницу между семафором с максимумом и без него, потерянные обновления счётчика. Файл `Ex01_SemaphoreSlim.cs` подключён к консольному проекту как есть.

```csharp
using Examples;

// 1. Throttle: at most 3 jobs at the same time
var running = 0;
var peak = 0;
var results = await Throttled.SelectAsync(Enumerable.Range(1, 10), 3, async (n, token) =>
{
    var now = Interlocked.Increment(ref running);
    int seen;
    do { seen = peak; } while (now > seen && Interlocked.CompareExchange(ref peak, now, seen) != seen);
    await Task.Delay(50 - n * 3, token);   // later items finish sooner
    Interlocked.Decrement(ref running);
    return n * n;
});
Console.WriteLine($"results: {string.Join(",", results)}");
Console.WriteLine($"peak concurrency: {peak}");

// 2. Gate with a timeout
using var gate = new Gate(1);
var hold = new TaskCompletionSource();
var first = gate.TryRunAsync(() => hold.Task, TimeSpan.FromSeconds(1));
await Task.Delay(50);
Console.WriteLine($"free while busy: {gate.Free}");
var second = await gate.TryRunAsync(() => Task.CompletedTask, TimeSpan.FromMilliseconds(100));
Console.WriteLine($"second got in: {second}");
hold.SetResult();
Console.WriteLine($"first finished: {await first}, free now: {gate.Free}");

// 3. Release without a wait and no maximum
var unbounded = new SemaphoreSlim(1);
unbounded.Release();
Console.WriteLine($"no max: count {unbounded.CurrentCount}");
var bounded = new SemaphoreSlim(1, 1);
try { bounded.Release(); } catch (SemaphoreFullException) { Console.WriteLine("SemaphoreFullException"); }

// 4. Lost updates without synchronization vs with a semaphore
var counter = 0;
await Task.WhenAll(Enumerable.Range(0, 8).Select(_ => Task.Run(() => { for (var i = 0; i < 100_000; i++) counter++; })));
Console.WriteLine($"unsynchronized: {(counter == 800_000 ? "exact" : "lost updates")}");
var safe = 0;
var sem = new SemaphoreSlim(1, 1);
await Task.WhenAll(Enumerable.Range(0, 8).Select(_ => Task.Run(async () =>
{
    for (var i = 0; i < 10_000; i++) { await sem.WaitAsync(); try { safe++; } finally { sem.Release(); } }
})));
Console.WriteLine($"with semaphore: {safe}");
```

Вывод:

```text
results: 1,4,9,16,25,36,49,64,81,100
peak concurrency: 3
free while busy: 0
second got in: False
first finished: True, free now: 1
no max: count 2
SemaphoreFullException
unsynchronized: lost updates
with semaphore: 80000
```

### Разбор

- `results: 1,4,9,…,100` — результаты стоят в порядке входа, хотя задержка убывала с номером и поздние элементы заканчивались раньше.
- `peak concurrency: 3` — в каждый момент работало не больше трёх задач, как заказано. Десять задач создались сразу, но семафор пропускал по три.
- `free while busy: 0` — единственное разрешение `Gate` занято первой задачей, удерживаемой через `TaskCompletionSource`.
- `second got in: False` — вторая задача ждала 100 мс, не дождалась и ушла, не вызывая `Release`: в `TryRunAsync` он стоит только после успешного ожидания.
- `first finished: True, free now: 1` — после завершения первой разрешение вернулось.
- `no max: count 2` — у семафора без максимума лишний `Release` молча поднял число разрешений до двух: теперь «в одно место» пустит двоих. `SemaphoreFullException` у семафора с максимумом превращает ту же ошибку в явное исключение.
- `unsynchronized: lost updates` — `counter++` состоит из чтения, прибавления и записи, потоки перетирают друг друга. Значение недетерминированно, но сумма обычно меньше `800000`. С семафором результат точный: `80000`.

## Когда использовать

| Ситуация | Подход |
|---|---|
| не больше 5 одновременных запросов к чужому API | `SemaphoreSlim(5)` или `Parallel.ForEachAsync` с `MaxDegreeOfParallelism` |
| защита общего состояния вокруг `await` | `SemaphoreSlim(1, 1)` (см. асинхронный замок в [продвинутом уровне](advanced.ru.md)) |
| защита короткого синхронного участка | `lock` |
| запретить второй запуск программы | именованный `Mutex` (см. [продвинутый уровень](advanced.ru.md)) |
| лимит «N запросов в секунду» с отказом | `RateLimiter`, см. [рецепт ограничения частоты](../../recipes/rate-limiting/basics.ru.md) |
| не подходит: распределённая блокировка между серверами | внешний механизм (блокировка в базе, [Redis](../../../redis/overview.ru.md)); семафор живёт в одном процессе |

| Критерий | `lock` | `SemaphoreSlim` | `Mutex` | `ReaderWriterLockSlim` |
|---|---|---|---|---|
| работает с `await` | нет | да | нет | нет |
| число участников | один | N | один | много читателей, один писатель |
| область действия | процесс | процесс | компьютер (именованный) | процесс |
| стоимость | минимальная | низкая | высокая (ядро ОС) | средняя |

Аналоги в других языках: Python `asyncio.Semaphore` и `threading.Lock` ([asyncio](../../../python/modules/14-asyncio/basics.ru.md)), горутины и каналы в Go.

## Попробуйте сами

1. В `Throttled.SelectAsync` передайте `maxConcurrency = 1`. Каким станет `peak`, изменится ли порядок результатов?
2. Создайте `new SemaphoreSlim(1)` без максимума и вызовите `Release` три раза подряд. Сколько задач теперь пройдут через `WaitAsync` без ожидания?
3. Уберите `Release` из `finally` в `Gate.TryRunAsync` и вызовите метод дважды с таймаутом 100 мс. Что вернёт второй вызов?

<details><summary>Ответы</summary>

1. `peak` будет `1`, порядок результатов не изменится: он определяется порядком входа, а не завершения.
2. Четыре: исходное разрешение плюс три добавленных (`CurrentCount` станет 4). Именно поэтому максимум нужно задавать.
3. `false`: разрешение единственное и не освобождено первым вызовом, второй дожидается таймаута. Это и есть утечка разрешений.

</details>

## Типичные ошибки новичков

- ❌ `Release` без успешного `Wait`.
- ❌ `Wait()` в асинхронном коде. ✅ `await WaitAsync()`.
- ❌ Повторный захват внутри уже захваченного `SemaphoreSlim(1,1)`: взаимная блокировка с самим собой.
- ❌ Новый семафор на каждый вызов метода: он ничего не ограничивает.
- ❌ `Release` не в `finally`: исключение в действии навсегда занимает разрешение.

## Итоги

- Семафор — счётчик разрешений; `SemaphoreSlim` с `WaitAsync` подходит для кода с `await`.
- `WaitAsync` перед `try`, `Release` в `finally`, освобождается только полученное.
- Максимум разрешений задавайте всегда: он превращает ошибку счёта в исключение.
- Семафор на N ограничивает параллелизм, а на `(1, 1)` работает как асинхронный `lock`.
- Без синхронизации общий счётчик теряет обновления.

**Дальше:** асинхронный замок, замок по ключу, чтение/запись, именованный мьютекс и сигналы — в [продвинутом уровне](advanced.ru.md).

## Связанные материалы

- [Многопоточность и синхронизация](../18-concurrency/overview.ru.md)
- Все механизмы синхронизации — назначение, устройство, стоимость: [18b · Справочник механизмов синхронизации .NET](../18b-synchronization-catalog/overview.ru.md)
- [Python: asyncio](../../../python/modules/14-asyncio/basics.ru.md)

## Источники

- [SemaphoreSlim](https://learn.microsoft.com/dotnet/api/system.threading.semaphoreslim)
- [Overview of synchronization primitives](https://learn.microsoft.com/dotnet/standard/threading/overview-of-synchronization-primitives)
