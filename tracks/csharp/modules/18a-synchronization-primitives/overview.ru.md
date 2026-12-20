---
title: "Примитивы синхронизации"
lang: ru
track: csharp
kind: module
doc: overview
slug: 18a-synchronization-primitives
part: 3
levels: [1, 2, 3, 4, 5, 6]
tags: [semaphore,mutex,reader-writer-lock,async-lock,synchronization,rate-limiting,concurrency]
versions: ".NET 11, C# 15; System.Threading.RateLimiting 11.0.0"
status: verified
updated: 2026-12-07
---

# Примитивы синхронизации

🌐 **Русский** · [English](overview.en.md)

## Коротко

`SemaphoreSlim` и родственные примитивы управляют тем, сколько участников и когда выполняют код: лимиты, сигналы, чтение и запись, один экземпляр на компьютер.

## Ключевые идеи

- `SemaphoreSlim` — счётчик разрешений с `WaitAsync`.
- `WaitAsync` до `try`, `Release` в `finally`.
- Задавайте максимум.
- Семафор не реентерабелен и не гарантирует порядок.
- `Mutex`, `Lock`, `ReaderWriterLockSlim` привязаны к потоку: не через `await`.
- Когда нужен отказ при перегрузке — `RateLimiter`.

## Минимальный пример

```csharp
var semaphore = new SemaphoreSlim(3, 3);
await semaphore.WaitAsync(cancellationToken);
try { await CallApiAsync(); }
finally { semaphore.Release(); }
```

## Когда применять, а когда нет

- ✅ Лимит параллельных вызовов, защита асинхронной критической секции, сигналы.
- ❌ Когда хватает `lock`, `Interlocked`, `ConcurrentDictionary` или `Channel<T>`.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | выбор примитива, `SemaphoreSlim`, лимит параллелизма |
| [2. Продвинутая теория](advanced.ru.md) | `AsyncLock`, блокировка по ключу, сигналы, `Mutex`, `ReaderWriterLockSlim` |
| [3. Экспертная теория](expert.ru.md) | справочник, `RateLimiter`, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | [code/Examples](code/Examples/Ex01_SemaphoreSlim.cs) |
| 6. Тесты | [code/Tests](code/Tests/Tests.cs): `dotnet test` в `code/` |

## Связанные материалы

- Пререквизиты: [async/await](../10-async-await/overview.ru.md), [многопоточность](../18-concurrency/overview.ru.md)
- Дальше: [производительность](../19-performance/overview.ru.md)
- Рядом: [фоновые задачи](../../recipes/background-jobs/overview.ru.md), [ограничение запросов](../../recipes/rate-limiting/overview.ru.md)
- Аналог в Python: [Потоки и процессы](../../../python/modules/15-concurrency/overview.ru.md)
- [Синхронизация и context в Go](../../../golang/modules/10-synchronization-and-context/overview.ru.md)
- Все механизмы синхронизации — назначение, устройство, стоимость: [18b · Справочник механизмов синхронизации .NET](../18b-synchronization-catalog/overview.ru.md)
- Асинхронность: [10a · Справочник асинхронности .NET](../10a-async-catalog/overview.ru.md)
