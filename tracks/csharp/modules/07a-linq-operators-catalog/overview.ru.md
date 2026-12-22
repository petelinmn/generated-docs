---
title: "Каталог операторов LINQ"
lang: ru
track: csharp
kind: module
doc: overview
slug: 07a-linq-operators-catalog
part: 1
levels: [1, 2, 3, 4, 5, 6]
tags: [linq, deferred-execution, iterators, yield, aggregation, sorting, group-join, iqueryable, async-streams]
versions: ".NET 11, C# 15"
status: verified
updated: 2026-12-22
---

# Каталог операторов LINQ

🌐 **Русский** · [English](overview.en.md)

## Коротко

Справочник по операторам LINQ в .NET 11: что делает каждый, когда выполняется, сколько читает из источника и сколько стоит. Включает новинки .NET 9–11 (`CountBy`, `AggregateBy`, `Index`, `LeftJoin`, `RightJoin`, `FullJoin`, `Shuffle`, `Sequence`), асинхронные потоки и `IQueryable`. Введение в LINQ — в [модуле 07](../07-linq/overview.ru.md).

## Ключевые идеи

- Большинство операторов отложены; выполняют запрос `To…`, агрегаты и выбор элемента.
- Потоковые операторы отдают элементы по одному, буферизующие читают всё.
- У операторов есть быстрые пути по типу источника, поэтому число вызовов лямбд — не часть контракта.
- Новые операторы часто дешевле старых идиом: `CountBy` вместо `GroupBy`, `MinBy` вместо `OrderBy().First()`.
- Пустая последовательность требует отдельного решения: `First`, `Max`, `Average`.

## Минимальный пример

```csharp
var words = new[] { "b", "a", "b" };
foreach (var (word, count) in words.CountBy(w => w).OrderByDescending(p => p.Value))
    Console.WriteLine($"{word}: {count}");   // b: 2, a: 1
```

## Когда применять, а когда нет

- ✅ Найти подходящий оператор, понять стоимость запроса, подготовиться к ревью и собеседованию.
- ❌ Первое знакомство с LINQ — начните с [модуля 07](../07-linq/basics.ru.md). Запросы к базе и их перевод в SQL — [15 · EF Core](../15-ef-core/overview.ru.md).

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | фильтрация, проекция, выбор элемента, проверки, агрегаты, материализация |
| [2. Продвинутая теория](advanced.ru.md) | сортировка, группировка, соединения, множества, генерация, свои операторы, async, `IQueryable` |
| [3. Экспертная теория](expert.ru.md) | поток и буфер, быстрые пути, замеры, таблица всех операторов, подвохи, code review, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [6 упражнений](exercises.ru.md) |
| 5. Запускаемые примеры | [code/Examples](code/Examples/Ex01_Filtering.cs) |
| 6. Тесты | [code/Tests](code/Tests/Tests.cs): `dotnet test` в `code/` |

## Связанные материалы

- Пререквизиты: [07 · LINQ](../07-linq/overview.ru.md)
- Рядом: [06a · Справочник коллекций .NET](../06a-collections-catalog/overview.ru.md), [10a · Асинхронность в .NET](../10a-async-catalog/overview.ru.md), [19 · Производительность](../19-performance/overview.ru.md)
- База данных: [15 · EF Core](../15-ef-core/overview.ru.md)
