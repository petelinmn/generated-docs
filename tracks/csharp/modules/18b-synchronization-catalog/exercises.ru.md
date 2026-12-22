---
title: "Упражнения: справочник механизмов синхронизации .NET"
lang: ru
track: csharp
kind: module
doc: exercises
slug: 18b-synchronization-catalog
part: 3
tags: [synchronization, interlocked, compare-and-swap, auto-reset-event, task-completion-source, deadlock, barrier]
versions: ".NET 11, C# 15"
status: verified
updated: 2026-12-22
---

# Упражнения: справочник механизмов синхронизации .NET

🌐 **Русский** · [English](exercises.en.md)

> Решения и тесты: [Solutions.cs](code/Solutions/Solutions.cs), `dotnet test --filter "FullyQualifiedName~Solution"`.

## 1. 🟢 Выполнить один раз

**Задача:** класс `OnceGuard` с методом `bool TryRun(Action action)`: из всех потоков, которые одновременно вызвали `TryRun`, действие выполняет ровно один и получает `true`, остальные сразу получают `false`. Без `lock`.

<details><summary>Подсказка</summary>

Одно поле `int` и `Interlocked.CompareExchange(ref field, 1, 0)`: метод вернёт `0` только тому, кто первым поменял `0` на `1`.

</details>

<details><summary>Решение</summary>

```csharp
// Exercise 1: run an action exactly once, whichever thread comes first. No lock: one CAS on an int.
public sealed class OnceGuard
{
    private int _done; // 0 = not yet, 1 = taken

    public bool TryRun(Action action)
    {
        if (Interlocked.CompareExchange(ref _done, 1, 0) != 0) return false;
        action();
        return true;
    }
}
```

Тест: 64 параллельных вызова — действие выполнилось один раз, `true` получил один вызов. В отличие от `Lazy<T>`, проигравшие не ждут, пока победитель закончит.

</details>

## 2. 🟢 Пинг-понг

**Задача:** два потока по очереди добавляют в список `"ping"` и `"pong"`, `rounds` раз каждый. Результат для `rounds = 3`: `ping, pong, ping, pong, ping, pong`.

<details><summary>Подсказка</summary>

Два `AutoResetEvent`: «ход пинга» (изначально установлен) и «ход понга». Каждый поток ждёт свой, делает ход и устанавливает чужой.

</details>

<details><summary>Решение</summary>

```csharp
// Exercise 2: two threads take turns. Each AutoResetEvent lets exactly one step of the other thread through.
public static class PingPong
{
    public static IReadOnlyList<string> Play(int rounds)
    {
        var log = new List<string>();
        using var pingTurn = new AutoResetEvent(true);
        using var pongTurn = new AutoResetEvent(false);

        void Player(string word, AutoResetEvent mine, AutoResetEvent theirs)
        {
            for (var i = 0; i < rounds; i++)
            {
                mine.WaitOne();
                log.Add(word); // only one thread is here at a time: the events hand over the turn
                theirs.Set();
            }
        }

        var ping = new Thread(() => Player("ping", pingTurn, pongTurn));
        var pong = new Thread(() => Player("pong", pongTurn, pingTurn));
        ping.Start();
        pong.Start();
        ping.Join();
        pong.Join();
        return log;
    }
}
```

`AutoResetEvent` сам закрывается после того, как пропустил одного ожидающего, поэтому поток не может сделать два хода подряд. Обычный `List<T>` здесь безопасен: события передают ход и одновременно дают видимость записей.

</details>

## 3. 🟡 Асинхронное событие

**Задача:** `AsyncManualResetEvent` с методами `Set`, `Reset`, `WaitAsync(CancellationToken)` и свойством `IsSet` — аналог `ManualResetEventSlim`, но ожидание не блокирует поток.

<details><summary>Подсказка</summary>

Храните `TaskCompletionSource` (с `RunContinuationsAsynchronously`). `Set` завершает задачу, `WaitAsync` возвращает её (`Task.WaitAsync(token)` добавит отмену), `Reset` подменяет завершённый источник новым через `Interlocked.CompareExchange`.

</details>

<details><summary>Решение</summary>

```csharp
// Exercise 3: an async manual-reset event. Set completes the current task; Reset swaps in a new one.
public sealed class AsyncManualResetEvent
{
    private volatile TaskCompletionSource _tcs = New();

    private static TaskCompletionSource New() => new(TaskCreationOptions.RunContinuationsAsynchronously);

    public bool IsSet => _tcs.Task.IsCompleted;

    public Task WaitAsync(CancellationToken cancellationToken = default) =>
        _tcs.Task.WaitAsync(cancellationToken);

    public void Set() => _tcs.TrySetResult();

    public void Reset()
    {
        while (true)
        {
            var current = _tcs;
            if (!current.Task.IsCompleted) return; // already reset
            // Replace only the completed source we saw: a concurrent Reset must not create two.
            if (Interlocked.CompareExchange(ref _tcs, New(), current) == current) return;
        }
    }
}
```

`CompareExchange` в `Reset` нужен, чтобы два одновременных `Reset` не создали два источника: ожидающие на первом никогда бы не проснулись.

</details>

## 4. 🟡 Перевод без взаимоблокировки

**Задача:** `Bank.Transfer(from, to, amount)` переводит деньги между счетами `BankAccount` под блокировками обоих счетов. Два потока одновременно переводят по 20 000 раз A → B и B → A; программа не должна зависнуть, сумма на счетах должна сохраниться. При нехватке денег — `false`.

<details><summary>Подсказка</summary>

Если поток 1 захватил A и ждёт B, а поток 2 захватил B и ждёт A, — взаимоблокировка. Берите блокировки всегда в одном порядке — по `Id`, а не «сначала отправителя».

</details>

<details><summary>Решение</summary>

```csharp
// Exercise 4: transfers between accounts without deadlock. Locks are always taken in the same order (by Id).
public sealed class BankAccount(int id, decimal balance)
{
    internal readonly Lock Gate = new();
    public int Id { get; } = id;
    public decimal Balance { get; internal set; } = balance;
}

public static class Bank
{
    public static bool Transfer(BankAccount from, BankAccount to, decimal amount)
    {
        if (from == to) return true;
        var (first, second) = from.Id < to.Id ? (from, to) : (to, from);
        lock (first.Gate)
        lock (second.Gate)
        {
            if (from.Balance < amount) return false;
            from.Balance -= amount;
            to.Balance += amount;
            return true;
        }
    }
}
```

Порядок захвата не зависит от направления перевода, поэтому цикл ожидания невозможен. Тест завершается за доли секунды; с порядком «сначала from, потом to» тот же опыт в трёх запусках из трёх не закончился за 10 секунд.

</details>

## 5. 🔴 Атомарная ссылка

**Задача:** `AtomicRef<T>` хранит ссылку на неизменяемый объект и даёт `T Update(Func<T, T> change)`: атомарно заменяет значение результатом функции и возвращает новое. Без блокировок. Проверка: 1000 параллельных `Update(list => list.Add(i))` над `ImmutableList<int>` дают список из 1000 элементов.

<details><summary>Подсказка</summary>

CAS-цикл: прочитать текущее значение, вычислить новое, `Interlocked.CompareExchange(ref _value, next, current)`; если вернулась другая ссылка — повторить с ней.

</details>

<details><summary>Решение</summary>

```csharp
// Exercise 5: a lock-free holder of an immutable value. Update retries the function until its CAS wins,
// so the function must be pure: it may run several times.
public sealed class AtomicRef<T>(T initial) where T : class
{
    private T _value = initial;

    public T Value => Volatile.Read(ref _value);

    public T Update(Func<T, T> change)
    {
        var current = Volatile.Read(ref _value);
        while (true)
        {
            var next = change(current);
            var seen = Interlocked.CompareExchange(ref _value, next, current);
            if (ReferenceEquals(seen, current)) return next;
            current = seen;
        }
    }
}
```

Функция может выполниться несколько раз, если другой поток успел записать раньше, поэтому она должна быть чистой. Так устроен `ImmutableInterlocked.Update` ([06a](../06a-collections-catalog/advanced.ru.md)).

</details>

## 6. 🔴 Асинхронный барьер

**Задача:** `AsyncBarrier(participants)` с методом `Task SignalAndWaitAsync()`: задача завершается, когда метод вызвали все участники текущей фазы; затем начинается следующая фаза. Ни один участник не должен уйти в фазу `p + 1`, пока кто-то ещё в фазе `p`.

<details><summary>Подсказка</summary>

Под блокировкой: счётчик оставшихся участников и `TaskCompletionSource` текущей фазы. Последний пришедший сбрасывает счётчик, создаёт источник для новой фазы и завершает старый — уже **вне** блокировки.

</details>

<details><summary>Решение</summary>

```csharp
// Exercise 6: an async barrier. The last participant of a phase completes the phase's task and starts a new one.
public sealed class AsyncBarrier
{
    private readonly int _participants;
    private readonly Lock _lock = new();
    private int _remaining;
    private TaskCompletionSource _phase = new(TaskCreationOptions.RunContinuationsAsynchronously);

    public AsyncBarrier(int participants)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(participants, 1);
        _participants = _remaining = participants;
    }

    public Task SignalAndWaitAsync()
    {
        TaskCompletionSource phase;
        lock (_lock)
        {
            phase = _phase;
            if (--_remaining > 0) return phase.Task;
            _remaining = _participants;
            _phase = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        }
        phase.SetResult(); // outside the lock: continuations never run under it
        return Task.CompletedTask;
    }
}
```

`SetResult` вне `lock` и `RunContinuationsAsynchronously` гарантируют, что продолжения участников не выполнятся под блокировкой барьера. Тест: 3 участника, 4 фазы, разрыв между участниками не больше одной фазы.

</details>
