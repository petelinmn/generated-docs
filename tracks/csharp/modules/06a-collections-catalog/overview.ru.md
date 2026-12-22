---
title: "Справочник коллекций .NET"
lang: ru
track: csharp
kind: module
doc: overview
slug: 06a-collections-catalog
part: 1
levels: [1, 2, 3, 4, 5, 6]
tags: [collections, list, dictionary, hashset, queue, stack, priority-queue, linked-list, sorted-collections, immutable-collections, frozen-collections, concurrent-collections]
versions: ".NET 11, C# 15"
status: verified
updated: 2026-12-22
---

# Справочник коллекций .NET

🌐 **Русский** · [English](overview.en.md)

## Коротко

В стандартной библиотеке .NET около сорока коллекций в шести пространствах имён: обобщённые (`System.Collections.Generic`), для своих типов и UI (`ObjectModel`), неизменяемые (`Immutable`), замороженные (`Frozen`), потокобезопасные (`Concurrent`) и старые необобщённые. Этот модуль — справочник по всем им: что это, когда брать, как устроено внутри и где подвохи. Основы коллекций и обобщений — в [модуле 06](../06-collections-and-generics/overview.ru.md).

## Ключевые идеи

- Коллекцию выбирают по операции, которая должна быть быстрой: индекс — `List<T>`, поиск по ключу — `Dictionary`, уникальность — `HashSet`, минимум — `PriorityQueue`, порядок ключей — `SortedDictionary`/`SortedSet`.
- `Dictionary` и `HashSet` не хранят порядок вставки; для него есть `OrderedDictionary<TKey, TValue>` (.NET 9).
- `PriorityQueue` — 4-арная мин-куча: первым выходит наименьший приоритет, порядок равных не гарантирован.
- Неизменяемые коллекции создают новые версии с общей структурой; замороженные не меняются совсем и быстрее всех читают.
- Потокобезопасные коллекции атомарны поштучно: `GetOrAdd` может вызвать фабрику несколько раз.
- Для строковых ключей задавайте `StringComparer`; один поиск вместо двух — `TryGetValue`, `TryAdd`, `CollectionsMarshal`.
- Ключи хеш-коллекций не должны меняться после добавления.

## Минимальный пример

```csharp
var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
var counts = new Dictionary<string, int>();
var queue = new PriorityQueue<string, int>();

foreach (var word in "b a B c a".Split(' '))
    if (seen.Add(word)) counts[word] = word.Length;

queue.Enqueue("low", 10);
queue.Enqueue("high", 1);
Console.WriteLine($"{seen.Count} {queue.Dequeue()}");   // 3 high
```

## Когда применять, а когда нет

- ✅ Выбор коллекции под задачу, разбор производительности, подготовка к собеседованию, ревью кода с коллекциями.
- ❌ Первое знакомство с `List<T>`, `Dictionary` и интерфейсами — начните с [модуля 06](../06-collections-and-generics/basics.ru.md).

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | карта всех коллекций, назначение и минимальный пример каждой, как выбрать |
| [2. Продвинутая теория](advanced.ru.md) | сложность операций, компараторы, поиск по span, алгоритмы на куче, диапазоны, builder'ы, `GetOrAdd` + `Lazy`, `CollectionsMarshal` |
| [3. Экспертная теория](expert.ru.md) | устройство каждой коллекции, справочник интерфейсов, подвохи, code review, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md): top-K, LRU, бронирование, мемоизация, слияние |
| 5. Запускаемые примеры | [code/Examples](code/Examples/Ex01_Sequences.cs) |
| 6. Тесты | [code/Tests](code/Tests/Tests.cs): `dotnet test` в `code/` |

## Связанные материалы

- Пререквизиты: [06 · Коллекции и обобщения](../06-collections-and-generics/overview.ru.md), [05 · Интерфейсы, структуры, записи](../05-interfaces-structs-records/overview.ru.md)
- Дальше: [07 · LINQ](../07-linq/overview.ru.md), [12a · Span и Memory](../12a-span-and-memory/overview.ru.md), [18 · Многопоточность](../18-concurrency/overview.ru.md), [19 · Производительность](../19-performance/overview.ru.md)
- Структуры данных: [стеки, очереди, хеш-таблицы](../../../algorithms/modules/03-stacks-queues-hash-tables/overview.ru.md), [кучи](../../../algorithms/modules/07-heaps-and-priority-queues/overview.ru.md)
- Аналоги: [Python](../../../python/modules/02-types-and-data-structures/overview.ru.md), [JavaScript](../../../javascript/modules/07-arrays-and-collections/overview.ru.md), [Go](../../../golang/modules/02-slices-maps-strings/overview.ru.md), [Rust](../../../rust/modules/04-collections-and-strings/overview.ru.md)
- Механизмы синхронизации потоков: [18b · Справочник механизмов синхронизации .NET](../18b-synchronization-catalog/overview.ru.md)
- Строки и текст: [02a · Строки и текст в .NET](../02a-strings-and-text/overview.ru.md) — сравнение, культуры, Unicode, кодировки, форматирование, регулярные выражения
- Все операторы: [07a · Каталог операторов LINQ](../07a-linq-operators-catalog/overview.ru.md) — поведение, выполнение и стоимость
