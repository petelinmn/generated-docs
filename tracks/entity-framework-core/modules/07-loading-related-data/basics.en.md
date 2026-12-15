---
title: "Loading related data: basics"
lang: en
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

# Loading related data: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on [relationships](../05-relationships/basics.en.md). Code: [Ex02_Include.cs](code/Examples/Ex02_Include.cs), [Ex03_Explicit.cs](code/Examples/Ex03_Explicit.cs).

## Navigations do not load themselves

If you do not ask, `customer.Orders` is empty. EF Core deliberately makes no hidden queries. Three ways of loading:

| Way | How | When |
|---|---|---|
| Eager | `Include` in the query | almost always |
| Explicit | `Entry(e).Collection(...).Load()` | the decision is made later |
| Lazy | proxies, `virtual` | carefully, see [advanced](advanced.en.md) |

## Include and ThenInclude

```csharp
var ada = context.Customers.Include(c => c.Orders).Single(c => c.Name == "Ada");
// ada.Orders.Count == 2, commands == 1
```

`ThenInclude` goes one level lower:

```csharp
context.Customers.Include(c => c.Orders).ThenInclude(o => o.Lines).Single(c => c.Name == "Ada");
// 3 lines in total, still 1 command
```

Results of a run: `(2, 1)` and `(3, 1)`: everything is loaded, the command is one. For a required reference (`Product.Category`) an `INNER JOIN` is used.

Rules:

- `Include` applies to what the query returns as entities; after a `Select` into a projection it is ignored (checked: the query runs, there is no collection in the result).
- Several `Include`s per query are fine.
- What is loaded stays in the tracker: even with separate queries EF Core links the objects — `ada.Orders.Count == 2` after an independent query of the orders (fix-up from [relationships](../05-relationships/basics.en.md)).

## Filtered Include

```csharp
context.Customers.Include(c => c.Orders.Where(o => o.Status != OrderStatus.New))
```

Only matching orders are loaded: one of two for Linus.

## Explicit loading

```csharp
var entry = context.Entry(ada).Collection(c => c.Orders);
entry.IsLoaded;   // false
entry.Load();     // one query
entry.IsLoaded;   // true, ada.Orders.Count == 2
context.Entry(robot).Reference(p => p.Category).Load();   // "Toys"
```

`entry.Query()` returns an `IQueryable` over the related collection — you can count without loading: `Query().Count(o => o.Status == Shipped)` returned `1`, while `ada.Orders.Count == 0`.

## Common mistakes

- ❌ Forgetting `Include` and being surprised by an empty collection → ✅ load explicitly or project the needed fields.
- ❌ `Include` after `Select` → ✅ it is pointless, use a whole projection.
- ❌ A loop with a query per element → ✅ see N+1 in the [advanced theory](advanced.en.md).

## Related materials

- [Overview](overview.en.md), [advanced](advanced.en.md), [expert](expert.en.md)
- [C# · EF Core, basics](../../../csharp/modules/15-ef-core/basics.en.md)
- [SQL — JOINs](../../../sql/overview.en.md)

## Sources

- [Loading Related Data](https://learn.microsoft.com/en-us/ef/core/querying/related-data/)
- [Eager loading](https://learn.microsoft.com/en-us/ef/core/querying/related-data/eager)
- [Explicit loading](https://learn.microsoft.com/en-us/ef/core/querying/related-data/explicit)
