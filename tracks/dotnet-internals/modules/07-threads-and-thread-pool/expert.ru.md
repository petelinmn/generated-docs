---
title: "07 · Потоки и пул потоков: экспертная теория"
lang: ru
track: dotnet-internals
kind: module
doc: expert
slug: 07-threads-and-thread-pool
part: 2
tags: [dotnet, clr, threads, thread-pool, concurrency, locks]
versions: ".NET 11"
status: draft
updated: 2027-01-01
---

# 07 · Потоки и пул потоков: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~50 мин

## Кто видит запись

Запись одного потока другой может увидеть позже или не увидеть вовсе.

`app.cs`:

```csharp
bool seen = Run(new Plain()), volatileSeen = Run(new WithVolatile());
Console.WriteLine($"plain field: {(seen ? "stopped" : "still running after a second")}");
Console.WriteLine($"volatile field: {(volatileSeen ? "stopped" : "still running after a second")}");

static bool Run(IWork work)
{
    var thread = new Thread(work.Loop) { IsBackground = true };
    thread.Start();
    Thread.Sleep(500);
    work.Stop();
    return thread.Join(1000);
}

interface IWork { void Loop(); void Stop(); }
sealed class Plain : IWork { private bool _stop; public void Loop() { while (!_stop) { } } public void Stop() => _stop = true; }
sealed class WithVolatile : IWork { private volatile bool _stop; public void Loop() { while (!_stop) { } } public void Stop() => _stop = true; }
```

```text
plain field: still running after a second
volatile field: stopped
```

В `Plain` JIT заметил, что цикл поле не меняет, прочитал его один раз и крутится вечно. Чтение `volatile`-поля обязано каждый раз идти в память.

| Средство | Что обещает |
|---|---|
| `volatile`, `Volatile.Read` | после этого чтения видны записи, сделанные до парной `Volatile.Write` |
| `Volatile.Write` | предыдущие записи видны раньше этой |
| `Interlocked.*` | неделимость и полный барьер |
| `lock` | всё сделанное под блокировкой видно следующему вошедшему |
| `Interlocked.MemoryBarrier` | полный барьер без данных |

Правило простое: если не доказали обратное — `lock`. `volatile` годится для флага и для публикации готового неизменяемого объекта.

На x64 процессор сам соблюдает почти весь порядок, на Arm64 — нет. Ошибка, годами жившая на x64, проявляется после переезда на Arm.

## Как устроена блокировка

1. **Без соперника** — одна атомарная операция, десятки тактов.
2. **Коротко занята** — поток крутится в цикле, надеясь дождаться.
3. **Долго занята** — поток засыпает в ядре; проснуться стоит микросекунды.

`Monitor` на обычном объекте пишет в его заголовок ([модуль 03](../03-type-system-and-layout/overview.ru.md)); `Lock` хранит состояние в своих полях. Оба **повторные** (reentrant): владелец может войти ещё раз. `SemaphoreSlim` — нет: второй вход того же кода зависнет.

## Справочник

| Настройка | Переменная | Смысл |
|---|---|---|
| `System.Threading.ThreadPool.MinThreads` | `DOTNET_ThreadPool_ForceMinWorkerThreads` | минимум |
| `System.Threading.ThreadPool.MaxThreads` | `DOTNET_ThreadPool_ForceMaxWorkerThreads` | максимум |
| `System.Threading.ThreadPool.UseWindowsThreadPool` | `DOTNET_ThreadPool_UseWindowsThreadPool` | пул Windows вместо своего |

| Счётчик | Что значит рост |
|---|---|
| `ThreadPool.ThreadCount` | потоков не хватает, кто-то ждёт |
| `ThreadPool.PendingWorkItemCount` | дела не успевают |
| `Monitor.LockContentionCount` | спор за блокировки |
| `Timer.ActiveCount` | забытые таймеры |

| Примитив | Ждёт поток | Можно с `await` |
|---|---|---|
| `Lock`, `Monitor` | да | нет |
| `SemaphoreSlim` | да или нет | `WaitAsync` |
| `ReaderWriterLockSlim` | да | нет |
| `Channel<T>` | нет | да |
| `Barrier`, `CountdownEvent` | да | нет |

## Свой поток для постоянной работы

`app.cs`:

```csharp
using System.Collections.Concurrent;
using System.Diagnostics;

using var queue = new BlockingCollection<int>();
var worker = new Thread(() => { foreach (int order in queue.GetConsumingEnumerable()) Thread.Sleep(20); }) { Name = "printer" };
worker.Start();
for (var i = 0; i < 10; i++) queue.Add(i);
long start = Stopwatch.GetTimestamp();
await Task.Run(() => { });
Console.WriteLine($"the pool is free: {Stopwatch.GetElapsedTime(start).TotalMilliseconds < 50}");
queue.CompleteAdding();
worker.Join();
Console.WriteLine($"left {queue.Count}");
```

```text
the pool is free: True
left 0
```

Печать идёт в отдельном потоке, и пул свободен. `GetConsumingEnumerable` спит, пока очередь пуста, и заканчивается после `CompleteAdding`. Для асинхронной работы вместо этого берут `Channel<T>` и `BackgroundService`.

## Подвохи

- **`await` в потоке `LongRunning`** сразу возвращает вас в пул: отдельный поток закончится на первом ожидании.
- **Продолжение может выполниться в чужом потоке** — в том, который завершил задачу ([модуль 08](../08-async-internals/overview.ru.md)).
- **`Thread.Abort` не существует:** остановка только по просьбе, через `CancellationToken`.
- **`lock` и `async void`**: исключение из него завершит процесс.
- **Таймер** вызывает метод снова, даже если прошлый ещё идёт. `PeriodicTimer` — нет.
- **Двойная проверка** без `volatile` ломается; возьмите `Lazy<T>`.

## Вопросы с собеседований

<details>
<summary>Что такое голодание пула?</summary>


Все потоки заняты ожиданием, дела копятся, хотя процессор свободен.


</details>

<details>
<summary>Почему `.Result` опасен?</summary>


Держит поток; с контекстом синхронизации может дать взаимную блокировку.


</details>

<details>
<summary>Чем `Task` отличается от `Thread`?</summary>


Задача — обещание результата, ей поток может и не понадобиться; поток — исполнитель.


</details>

<details>
<summary>Сколько потоков в пуле?</summary>


Минимум — по числу ядер, дальше пул решает сам.


</details>

<details>
<summary>В каком порядке выполняются задачи?</summary>


Не определено: своя очередь — с конца, общая — по порядку, чужие — кража.


</details>

<details>
<summary>`volatile` заменяет `lock`?</summary>


Нет: `count++` остаётся тремя шагами.


</details>

<details>
<summary>Как избежать взаимной блокировки?</summary>


Единый порядок захвата, меньше блокировок, ничего чужого под ними.


</details>

<details>
<summary>Почему нельзя `await` в `lock`?</summary>


Продолжить может другой поток, а отпускать обязан владелец.


</details>

<details>
<summary>Когда нужен свой поток?</summary>


Постоянная блокирующая работа, особые требования: приоритет, STA, размер стека.


</details>

<details>
<summary>Почему программа работает на x64 и падает на Arm64?</summary>


Слабее порядок памяти: не хватает `Volatile` или блокировки.


</details>

## Чек-лист code review

- Нет `.Result`, `.Wait()`, `Thread.Sleep` в коде запроса.
- Под `lock` нет ввода-вывода и вызова чужого кода.
- Порядок захвата блокировок один и записан.
- Объект блокировки закрытый, типа `Lock`.
- У параллельных запросов есть предел.
- Своим потокам заданы имя, `IsBackground` и `try/catch`.

## Связанные материалы

- [Устройство async](../08-async-internals/overview.ru.md)
- [Проблемы с памятью](../06-memory-problems/overview.ru.md)
- [Примитивы синхронизации](../../../csharp/modules/18a-synchronization-primitives/overview.ru.md)
- [Операционные системы](../../../operating-systems/overview.ru.md)
- [Параллельность в Go](../../../go-concurrency/overview.ru.md)

## Источники

- [.NET memory model](https://github.com/dotnet/runtime/blob/main/docs/design/specs/Memory-model.md)
- [Volatile](https://learn.microsoft.com/dotnet/api/system.threading.volatile)
- [Threading configuration](https://learn.microsoft.com/dotnet/core/runtime-config/threading)
