---
title: "Производительность: продвинутая теория"
lang: ru
track: entity-framework-core
kind: module
doc: advanced
slug: 13-performance
part: 3
tags: [ef-core, performance, compiled-queries, query-cache, context-pooling, keyset-paging, no-tracking, query-plan]
versions: "EF Core 11.0, .NET 11"
status: draft
updated: 2026-12-15
---

# Производительность: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Код: [Ex03_Compiled.cs](code/Examples/Ex03_Compiled.cs).

## Кэш запросов

EF Core транслирует дерево выражения LINQ в SQL, и это дорого. Результат кэшируется по **форме** запроса. Переменная в запросе становится параметром, поэтому один и тот же запрос с разными значениями компилируется один раз (проверено подсчётом событий `QueryCompilationStarting`):

```csharp
foreach (int n in new[] { 1, 5, 10 })
    context.Products.Where(p => p.Stock > n).ToList();      // 1 compilation
```

Литеральные константы входят в форму запроса — три разных константы дают три компиляции:

```csharp
context.Products.Where(p => p.Stock > 1).ToList();
context.Products.Where(p => p.Stock > 5).ToList();
context.Products.Where(p => p.Stock > 10).ToList();         // 3 compilations
```

Результат: `1` и `3`. Практический вывод: значения, которые меняются, передавайте переменными, а не подставляйте константами в текст запроса.

Кэш живёт не в контексте, а в сервис-провайдере (общем для контекстов одного типа и настроек): второй контекст с тем же запросом не компилирует его заново — `(1, 0)`.

## EF.CompileQuery

Скомпилированный запрос — делегат: EF Core один раз строит трансляцию, а вызовы идут без поиска в кэше и без разбора дерева.

```csharp
static readonly Func<ShopContext, int, Product?> ById =
    EF.CompileQuery((ShopContext c, int id) => c.Products.SingleOrDefault(p => p.Id == id));

static readonly Func<ShopContext, decimal, IEnumerable<string>> NamesAbove =
    EF.CompileQuery((ShopContext c, decimal price) =>
        c.Products.Where(p => p.Price > price).OrderBy(p => p.Name).Select(p => p.Name));

ById(context, 3)?.Name;        // "Robot"
NamesAbove(context, 40m);      // ["C# in Depth", "EF Core in Action"]
ById(context, 999);            // null
```

Хранить делегат нужно в `static readonly` поле. Выигрыш заметен только на горячих путях (тысячи вызовов в секунду) и измеряется бенчмарком, а не предполагается.

## Ограничения скомпилированных запросов

- Параметры — только простые значения и контекст; нельзя передавать `IQueryable` или лямбды.
- Результат — `IEnumerable<T>`, `IAsyncEnumerable<T>`, `Task<T>` или одно значение; `ToList` вызывайте сами.
- Динамическую форму запроса (условные `Where`) так не выразить: на каждую форму — свой делегат.

## Привычки, которые экономят время

| Привычка | Почему |
|---|---|
| `Select` вместо загрузки сущности | меньше столбцов и трафика |
| `AsNoTracking` для чтения | нет записей в трекере |
| Один запрос вместо цикла | один сетевой круг |
| Переменные вместо констант | один план в кэше |
| `Any()` вместо `Count() > 0` | не считает всё |

## Связанные материалы

- [Базовый уровень](basics.ru.md), [экспертный уровень](expert.ru.md).
- [Сырой SQL](../12-raw-sql/basics.ru.md): когда LINQ не справляется.

## Источники

См. список ниже.

## Связанные материалы

- [Обзор](overview.ru.md), [базовая](basics.ru.md), [экспертная](expert.ru.md)
- [C# · EF Core, продвинутая теория](../../../csharp/modules/15-ef-core/advanced.ru.md)
- [SQL](../../../sql/overview.ru.md)

## Источники

- [Advanced Performance Topics](https://learn.microsoft.com/en-us/ef/core/performance/advanced-performance-topics)
- [Efficient Querying](https://learn.microsoft.com/en-us/ef/core/performance/efficient-querying)
