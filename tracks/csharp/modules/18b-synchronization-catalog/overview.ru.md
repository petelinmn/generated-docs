---
title: "Справочник механизмов синхронизации .NET"
lang: ru
track: csharp
kind: module
doc: overview
slug: 18b-synchronization-catalog
part: 3
levels: [1, 2, 3, 4, 5, 6]
tags: [synchronization, lock, monitor, interlocked, semaphore, mutex, reader-writer-lock, manual-reset-event, countdown-event, barrier, thread-local, async-local, lazy-initialization, concurrency]
versions: ".NET 11, C# 15"
status: verified
updated: 2026-12-22
---

# Справочник механизмов синхронизации .NET

🌐 **Русский** · [English](overview.en.md)

## Коротко

В .NET больше двадцати механизмов синхронизации потоков: блокировки (`lock`, `Lock`, `Monitor`, `SpinLock`, `Mutex`, `ReaderWriterLockSlim`), семафоры, события и барьеры, атомарные операции (`Interlocked`, `Volatile`), данные потока (`ThreadLocal`, `AsyncLocal`), однократная инициализация (`Lazy`) и асинхронная координация (`TaskCompletionSource`, `Channel`, `CancellationToken`). Этот модуль — справочник по всем им: что это, когда брать, как устроено внутри, сколько стоит и где подвохи. Основы многопоточности — в [модуле 18](../18-concurrency/overview.ru.md), `SemaphoreSlim` и асинхронные блокировки подробно — в [модуле 18a](../18a-synchronization-primitives/overview.ru.md).

## Ключевые идеи

- Механизм выбирают по задаче: одна переменная — `Interlocked`; секция без `await` — `lock` с `Lock`; с `await` — `SemaphoreSlim(1, 1)`; между процессами — `Mutex` с именем.
- *Slim*-примитивы и `Lock` работают в пространстве пользователя (около 25 нс без конкуренции), объекты ядра — системными вызовами (около 600 нс), зато видны другим процессам.
- `Monitor`, `Lock`, `Mutex`, `ReaderWriterLockSlim` привязаны к потоку: их нельзя держать через `await`.
- События — флаги, а не счётчики; `Monitor.Pulse` без ожидающих теряется. Для подсчёта сигналов — семафор.
- `volatile` даёт порядок, но не атомарность; любую «прочитать — вычислить — записать» делает атомарной CAS-цикл.
- `Lazy<T>` по умолчанию кеширует исключение; `TaskCompletionSource` без флага выполняет продолжения в потоке `SetResult`.
- Лучшая синхронизация — её отсутствие: неизменяемые данные, копия на поток, `Channel<T>`.

## Минимальный пример

```csharp
private readonly Lock _lock = new();
private readonly SemaphoreSlim _io = new(1, 1);
private int _hits;

public void Hit() => Interlocked.Increment(ref _hits);

public void Update() { lock (_lock) { /* no await here */ } }

public async Task SaveAsync()
{
    await _io.WaitAsync();
    try { await File.WriteAllTextAsync("state.txt", _hits.ToString()); }
    finally { _io.Release(); }
}
```

## Когда применять, а когда нет

- ✅ Выбор механизма под задачу, разбор зависаний и гонок, ревью многопоточного кода, подготовка к собеседованию.
- ❌ Первое знакомство с потоками и `lock` — начните с [модуля 18](../18-concurrency/basics.ru.md).

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | карта механизмов, назначение и минимальный пример каждого, как выбрать |
| [2. Продвинутая теория](advanced.ru.md) | таблица свойств и стоимости, условная переменная, обновляемое чтение, барьеры, мьютексы, CAS, публикация, `TaskCompletionSource`, `AsyncLocal`, режимы `Lazy` |
| [3. Экспертная теория](expert.ru.md) | устройство каждого механизма, модель памяти, замеры, справочник исключений, подвохи, code review, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md): однократный запуск, пинг-понг, асинхронное событие, перевод без взаимоблокировки, атомарная ссылка, асинхронный барьер |
| 5. Запускаемые примеры | [code/Examples](code/Examples/Ex01_Locks.cs) |
| 6. Тесты | [code/Tests](code/Tests/Tests.cs): `dotnet test` в `code/` |

## Связанные материалы

- Пререквизиты: [18 · Многопоточность](../18-concurrency/overview.ru.md), [10 · Async/await](../10-async-await/overview.ru.md)
- Рядом: [18a · Примитивы синхронизации](../18a-synchronization-primitives/overview.ru.md), [06a · Справочник коллекций .NET](../06a-collections-catalog/overview.ru.md)
- Дальше: [19 · Производительность](../19-performance/overview.ru.md)
- Без привязки к языку: [ОС: синхронизация](../../../operating-systems/modules/04-synchronization/overview.ru.md), [ОС: взаимоблокировки](../../../operating-systems/modules/05-deadlocks/overview.ru.md)
- Аналоги: [Go](../../../golang/modules/10-synchronization-and-context/overview.ru.md), [Python](../../../python/modules/15-concurrency/overview.ru.md), [Rust](../../../rust/modules/12-concurrency/overview.ru.md)
- Асинхронность: [10a · Справочник асинхронности .NET](../10a-async-catalog/overview.ru.md)
- Справочник: [08a · Справочник исключений и обработки ошибок .NET](../08a-exceptions-catalog/overview.ru.md)
