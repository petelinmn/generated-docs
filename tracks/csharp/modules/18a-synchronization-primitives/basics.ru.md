---
title: "Примитивы синхронизации: базовая теория"
lang: ru
track: csharp
kind: module
doc: basics
slug: 18a-synchronization-primitives
part: 3
tags: [semaphore,mutex,reader-writer-lock,async-lock,synchronization,rate-limiting,concurrency]
versions: ".NET 11, C# 15; System.Threading.RateLimiting 11.0.0"
status: verified
updated: 2026-12-01
---

# Примитивы синхронизации: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [async/await](../10-async-await/basics.ru.md), [многопоточность: гонки и `lock`](../18-concurrency/basics.ru.md) · **Время:** ~2 ч

## Зачем это нужно

[`lock`](../18-concurrency/basics.ru.md) пускает **одного** и не работает с `await`. Часто нужно другое: не больше N одновременных запросов к чужому API, подождать сигнала, пустить много читателей и одного писателя, не запустить второй экземпляр программы. Для этого есть отдельные примитивы.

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

## SemaphoreSlim

Семафор — это счётчик разрешений. `Wait`/`WaitAsync` забирает одно и ждёт, если их нет; `Release` возвращает. `new SemaphoreSlim(3, 3)` — три свободных разрешения из трёх возможных.

Три правила:

1. `WaitAsync` — до `try`, `Release` — в `finally`.
2. Освобождать только то, что получили: после таймаута или отмены `Release` не вызывают.
3. Задавать максимум: без него лишний `Release` молча увеличит лимит.

```csharp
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
```

[Ex01_SemaphoreSlim.cs](code/Examples/Ex01_SemaphoreSlim.cs)

- `WaitAsync(timeout, token)` возвращает `false`, если разрешение не освободилось, и бросает `OperationCanceledException` при отмене.
- Ожидание не блокирует поток.
- `CurrentCount` — только для наблюдения: к следующей строке значение может измениться.

## Ограничить параллелизм

```csharp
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
```

[Ex01_SemaphoreSlim.cs](code/Examples/Ex01_SemaphoreSlim.cs)

Результаты идут в порядке входных элементов. Здесь создаются задачи для всех элементов сразу; для очень длинных последовательностей берите [`Parallel.ForEachAsync`](../18-concurrency/advanced.ru.md), который берёт элементы по мере выполнения.

## Ошибки новичка

- ❌ `Release` без успешного `Wait`.
- ❌ `Wait()` в асинхронном коде → ✅ `await WaitAsync()`.
- ❌ Повторный захват внутри уже захваченного `SemaphoreSlim(1,1)`: взаимная блокировка с самим собой.
- ❌ Новый семафор на каждый вызов метода: он ничего не ограничивает.

## Связанные материалы

- [Многопоточность и синхронизация](../18-concurrency/overview.ru.md)
- Все механизмы синхронизации — назначение, устройство, стоимость: [18b · Справочник механизмов синхронизации .NET](../18b-synchronization-catalog/overview.ru.md)

## Источники

- [SemaphoreSlim](https://learn.microsoft.com/dotnet/api/system.threading.semaphoreslim)
- [Overview of synchronization primitives](https://learn.microsoft.com/dotnet/standard/threading/overview-of-synchronization-primitives)
