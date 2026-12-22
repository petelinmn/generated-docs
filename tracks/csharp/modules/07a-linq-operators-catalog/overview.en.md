---
title: "LINQ operator catalog"
lang: en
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

# LINQ operator catalog

🌐 [Русский](overview.ru.md) · **English**

## In short

A reference to the LINQ operators in .NET 11: what each one does, when it runs, how much it reads from the source and what it costs. Includes the additions of .NET 9–11 (`CountBy`, `AggregateBy`, `Index`, `LeftJoin`, `RightJoin`, `FullJoin`, `Shuffle`, `Sequence`), async streams and `IQueryable`. The introduction to LINQ is in [module 07](../07-linq/overview.en.md).

## Key ideas

- Most operators are deferred; `To…`, aggregates and element selection run the query.
- Streaming operators yield elements one at a time, buffering ones read everything.
- Operators have fast paths by source type, so the number of lambda calls is not part of the contract.
- Newer operators are often cheaper than old idioms: `CountBy` instead of `GroupBy`, `MinBy` instead of `OrderBy().First()`.
- The empty sequence needs a separate decision: `First`, `Max`, `Average`.

## Minimal example

```csharp
var words = new[] { "b", "a", "b" };
foreach (var (word, count) in words.CountBy(w => w).OrderByDescending(p => p.Value))
    Console.WriteLine($"{word}: {count}");   // b: 2, a: 1
```

## When to use it and when not

- ✅ Finding the right operator, understanding the cost of a query, preparing for review and interviews.
- ❌ A first acquaintance with LINQ — start with [module 07](../07-linq/basics.en.md). Database queries and their translation to SQL — [15 · EF Core](../15-ef-core/overview.en.md).

## Levels

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | filtering, projection, element selection, checks, aggregates, materialization |
| [2. Advanced](advanced.en.md) | sorting, grouping, joins, sets, generation, your own operators, async, `IQueryable` |
| [3. Expert](expert.en.md) | streaming and buffering, fast paths, measurements, a table of all operators, gotchas, code review, questions |
| [4. Self-check](quiz.en.md) | quiz and [6 exercises](exercises.en.md) |
| 5. Runnable examples | [code/Examples](code/Examples/Ex01_Filtering.cs) |
| 6. Tests | [code/Tests](code/Tests/Tests.cs): `dotnet test` in `code/` |

## Related materials

- Prerequisites: [07 · LINQ](../07-linq/overview.en.md)
- Nearby: [06a · .NET collections reference](../06a-collections-catalog/overview.en.md), [10a · Asynchrony in .NET](../10a-async-catalog/overview.en.md), [19 · Performance](../19-performance/overview.en.md)
- Database: [15 · EF Core](../15-ef-core/overview.en.md)
