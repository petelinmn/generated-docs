---
title: "Производительность: базовая теория"
lang: ru
track: entity-framework-core
kind: module
doc: basics
slug: 13-performance
part: 3
tags: [ef-core, performance, compiled-queries, query-cache, context-pooling, keyset-paging, no-tracking, query-plan]
versions: "EF Core 11.0, .NET 11"
status: draft
updated: 2026-12-15
---

# Производительность: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [запросы LINQ](../03-querying-with-linq/basics.ru.md) и [отслеживание изменений](../08-change-tracking/basics.ru.md). Код: [Ex02_Analyze.cs](code/Examples/Ex02_Analyze.cs).

## Сначала измерить

`ToQueryString()` показывает SQL, не выполняя запрос:

```csharp
int min = 10;
context.Products.Where(p => p.Stock > min).OrderBy(p => p.Name).Select(p => p.Name).ToQueryString();
```

```sql
.param set @min 10

SELECT "p"."Name"
FROM "Products" AS "p"
WHERE "p"."Stock" > @min
ORDER BY "p"."Name"
```

Переменная `min` ушла параметром `@min`, а в `SELECT` только один столбец. Для запросов, которые уже выполнились, смотрите лог команд (`LogTo`, см. [Shop.cs](code/Examples/Shop.cs)).

## Читайте только нужное

Сущность читает все столбцы, проекция — только перечисленные (проверено):

```text
Product:             Id, CategoryId, Name, Price, Stock
Select(Name, Price): Name, Price
```

Правило: для списков и отчётов — проекция в DTO или анонимный тип; сущность нужна, когда вы будете её менять.

## AsNoTracking

Отслеживаемый запрос заводит запись в трекере на каждую сущность, и это стоит памяти и времени. После чтения шести товаров:

```text
tracked: 6 entries, AsNoTracking: 0 entries
```

Для запросов только на чтение добавляйте `AsNoTracking()`. Подробности — в модуле про [отслеживание изменений](../08-change-tracking/basics.ru.md).

## Число обращений к базе

Цикл с запросом на каждую итерацию — это N+1 (см. [загрузку связанных данных](../07-loading-related-data/basics.ru.md)). Для пяти заказов:

```csharp
foreach (var o in context.Orders.ToList())                       // 1 + 5 more commands
    context.OrderLines.Where(l => l.OrderId == o.Id).Sum(l => l.Quantity);

context.Orders.Select(o => o.Lines.Sum(l => l.Quantity)).ToList();  // 1 command
```

Проверено подсчётом команд: цикл — `6` команд (один запрос заказов и по одному на каждый из пяти), вариант с подзапросом — `1`. Каждая лишняя команда — это сетевой круг до базы.

## Вынесите работу на сервер

Фильтрация, сортировка, агрегаты и `Count` выполняются в базе, а не после `ToList()`. `context.Products.ToList().Where(...)` тянет всю таблицу в память.

## Связанные материалы

- [Продвинутый уровень](advanced.ru.md): кэш запросов и скомпилированные запросы.
- [Загрузка связанных данных](../07-loading-related-data/basics.ru.md), [отслеживание изменений](../08-change-tracking/basics.ru.md).

## Источники

См. список ниже.

## Связанные материалы

- [Обзор](overview.ru.md), [продвинутая](advanced.ru.md), [экспертная](expert.ru.md)
- [C# · EF Core, базовая теория](../../../csharp/modules/15-ef-core/basics.ru.md)
- [SQL](../../../sql/overview.ru.md)

## Источники

- [Efficient Querying](https://learn.microsoft.com/en-us/ef/core/performance/efficient-querying)
- [Tracking vs. No-Tracking Queries](https://learn.microsoft.com/en-us/ef/core/querying/tracking)
