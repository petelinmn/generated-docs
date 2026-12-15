---
title: "Performance: basics"
lang: en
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

# Performance: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on [LINQ queries](../03-querying-with-linq/basics.en.md) and [change tracking](../08-change-tracking/basics.en.md). Code: [Ex02_Analyze.cs](code/Examples/Ex02_Analyze.cs).

## Measure first

`ToQueryString()` shows the SQL without running the query:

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

The variable `min` went as the parameter `@min`, and `SELECT` has only one column. For queries that have already run, look at the command log (`LogTo`, see [Shop.cs](code/Examples/Shop.cs)).

## Read only what you need

An entity reads all columns, a projection reads only the listed ones (checked):

```text
Product:             Id, CategoryId, Name, Price, Stock
Select(Name, Price): Name, Price
```

The rule: for lists and reports use a projection into a DTO or an anonymous type; you need an entity when you are going to change it.

## AsNoTracking

A tracked query adds a tracker entry for each entity, and that costs memory and time. After reading six products:

```text
tracked: 6 entries, AsNoTracking: 0 entries
```

For read-only queries add `AsNoTracking()`. The details are in the [change tracking](../08-change-tracking/basics.en.md) module.

## The number of round trips

A loop with a query on every iteration is N+1 (see [loading related data](../07-loading-related-data/basics.en.md)). For five orders:

```csharp
foreach (var o in context.Orders.ToList())                       // 1 + 5 more commands
    context.OrderLines.Where(l => l.OrderId == o.Id).Sum(l => l.Quantity);

context.Orders.Select(o => o.Lines.Sum(l => l.Quantity)).ToList();  // 1 command
```

Checked by counting commands: the loop is `6` commands (one query of orders and one for each of the five), the subquery version is `1`. Every extra command is a network trip to the database.

## Move the work to the server

Filtering, sorting, aggregates and `Count` run in the database, not after `ToList()`. `context.Products.ToList().Where(...)` pulls the whole table into memory.

## Related materials

- [Advanced level](advanced.en.md): the query cache and compiled queries.
- [Loading related data](../07-loading-related-data/basics.en.md), [change tracking](../08-change-tracking/basics.en.md).

## Sources

See the list below.

## Related materials

- [Overview](overview.en.md), [advanced](advanced.en.md), [expert](expert.en.md)
- [C# · EF Core, basics](../../../csharp/modules/15-ef-core/basics.en.md)
- [SQL](../../../sql/overview.en.md)

## Sources

- [Efficient Querying](https://learn.microsoft.com/en-us/ef/core/performance/efficient-querying)
- [Tracking vs. No-Tracking Queries](https://learn.microsoft.com/en-us/ef/core/querying/tracking)
