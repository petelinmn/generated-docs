---
title: "Примитивы синхронизации: продвинутая теория"
lang: ru
track: csharp
kind: module
doc: advanced
slug: 18a-synchronization-primitives
part: 3
tags: [semaphore,mutex,reader-writer-lock,async-lock,synchronization,rate-limiting,concurrency]
versions: ".NET 11, C# 15; System.Threading.RateLimiting 11.0.0"
status: verified
updated: 2026-12-01
---

# Примитивы синхронизации: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Асинхронная блокировка

Чтобы не повторять `try/finally`, оборачивают семафор в тип с `IDisposable`:

```csharp
public sealed class AsyncLock
{
    private readonly SemaphoreSlim _semaphore = new(1, 1);

    // using (await asyncLock.LockAsync()) { ... }
    public async Task<Releaser> LockAsync(CancellationToken token = default)
    {
        await _semaphore.WaitAsync(token);
        return new Releaser(_semaphore);
    }

    public sealed class Releaser(SemaphoreSlim semaphore) : IDisposable
    {
        private SemaphoreSlim? _semaphore = semaphore;

        // A second Dispose must not release a permit that is not held.
        public void Dispose() => Interlocked.Exchange(ref _semaphore, null)?.Release();
    }
}
```

[Ex02_AsyncLock.cs](code/Examples/Ex02_AsyncLock.cs)

Он **не реентерабелен**, в отличие от `lock`.

## Блокировка по ключу

Один глобальный замок выстраивает в очередь всех, хотя конфликтуют только операции над одним объектом:

```csharp
public sealed class KeyedLock<TKey> where TKey : notnull
{
    private sealed class Entry
    {
        public readonly SemaphoreSlim Semaphore = new(1, 1);
        public int Users;
    }

    private readonly Dictionary<TKey, Entry> _entries = [];

    public int Count
    {
        get { lock (_entries) return _entries.Count; }
    }

    // Work for different keys runs in parallel, work for one key runs one at a time.
    public async Task<TResult> RunAsync<TResult>(TKey key, Func<Task<TResult>> action, CancellationToken token = default)
    {
        Entry entry;
        lock (_entries)
        {
            if (!_entries.TryGetValue(key, out entry!)) _entries[key] = entry = new Entry();
            entry.Users++;
        }

        var held = false;
        try
        {
            await entry.Semaphore.WaitAsync(token);
            held = true;
            return await action();
        }
        finally
        {
            if (held) entry.Semaphore.Release();
            lock (_entries)
            {
                // The last user removes the entry, so the dictionary does not grow for ever.
                if (--entry.Users == 0) _entries.Remove(key);
            }
        }
    }
}
```

[Ex02_AsyncLock.cs](code/Examples/Ex02_AsyncLock.cs)

Тонкость — удаление записи: без счётчика пользователей словарь растёт, а с удалением «по пустому семафору» два вызова могут получить разные семафоры для одного ключа. Блокировка действует только внутри процесса; для нескольких экземпляров нужна распределённая — см. [консенсус и координацию](../../../system-design/modules/12-consensus-and-coordination/overview.ru.md).

## Асинхронная ленивая инициализация

`Lazy<Task<T>>` запоминает и неудачную задачу навсегда. Если после сбоя нужно пробовать снова:

```csharp
public sealed class AsyncLazy<T>(Func<Task<T>> factory)
{
    private readonly Lock _gate = new();
    private Task<T>? _task;

    public Task<T> Value
    {
        get
        {
            lock (_gate)
            {
                // Lazy<Task<T>> would keep a failed task for ever; here the next caller tries again.
                if (_task is null || _task.IsFaulted || _task.IsCanceled)
                    _task = Run();
                return _task;
            }
        }
    }

    // Task.Run keeps the factory's synchronous part out of the lock.
    private Task<T> Run() => Task.Run(factory);
}
```

[Ex03_AsyncLazy.cs](code/Examples/Ex03_AsyncLazy.cs)

## Сигналы

Асинхронный аналог `ManualResetEventSlim` строится на `TaskCompletionSource`:

```csharp
// The asynchronous counterpart of ManualResetEventSlim.
public sealed class AsyncManualResetEvent
{
    private volatile TaskCompletionSource _source = Create();

    // Without this option Set() could run the waiting code on the setting thread.
    private static TaskCompletionSource Create() => new(TaskCreationOptions.RunContinuationsAsynchronously);

    public Task WaitAsync(CancellationToken token = default) => _source.Task.WaitAsync(token);

    public void Set() => _source.TrySetResult();

    public void Reset()
    {
        var current = _source;
        if (current.Task.IsCompleted)
            Interlocked.CompareExchange(ref _source, Create(), current);
    }
}
```

[Ex04_Signals.cs](code/Examples/Ex04_Signals.cs)

`ManualResetEventSlim` после `Set` пропускает всех, пока не вызван `Reset`. `AutoResetEvent` освобождает одного и сбрасывается сам; не гарантируется, что каждый вызов `Set` освободит свой поток.

```csharp
// Wait until a known number of operations has reported completion.
public static int Countdown(int workers)
{
    using var done = new CountdownEvent(workers);
    var completed = 0;
    for (var i = 0; i < workers; i++)
    {
        new Thread(() =>
        {
            Interlocked.Increment(ref completed);
            done.Signal();
        }).Start();
    }
    done.Wait();
    return completed;
}
```

[Ex04_Signals.cs](code/Examples/Ex04_Signals.cs)

```csharp
// No participant starts the next phase until all have finished the current one.
public static List<string> Phases(int participants, int phases)
{
    var log = new List<string>();
    using var barrier = new Barrier(participants, b => log.Add($"phase {b.CurrentPhaseNumber} done"));
    var threads = Enumerable.Range(0, participants).Select(_ => new Thread(() =>
    {
        for (var phase = 0; phase < phases; phase++)
            barrier.SignalAndWait();
    })).ToList();
    threads.ForEach(t => t.Start());
    threads.ForEach(t => t.Join());
    return log;
}
```

[Ex04_Signals.cs](code/Examples/Ex04_Signals.cs)

## Mutex

`Mutex` принадлежит **потоку**: освободить может только захвативший. Поэтому его нельзя держать через `await`. Именованный мьютекс виден другим процессам.

```csharp
// Returns false when another owner (for example another process) already holds the name.
public static bool TryRunExclusively(string name, Action action)
{
    using var mutex = new Mutex(initiallyOwned: false, name);
    bool owned;
    try
    {
        owned = mutex.WaitOne(TimeSpan.Zero);
    }
    catch (AbandonedMutexException)
    {
        owned = true;   // the previous owner died while holding it; we own it now
    }
    if (!owned) return false;
    try
    {
        action();
        return true;
    }
    finally
    {
        mutex.ReleaseMutex();   // on the same thread that acquired it
    }
}
```

[Ex05_Kernel.cs](code/Examples/Ex05_Kernel.cs)

Если владелец умер, не освободив мьютекс, следующий получит `AbandonedMutexException` — уже владея им. Это сигнал, что защищаемые данные могли остаться в промежуточном состоянии.

## ReaderWriterLockSlim

```csharp
public sealed class Registry : IDisposable
{
    private readonly ReaderWriterLockSlim _lock = new();
    private readonly Dictionary<string, int> _ids = [];

    public int GetOrAdd(string name)
    {
        _lock.EnterUpgradeableReadLock();     // readers continue; only one upgradeable holder
        try
        {
            if (_ids.TryGetValue(name, out var id)) return id;
            _lock.EnterWriteLock();
            try
            {
                return _ids[name] = _ids.Count + 1;
            }
            finally { _lock.ExitWriteLock(); }
        }
        finally { _lock.ExitUpgradeableReadLock(); }
    }

    public int Count
    {
        get
        {
            _lock.EnterReadLock();
            try { return _ids.Count; }
            finally { _lock.ExitReadLock(); }
        }
    }

    public void Dispose() => _lock.Dispose();
}
```

[Ex06_ReadWrite.cs](code/Examples/Ex06_ReadWrite.cs)

Обновляемое чтение (upgradeable) держит только один поток одновременно. Повторный вход по умолчанию запрещён, и чтение нельзя повысить до записи. Блокировка тоже привязана к потоку: вокруг `await` не использовать. Выгодна она только при долгих и частых чтениях — измеряйте; для словаря обычно проще [`ConcurrentDictionary`](../18-concurrency/advanced.ru.md).

## Лучшие практики

- Берите самый простой подходящий примитив.
- Держите блокировку как можно меньше и не вызывайте под ней чужой код.
- Всегда передавайте `CancellationToken` и там, где можно, таймаут.
- Захватывайте несколько блокировок в одном порядке.

## Частые ошибки

- ❌ `Mutex` или `ReaderWriterLockSlim` вокруг `await`.
- ❌ `Semaphore` (ядра) там, где хватает `SemaphoreSlim`.
- ❌ `Dispose` семафора, пока кто-то его ждёт или освобождает.

## Связанные материалы

- [Многопоточность: взаимоблокировки](../18-concurrency/advanced.ru.md)
- Все механизмы синхронизации — назначение, устройство, стоимость: [18b · Справочник механизмов синхронизации .NET](../18b-synchronization-catalog/overview.ru.md)

## Источники

- [Mutex](https://learn.microsoft.com/dotnet/api/system.threading.mutex)
- [ReaderWriterLockSlim](https://learn.microsoft.com/dotnet/api/system.threading.readerwriterlockslim)
- [ManualResetEventSlim](https://learn.microsoft.com/dotnet/api/system.threading.manualreseteventslim)
- [AutoResetEvent](https://learn.microsoft.com/dotnet/api/system.threading.autoresetevent)
