---
title: "Загрузка связанных данных: базовая теория"
lang: ru
track: entity-framework-core
kind: module
doc: basics
slug: 07-loading-related-data
part: 2
tags: [ef-core, include, lazy-loading, explicit-loading, split-query, n-plus-one]
versions: "EF Core 11.0, .NET 11"
status: draft
updated: 2026-12-15
---

# Загрузка связанных данных: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [связи](../05-relationships/basics.ru.md). Код: [Ex02_Include.cs](code/Examples/Ex02_Include.cs), [Ex03_Explicit.cs](code/Examples/Ex03_Explicit.cs).

## Навигации не загружаются сами

Если не попросить, `customer.Orders` пуста. EF Core специально не делает скрытых запросов. Три способа загрузки:

| Способ | Как | Когда |
|---|---|---|
| Жадная | `Include` в запросе | почти всегда |
| Явная | `Entry(e).Collection(...).Load()` | решение принято позже |
| Ленивая | прокси, `virtual` | осторожно, см. [продвинутую](advanced.ru.md) |

## Include и ThenInclude

```csharp
var ada = context.Customers.Include(c => c.Orders).Single(c => c.Name == "Ada");
// ada.Orders.Count == 2, commands == 1
```

`ThenInclude` спускается на уровень ниже:

```csharp
context.Customers.Include(c => c.Orders).ThenInclude(o => o.Lines).Single(c => c.Name == "Ada");
// 3 lines in total, still 1 command
```

Результаты запуска: `(2, 1)` и `(3, 1)`: загружено всё, команда одна. Для обязательной ссылки (`Product.Category`) используется `INNER JOIN`.

Правила:

- `Include` действует на то, что запрос возвращает как сущности; после `Select` в проекцию он игнорируется (проверено: запрос выполняется, коллекции в результате нет).
- Несколько `Include` на один запрос допустимы.
- Загруженное остаётся в трекере: даже отдельными запросами EF Core сам свяжет объекты — `ada.Orders.Count == 2` после независимого запроса заказов (fix-up из [связей](../05-relationships/basics.ru.md)).

## Фильтруемый Include

```csharp
context.Customers.Include(c => c.Orders.Where(o => o.Status != OrderStatus.New))
```

Загружаются только подходящие заказы: у Linus один из двух.

## Явная загрузка

```csharp
var entry = context.Entry(ada).Collection(c => c.Orders);
entry.IsLoaded;   // false
entry.Load();     // one query
entry.IsLoaded;   // true, ada.Orders.Count == 2
context.Entry(robot).Reference(p => p.Category).Load();   // "Toys"
```

`entry.Query()` возвращает `IQueryable` по связанной коллекции — можно посчитать, не загружая: `Query().Count(o => o.Status == Shipped)` вернул `1`, при этом `ada.Orders.Count == 0`.

## Частые ошибки

- ❌ Забыть `Include` и удивляться пустой коллекции → ✅ загрузите явно или спроектируйте нужные поля.
- ❌ `Include` после `Select` → ✅ он бессмыслен, используйте проекцию целиком.
- ❌ Цикл с запросом на каждый элемент → ✅ см. N+1 в [продвинутой теории](advanced.ru.md).

## Связанные материалы

- [Обзор](overview.ru.md), [продвинутая](advanced.ru.md), [экспертная](expert.ru.md)
- [C# · EF Core, базовая теория](../../../csharp/modules/15-ef-core/basics.ru.md)
- [SQL — соединения JOIN](../../../sql/overview.ru.md)

## Источники

- [Loading Related Data](https://learn.microsoft.com/en-us/ef/core/querying/related-data/)
- [Eager loading](https://learn.microsoft.com/en-us/ef/core/querying/related-data/eager)
- [Explicit loading](https://learn.microsoft.com/en-us/ef/core/querying/related-data/explicit)
