---
title: "Упражнения: 07 · Потоки и пул потоков"
lang: ru
track: dotnet-internals
kind: module
doc: exercises
slug: 07-threads-and-thread-pool
part: 2
tags: [dotnet, clr, threads, thread-pool, concurrency, locks]
versions: ".NET 11"
status: draft
updated: 2027-01-01
---

# Упражнения: 07 · Потоки и пул потоков

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Печать в своём потоке

**Задача:** задания на печать обрабатываются по одному блокирующим драйвером. Напишите обработчик, который не занимает пул и корректно завершается.

<details>
<summary>Подсказка</summary>


`BlockingCollection<T>` и `CompleteAdding`.


</details>

<details>
<summary>Решение</summary>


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

`worker.Join()` ждёт, пока разберётся остаток. Если заданий приходит больше, чем успевает принтер, задайте `boundedCapacity`: тогда `Add` притормозит отправителя.


</details>

## 2. Разобрать аварию

**Задача:** сервис отвечает по 12 секунд, процессор 4%. `dotnet-stack` показывает 180 потоков в `ManualResetEventSlim.Wait` ← `Task.InternalWait` ← `Rates.Get`. Что написано в `Rates.Get` и как исправить, если метод интерфейса синхронный?

<details>
<summary>Подсказка</summary>


Какая конструкция C# превращается в `InternalWait`?


</details>

<details>
<summary>Решение</summary>

Там `LoadAsync().Result` или `.Wait()`. Поднять до `async` весь путь: `IRates.GetAsync`, контроллер — `await`. Если интерфейс менять нельзя, курс загружают заранее: фоновая служба обновляет его раз в минуту, а `Get` возвращает готовое значение из поля. Временно — `SetMinThreads` повыше, чтобы пережить распродажу.

</details>

## 3. Перевод между счетами

**Задача:** `Transfer(Account from, Account to, decimal sum)` блокирует `from`, затем `to`. Два встречных перевода зависли. Исправьте, сохранив блокировку на каждый счёт.

<details>
<summary>Подсказка</summary>


По какому признаку можно упорядочить любые два счёта?


</details>

<details>
<summary>Решение</summary>

```csharp
static void Transfer(Account from, Account to, decimal sum)
{
    if (from.Id == to.Id) return;
    (Account first, Account second) = from.Id < to.Id ? (from, to) : (to, from);
    lock (first.Gate)
    lock (second.Gate)
    {
        from.Balance -= sum;
        to.Balance += sum;
    }
}
```

Порядок задаёт номер, а не направление перевода, поэтому круга не возникает.

</details>
