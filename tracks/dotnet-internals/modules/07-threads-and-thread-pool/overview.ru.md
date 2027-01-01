---
title: "07 · Потоки и пул потоков"
lang: ru
track: dotnet-internals
kind: module
doc: overview
slug: 07-threads-and-thread-pool
part: 2
levels: [1, 2, 3, 4]
tags: [dotnet, clr, threads, thread-pool, concurrency, locks]
versions: ".NET 11"
status: draft
updated: 2027-01-01
---

# 07 · Потоки и пул потоков

🌐 **Русский** · [English](overview.en.md)

> Поток дорог, поэтому программа держит их немного и раздаёт им короткие дела. Стоит нескольким делам уснуть на рабочем месте — и очередь стоит, хотя процессор свободен.

## Коротко

Модуль о том, что такое пул потоков, почему сервис «зависает» при 5% загрузки процессора и как устроены блокировки.

## Ключевые идеи

- Поток стоит памяти под стек и времени на создание; пул переиспользует готовые.
- `Task.Run`, продолжения после `await`, таймеры и запросы ASP.NET Core работают в одном пуле.
- **Голодание** (starvation): все потоки ждут, и даже мгновенное дело стоит в очереди.
- Пул добавляет потоки медленно; лечить нужно ожидание, а не число потоков.
- Общие данные защищают `lock` или `Interlocked`.

## Минимальный пример

`app.cs`:

```csharp
using System.Diagnostics;

ThreadPool.SetMinThreads(4, 4);
Console.WriteLine($"blocking:  {await Delay(() => Thread.Sleep(1000)):0} ms of waiting, threads {ThreadPool.ThreadCount}");
await Task.Delay(1500);
Console.WriteLine($"awaiting:  {await Delay(() => Task.Delay(1000)):0} ms of waiting");

static async Task<double> Delay(Action work)
{
    for (var i = 0; i < 40; i++) ThreadPool.QueueUserWorkItem(_ => work());
    long start = Stopwatch.GetTimestamp();
    await Task.Run(() => { });                       // a tiny request that came last
    return Stopwatch.GetElapsedTime(start).TotalMilliseconds;
}
```

```text
blocking:  1509 ms of waiting, threads 21
awaiting:  0 ms of waiting
```

Сорок дел по секунде заняли потоки, и пустая задача ждала больше секунды. С `await` потоки свободны, и ждать нечего.

## Когда применять и когда нет

| Дело | Где выполнять |
|---|---|
| короткое вычисление | `Task.Run` |
| ожидание сети или диска | `await`, без потока |
| постоянная работа всё время | свой поток или `BackgroundService` |
| много независимых вычислений | `Parallel.For` |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | цена потока, пул, голодание |
| [2. Продвинутая теория](advanced.ru.md) | очереди пула, блокировки, взаимная блокировка |
| [3. Экспертная теория](expert.ru.md) | модель памяти, настройки пула, свой поток, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn dotnet-internals 07-threads-and-thread-pool level 5` |
| 6. Тесты | пока не создан — `/learn dotnet-internals 07-threads-and-thread-pool level 6` |

## Связанные материалы

- [Устройство async](../08-async-internals/overview.ru.md)
- [Проблемы с памятью](../06-memory-problems/overview.ru.md)
- [Примитивы синхронизации](../../../csharp/modules/18a-synchronization-primitives/overview.ru.md)
- [Операционные системы](../../../operating-systems/overview.ru.md)
- [Параллельность в Go](../../../go-concurrency/overview.ru.md)
