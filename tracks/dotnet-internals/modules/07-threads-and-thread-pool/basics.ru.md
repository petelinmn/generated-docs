---
title: "07 · Потоки и пул потоков: базовая теория"
lang: ru
track: dotnet-internals
kind: module
doc: basics
slug: 07-threads-and-thread-pool
part: 2
tags: [dotnet, clr, threads, thread-pool, concurrency, locks]
versions: ".NET 11"
status: draft
updated: 2027-01-01
---

# 07 · Потоки и пул потоков: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [async/await](../../../csharp/modules/10-async-await/overview.ru.md), [параллельность в C#](../../../csharp/modules/18-concurrency/overview.ru.md) · **Время:** ~1 ч

## О чём этот модуль

В распродажу сервис заказов начал отвечать по 15 секунд. Процессор загружен на 5%, база отвечает быстро, ошибок нет. Через десять минут само прошло. После модуля читатель умеет:

- объяснить, кто выполняет код программы;
- узнать голодание пула и найти его причину;
- защитить общие данные от двух потоков.

## Модель: мастерская с рабочими

Потоки — рабочие. Нанять нового долго, и каждому нужно место. Поэтому в мастерской постоянная бригада и общая лента заданий: освободился — взял следующее. Это **пул потоков** (thread pool).

Если рабочий отправил заказ поставщику и **стоит у телефона**, его место пустует для всех. Если он оставил записку «позвоните, когда придёт» и взял другое задание, бригада справляется впятеро большей работой. Стоять у телефона — это `Thread.Sleep`, `.Result`, `.Wait()`. Записка — `await`.

```mermaid
flowchart LR
  Q["очередь заданий"] --> P1["поток 1"]
  Q --> P2["поток 2"]
  Q --> P3["поток N = число ядер"]
  P1 -->|"await: записка"| IO["сеть, диск, таймер"]
  IO -->|"готово: новое задание"| Q
```

## Кто выполняет код

`app.cs`:

```csharp
var thread = new Thread(() => Show("own thread")) { Name = "reports", IsBackground = true };
thread.Start();
thread.Join();
await Task.Run(() => Show("Task.Run"));
await Task.Factory.StartNew(() => Show("LongRunning"), TaskCreationOptions.LongRunning);

static void Show(string title) =>
    Console.WriteLine($"{title}: pool {Thread.CurrentThread.IsThreadPoolThread}, background {Thread.CurrentThread.IsBackground}");
```

```text
own thread: pool False, background True
Task.Run: pool True, background True
LongRunning: pool False, background True
```

- `Task.Run` отдаёт дело пулу.
- `LongRunning` просит отдельный поток: дело надолго займёт место.
- **Фоновый** поток не мешает программе закончиться. Поток, созданный через `new Thread`, по умолчанию не фоновый: программа ждёт его.

## Почему не создавать потоки самим

`app.cs`:

```csharp
using System.Diagnostics;

const int Count = 2000;
Measure("threads", () =>
{
    var threads = new Thread[Count];
    for (var i = 0; i < Count; i++) (threads[i] = new Thread(() => { })).Start();
    foreach (Thread thread in threads) thread.Join();
});
Measure("pool", () => Task.WaitAll(Enumerable.Range(0, Count).Select(_ => Task.Run(() => { })).ToArray()));

static void Measure(string title, Action action)
{
    action();
    long start = Stopwatch.GetTimestamp();
    action();
    Console.WriteLine($"{title}: {Stopwatch.GetElapsedTime(start).TotalMicroseconds / Count:0.0} us per item");
}
```

```text
threads: 259.1 us per item
pool: 1.3 us per item
```

Создать поток в сотни раз дороже, чем отдать дело пулу. Кроме того, каждый резервирует место под стек (в Windows 1,5 МБ, в Linux обычно 8 МБ адресов; физическая память занимается по мере использования), а тысяча работающих потоков дерётся за ядра.

## Голодание

Вернёмся к [примеру из обзора](overview.ru.md). В пуле готовы четыре потока. Сорок дел спят по секунде. Пул видит, что очередь не движется, и добавляет потоки — но не сразу, а по одному-два в секунду. Сорок первое дело, пустое, ждёт вместе со всеми.

Так выглядит и настоящая авария:

1. База стала отвечать на 200 мс дольше.
2. Код ждёт её через `.Result`, потоки заняты.
3. Запросы копятся быстрее, чем пул растёт.
4. Ждут все, даже проверка здоровья; балансировщик отключает сервер, остальным достаётся больше.

**Признаки:** процессор свободен, число потоков растёт, очередь пула не пуста.

`app.cs`:

```csharp
ThreadPool.GetMinThreads(out int workers, out _);
ThreadPool.GetMaxThreads(out int max, out _);
Console.WriteLine($"min = processors: {workers == Environment.ProcessorCount}, max {max}");
ThreadPool.SetMinThreads(2, 2);
using var gate = new ManualResetEventSlim();
for (var i = 0; i < 50; i++) ThreadPool.QueueUserWorkItem(_ => gate.Wait());
Thread.Sleep(200);
Console.WriteLine($"queue is not empty: {ThreadPool.PendingWorkItemCount > 0}");
gate.Set();
```

```text
min = processors: True, max 32767
queue is not empty: True
```

Минимум потоков равен числу ядер: до него потоки создаются сразу, выше — медленно. Поднять минимум (`SetMinThreads`) — обезболивающее на время, лечение — `await` до самого низа.

## Общие данные

`app.cs`:

```csharp
var gate = new Lock();
int count = 0, unsafeCount = 0;
long before = Monitor.LockContentionCount;
Parallel.For(0, 1_000_000, _ =>
{
    unsafeCount++;
    lock (gate) count++;
});
Console.WriteLine($"with lock {count}, without it {(unsafeCount < count ? "less" : "the same")}");
Console.WriteLine($"threads waited for the lock: {Monitor.LockContentionCount > before}");
int atomic = 0;
Parallel.For(0, 1_000_000, _ => Interlocked.Increment(ref atomic));
Console.WriteLine($"Interlocked {atomic}");
```

```text
with lock 1000000, without it less
threads waited for the lock: True
Interlocked 1000000
```

`unsafeCount++` — три шага: прочитать, прибавить, записать. Два потока читают одно число, и одно прибавление теряется. Ошибка непостоянная, поэтому тесты её часто не видят.

- **`lock`** пускает по одному. Класс `Lock` появился в .NET 9; раньше для этого брали `object`.
- **`Interlocked`** — одна неделимая операция над одним числом, быстрее.

## Когда использовать

| Средство | Подходит | Не подходит |
|---|---|---|
| `await` | ожидание сети, файлов, базы | вычисления |
| `Task.Run` | короткое вычисление, чтобы освободить интерфейс | обёртка вокруг ожидания на сервере |
| `Parallel.ForEach` | вычисления над массивом | запросы к сети |
| `Parallel.ForEachAsync` | много запросов с пределом | |
| `new Thread` | одна постоянная работа | короткие дела |
| `Channel<T>` | передача дел от одних другим | общий счётчик |

## Попробуйте сами

<details>
<summary>В примере голодания поставьте `SetMinThreads(40, 40)`. Что изменится?</summary>


Ожидание почти исчезнет: потоки создадутся сразу. Но при 80 делах всё повторится.


</details>

<details>
<summary>Замените `lock (gate) count++` на `Interlocked.Increment(ref count)` и измерьте время. Что быстрее?</summary>


`Interlocked`: нет входа и выхода. Но защитить два связанных поля он не сможет.


</details>

<details>
<summary>Уберите `IsBackground = true` и бесконечный цикл поместите в поток. Закончится ли программа?</summary>


Нет: обычный поток держит процесс.


</details>

## Ошибки новичка

- ❌ `.Result` и `.Wait()` в коде сервера → ✅ `await`.
- ❌ `Task.Run(() => db.Load())` «чтобы стало асинхронно» → ✅ `await db.LoadAsync()`.
- ❌ `lock (this)`, `lock (typeof(X))`, `lock ("строка")` → ✅ отдельное закрытое поле `Lock`.
- ❌ `await` внутри `lock` (не компилируется) → ✅ `SemaphoreSlim`.
- ❌ Долгий цикл в `Task.Run` → ✅ `LongRunning` или свой поток.

## Итоги

- Пул — постоянная бригада с очередью; в нём работает почти весь код.
- Ждать нужно без потока.
- Голодание: очередь растёт, процессор свободен.
- Общие данные — под `lock` или через `Interlocked`.

**Дальше:** что делает `await`, чтобы освободить поток и потом продолжить с того же места, — [модуль 08](../08-async-internals/overview.ru.md).

## Связанные материалы

- [Устройство async](../08-async-internals/overview.ru.md)
- [Проблемы с памятью](../06-memory-problems/overview.ru.md)
- [Примитивы синхронизации](../../../csharp/modules/18a-synchronization-primitives/overview.ru.md)
- [Операционные системы](../../../operating-systems/overview.ru.md)
- [Параллельность в Go](../../../go-concurrency/overview.ru.md)

## Источники

- [The managed thread pool](https://learn.microsoft.com/dotnet/standard/threading/the-managed-thread-pool)
- [Debug ThreadPool starvation](https://learn.microsoft.com/dotnet/core/diagnostics/debug-threadpool-starvation)
- [Lock class](https://learn.microsoft.com/dotnet/api/system.threading.lock)
