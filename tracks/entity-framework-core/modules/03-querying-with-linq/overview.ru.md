---
title: "Запросы LINQ"
lang: ru
track: entity-framework-core
kind: module
doc: overview
slug: 03-querying-with-linq
part: 1
levels: [1, 2, 3, 4, 5, 6]
tags: [ef-core, linq, iqueryable, deferred-execution, query-translation, projection]
versions: "EF Core 11.0, .NET 11"
status: draft
updated: 2026-12-15
---

# Запросы LINQ

🌐 **Русский** · [English](overview.en.md)

## Коротко

Запрос в EF Core пишется на LINQ над `DbSet<T>`: `Where`, `OrderBy`, `Select`, `GroupBy`. Это не обычный LINQ над коллекцией в памяти: выражения строят **дерево выражений** (expression tree), которое провайдер переводит в SQL при перечислении запроса. Поэтому важно знать, что переводится, что нет, когда запрос выполняется и сколько команд уходит в базу.

## Ключевые идеи

- **`IQueryable<T>` — описание запроса.** Операторы `Where`, `Select` и другие ничего не выполняют; SQL уходит при `ToList`, `First`, `Count`, `foreach` (отложенное выполнение).
- **Каждое перечисление — новый запрос в базу:** построение запроса — 0 команд, одно перечисление — 1, два — 2.
- **Переменные превращаются в параметры:** замыкание читается при выполнении, а не при построении запроса, и в SQL попадает параметр, а не текст.
- **Не всё переводится.** Метод, существующий только в C#, внутри `Where` даёт `InvalidOperationException ... could not be translated`; `AsEnumerable()` переключает на LINQ to Objects.
- **Проекция в `Select` выбирает только нужные столбцы** и сама добавляет `JOIN` по навигациям.
- **`GroupBy` и агрегаты** (`Count`, `Sum`, `Max`) переводятся в `GROUP BY`; фильтр по агрегату — в `HAVING`.
- **Постраничность требует стабильного `ORDER BY`**, иначе страницы пересекаются или теряют строки.

## Минимальный пример

```csharp
// Filtering and ordering happen in the database; only the names come back.
public static List<string> CheapInStock(ShopContext context, decimal maxPrice) =>
    context.Products
        .Where(p => p.Price <= maxPrice && p.Stock > 0)
        .OrderBy(p => p.Price)
        .Select(p => p.Name)
        .ToList();
```

Для `maxPrice = 25` результат `["Cards", "Puzzle", "Robot"]`. Запрос ушёл в SQLite одной командой (для SQLite сравнение `decimal` оформлено функцией `ef_compare`):

```text
SELECT "p"."Name"
FROM "Products" AS "p"
WHERE ef_compare("p"."Price", @maxPrice) <= 0 AND "p"."Stock" > 0
ORDER BY "p"."Price" COLLATE "EF_DECIMAL"
```

## Когда применять и когда нет

- ✅ Обычные запросы: фильтры, сортировка, проекции, агрегаты, постраничность.
- ✅ Составные запросы: условия добавляются по шагам, SQL получается один.
- ❌ Логика, которую нельзя выразить в SQL (свой метод, сложный алгоритм): сначала сузьте выборку в базе, затем `AsEnumerable()`.
- ❌ Сложные отчёты с оконными функциями и CTE: `FromSql` ([модуль 12](../../overview.ru.md#часть-2-продвинутые-темы)) или [Dapper](../../../csharp/libraries/dapper/overview.ru.md).

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | операторы запросов, проекции, `First`/`Single`/`Any`/`Count`, отложенное выполнение, `ToQueryString` |
| [2. Продвинутая теория](advanced.ru.md) | что переводится, `AsEnumerable`, `Contains`/`Like`, составные запросы, постраничность, `GroupBy` |
| [3. Экспертная теория](expert.ru.md) | конвейер перевода; параметризация; справочник операторов; подвохи; вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| [5. Запускаемые примеры](code/) | `code/Examples/` и `code/Solutions/` |
| [6. Тесты](code/) | `code/Tests/` — `dotnet test` в папке `code/` |

## Связанные материалы

- Дальше: [04 · Сохранение данных](../04-saving-data/overview.ru.md)
- Пререквизиты: [02 · Основы моделирования](../02-modeling-basics/overview.ru.md), [C# · LINQ](../../../csharp/modules/07-linq/overview.ru.md)
- То же в одном модуле: [C# · EF Core](../../../csharp/modules/15-ef-core/overview.ru.md)
- Язык запросов: [SQL · SELECT](../../../sql/overview.ru.md)
- Пагинация и фильтрация: [рецепт](../../../csharp/recipes/pagination-filtering/overview.ru.md)
- То же в других треках: [Python · Работа с БД](../../../python/modules/20-databases/overview.ru.md) (запросы SQLAlchemy)
