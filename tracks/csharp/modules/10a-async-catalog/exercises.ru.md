---
title: "Упражнения: справочник асинхронности .NET"
lang: ru
track: csharp
kind: module
doc: exercises
slug: 10a-async-catalog
part: 2
tags: [async-await, time-provider, task-combinators, async-streams, channels, cancellation-token]
versions: ".NET 11, C# 15"
status: verified
updated: 2026-12-22
---

# Упражнения: справочник асинхронности .NET

🌐 **Русский** · [English](exercises.en.md)

> Решения и тесты: [Solutions.cs](code/Solutions/Solutions.cs), `dotnet test --filter "FullyQualifiedName~Solutions"`. Тесты со временем используют `FakeTimeProvider` и выполняются за миллисекунды.

## 1. 🟢 Повтор с экспоненциальной задержкой

**Задача:** `AsyncRetry.RetryAsync(op, attempts, baseDelay, TimeProvider time, ct)` вызывает `op` до `attempts` раз. После неудачи ждёт `baseDelay`, затем `2 × baseDelay`, `4 × baseDelay`… Последнюю ошибку пробрасывает. Отмену (`OperationCanceledException`) не повторяет. Время берётся только из `time`.

<details><summary>Подсказка</summary>

Цикл с `try`/`catch` и фильтром `when (attempt < attempts && e is not OperationCanceledException)`. Пауза — `Task.Delay(delay, time, ct)`.

</details>

<details><summary>Решение</summary>

```csharp
// Exercise 1: retry with exponential backoff; time comes from TimeProvider, so tests need no real waiting.
public static class AsyncRetry
{
    public static async Task<T> RetryAsync<T>(Func<CancellationToken, Task<T>> op, int attempts, TimeSpan baseDelay,
        TimeProvider time, CancellationToken ct = default)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(attempts, 1);
        for (int attempt = 1; ; attempt++)
        {
            try
            {
                return await op(ct);
            }
            catch (Exception e) when (attempt < attempts && e is not OperationCanceledException)
            {
                TimeSpan delay = baseDelay * Math.Pow(2, attempt - 1); // 1x, 2x, 4x...
                await Task.Delay(delay, time, ct);
            }
        }
    }
}
```

Тест с `FakeTimeProvider` проверяет моменты попыток: `0`, `1` и `3` секунды, а при постоянной ошибке — ровно 3 вызова и проброс `IOException`.

</details>

## 2. 🟢 Debounce

**Задача:** `Debouncer(TimeProvider time, TimeSpan delay, Action action)` с методом `Trigger()`. Действие выполняется один раз, когда после последнего `Trigger()` прошло `delay`. Каждый новый `Trigger()` откладывает срабатывание.

<details><summary>Подсказка</summary>

Один `ITimer` из `time.CreateTimer(..., Timeout.InfiniteTimeSpan, Timeout.InfiniteTimeSpan)`, а в `Trigger` — `Change(delay, Timeout.InfiniteTimeSpan)`: таймер перезапускается и сработает один раз.

</details>

<details><summary>Решение</summary>

```csharp
// Exercise 2: run the action once the calls have stopped for `delay`.
public sealed class Debouncer(TimeProvider time, TimeSpan delay, Action action) : IDisposable
{
    private readonly Lock _lock = new();
    private ITimer? _timer;

    public void Trigger()
    {
        lock (_lock)
        {
            _timer ??= time.CreateTimer(_ => action(), null, Timeout.InfiniteTimeSpan, Timeout.InfiniteTimeSpan);
            _timer.Change(delay, Timeout.InfiniteTimeSpan); // restart the countdown, fire once
        }
    }

    public void Dispose()
    {
        lock (_lock) _timer?.Dispose();
    }
}
```

Тест: `Trigger`, 200 мс, `Trigger`, 200 мс — действие не выполнено; ещё 100 мс — выполнено один раз; ещё 5 секунд — по-прежнему один раз.

</details>

## 3. 🟡 Один запрос на ключ

**Задача:** `AsyncCache<TKey, TValue>.GetOrAddAsync(key, load)`. Если десять вызывающих одновременно просят один ключ, `load` выполняется один раз, и все получают его результат. Если загрузка упала, ошибка уходит всем ожидающим, но следующий вызов загружает заново.

<details><summary>Подсказка</summary>

`ConcurrentDictionary<TKey, Lazy<Task<TValue>>>`: `GetOrAdd` может вызвать фабрику несколько раз, но `Lazy` гарантирует один запуск `load`. При ошибке удалите именно эту пару через `TryRemove(KeyValuePair)`.

</details>

<details><summary>Решение</summary>

```csharp
// Exercise 3: concurrent callers for one key share one load; a failed load is forgotten.
public sealed class AsyncCache<TKey, TValue> where TKey : notnull
{
    private readonly ConcurrentDictionary<TKey, Lazy<Task<TValue>>> _items = new();

    public async Task<TValue> GetOrAddAsync(TKey key, Func<TKey, Task<TValue>> load)
    {
        var lazy = _items.GetOrAdd(key, k => new Lazy<Task<TValue>>(() => load(k)));
        try
        {
            return await lazy.Value;
        }
        catch
        {
            _items.TryRemove(new KeyValuePair<TKey, Lazy<Task<TValue>>>(key, lazy)); // only this attempt
            throw;
        }
    }
}
```

`TryRemove(new KeyValuePair(key, lazy))` удаляет запись, только если в словаре всё ещё эта же попытка: если другой поток уже начал новую загрузку, её не тронем.

</details>

## 4. 🟡 Хеджирование запросов

**Задача:** `Hedging.FirstSuccessfulAsync(ops, ct)` запускает все операции одновременно и возвращает результат первой успешной; остальные отменяет. Если все упали — `AggregateException` со всеми ошибками.

<details><summary>Подсказка</summary>

Список задач и цикл с `Task.WhenAny`: завершённую задачу убираем из списка; если она успешна — `Cancel()` общего источника и возврат результата, иначе — запоминаем ошибку.

</details>

<details><summary>Решение</summary>

```csharp
// Exercise 4: the first successful result wins; the rest are canceled; all failed -> AggregateException.
public static class Hedging
{
    public static async Task<T> FirstSuccessfulAsync<T>(IReadOnlyList<Func<CancellationToken, Task<T>>> ops,
        CancellationToken ct = default)
    {
        using var cts = CancellationTokenSource.CreateLinkedTokenSource(ct);
        var pending = ops.Select(op => op(cts.Token)).ToList();
        var errors = new List<Exception>();
        while (pending.Count > 0)
        {
            Task<T> done = await Task.WhenAny(pending);
            pending.Remove(done);
            if (done.IsCompletedSuccessfully)
            {
                cts.Cancel();
                return done.Result;
            }
            errors.Add(done.Exception?.InnerException ?? new OperationCanceledException());
        }
        ct.ThrowIfCancellationRequested();
        throw new AggregateException("All attempts failed.", errors);
    }
}
```

Тест: первая операция падает, вторая ждёт бесконечно, третья возвращает `3`. Результат — `3`, а токен второй операции отменён.

</details>

## 5. 🔴 Слияние асинхронных потоков

**Задача:** `AsyncMerge.MergeAsync(sources, ct)` выдаёт элементы нескольких `IAsyncEnumerable<T>` в порядке их прихода. Ошибка любого источника пробрасывается потребителю. Если потребитель прекратил перебор, источники останавливаются.

<details><summary>Подсказка</summary>

Неограниченный `Channel<T>`: по задаче-перекачке на каждый источник пишет в канал; `WhenAll` всех перекачек завершает канал (с ошибкой, если была). Потребитель читает `ReadAllAsync`. В `finally` — отмена перекачек и ожидание с `SuppressThrowing`.

</details>

<details><summary>Решение</summary>

```csharp
// Exercise 5: merge async streams in arrival order through a channel.
public static class AsyncMerge
{
    public static async IAsyncEnumerable<T> MergeAsync<T>(IEnumerable<IAsyncEnumerable<T>> sources,
        [EnumeratorCancellation] CancellationToken ct = default)
    {
        using var cts = CancellationTokenSource.CreateLinkedTokenSource(ct);
        var channel = Channel.CreateUnbounded<T>();
        Task pump = Task.WhenAll(sources.Select(async source =>
        {
            await foreach (T item in source.WithCancellation(cts.Token))
                await channel.Writer.WriteAsync(item, cts.Token);
        })).ContinueWith(t => channel.Writer.Complete(t.Exception?.InnerException), TaskScheduler.Default);
        try
        {
            await foreach (T item in channel.Reader.ReadAllAsync(ct))
                yield return item;               // a source's exception surfaces here
        }
        finally
        {
            cts.Cancel();                        // the consumer stopped early: stop the producers
            await pump.ConfigureAwait(ConfigureAwaitOptions.SuppressThrowing);
        }
    }
}
```

Тест открывает элементы источников по очереди через `TaskCompletionSource` и проверяет порядок `a0, b0, a1, b1`. Ещё один тест проверяет, что `IOException` источника доходит до `await foreach`.

</details>

## 6. 🔴 Асинхронное событие с автосбросом

**Задача:** `AsyncAutoResetEvent` с методами `WaitAsync(ct)` и `Set()`. `Set` освобождает ровно одного ожидающего (в порядке очереди), а если никто не ждёт — запоминает сигнал для следующего `WaitAsync`. Отменённый ожидающий уходит из очереди и не «съедает» следующий сигнал.

<details><summary>Подсказка</summary>

Очередь `LinkedList<TaskCompletionSource>` под `Lock` и флаг `_signaled`. При отмене удалите узел из очереди, если он ещё там. `TrySetResult` вызывайте вне блокировки, а `TaskCompletionSource` создавайте с `RunContinuationsAsynchronously`.

</details>

<details><summary>Решение</summary>

```csharp
// Exercise 6: an async auto-reset event: Set releases exactly one waiter or stays signaled for the next one.
public sealed class AsyncAutoResetEvent
{
    private readonly Lock _lock = new();
    private readonly LinkedList<TaskCompletionSource> _waiters = new();
    private bool _signaled;

    public Task WaitAsync(CancellationToken ct = default)
    {
        lock (_lock)
        {
            if (_signaled) { _signaled = false; return Task.CompletedTask; }
            if (ct.IsCancellationRequested) return Task.FromCanceled(ct);
            var tcs = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
            LinkedListNode<TaskCompletionSource> node = _waiters.AddLast(tcs);
            if (ct.CanBeCanceled)
            {
                CancellationTokenRegistration reg = ct.Register(() =>
                {
                    lock (_lock)
                    {
                        if (node.List is null) return;   // already released by Set
                        _waiters.Remove(node);
                    }
                    tcs.TrySetCanceled(ct);
                });
                tcs.Task.ContinueWith(_ => reg.Dispose(), TaskScheduler.Default);
            }
            return tcs.Task;
        }
    }

    public void Set()
    {
        TaskCompletionSource? toRelease = null;
        lock (_lock)
        {
            if (_waiters.First is { } first) { _waiters.RemoveFirst(); toRelease = first.Value; }
            else _signaled = true;
        }
        toRelease?.TrySetResult(); // outside the lock
    }
}
```

`node.List is null` означает, что `Set` уже забрал этого ожидающего: тогда отмена ничего не делает, и сигнал не теряется. Синхронный аналог — `AutoResetEvent`, разобранный в [справочнике синхронизации](../18b-synchronization-catalog/basics.ru.md#сигналы-события).

</details>
