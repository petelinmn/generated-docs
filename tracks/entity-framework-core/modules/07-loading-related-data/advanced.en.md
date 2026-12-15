---
title: "Loading related data: advanced"
lang: en
track: entity-framework-core
kind: module
doc: advanced
slug: 07-loading-related-data
part: 2
tags: [ef-core, include, lazy-loading, explicit-loading, split-query, n-plus-one]
versions: "EF Core 11.0, .NET 11"
status: draft
updated: 2026-12-15
---

# Loading related data: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Code: [Ex04_Split.cs](code/Examples/Ex04_Split.cs), [Ex05_LazyAndAuto.cs](code/Examples/Ex05_LazyAndAuto.cs).

## The N+1 problem

```csharp
var customers = context.Customers.OrderBy(c => c.Id).ToList();                    // 1 query
var counts = customers.Select(c => context.Orders.Count(o => o.CustomerId == c.Id)); // +3 queries
```

Result: 4 commands for three customers (`1 + N`). The fix — let the database count:

```csharp
context.Customers.OrderBy(c => c.Id).Select(c => c.Orders.Count).ToArray();   // 1 command: [2, 2, 1]
```

If you need entities, not numbers, use `Include`. If you need fields — a projection: it does not pull extra columns.

## Cartesian explosion and AsSplitQuery

One query with two levels of collections (`Customers → Orders → Lines`) returns one wide result: the parent rows repeat for every child. The more collections, the more duplicates.

```csharp
context.Customers.AsSplitQuery().Include(c => c.Orders).ThenInclude(o => o.Lines).ToList();
```

`AsSplitQuery` sends a command per collection: for this example 3 commands instead of one; the result is the same (5 orders). The trade-off: fewer duplicates and less memory, but no single snapshot of the data (it may change between commands) and more round trips. The default mode is `AsSingleQuery`; a global mode can be set when configuring the provider (`UseSqlite(..., o => o.UseQuerySplittingBehavior(...))`). If EF Core sees several collections in one query without an explicit mode, it logs a warning.

## Lazy loading

You need the package `Microsoft.EntityFrameworkCore.Proxies`, `UseLazyLoadingProxies()` and `virtual` navigations:

```csharp
public virtual List<Emp> Emps { get; set; } = [];
```

Every first access to a navigation is a separate query: a loop over two departments gave 3 commands (the list + one per department), sizes `[2, 1]`. Without proxies the same code sees empty collections and sends one command: `[0]`. Lazy loading is handy in prototypes and dangerous in web requests: N+1 is not obvious and works only while the context is alive.

## AutoInclude

```csharp
modelBuilder.Entity<Product>().Navigation(p => p.Category).AutoInclude();
```

Now `context.Products.Single().Category` is filled without `Include`: `"Toys"`. `IgnoreAutoIncludes()` in a query turns this off: `null`. Use it for navigations that are always needed (for example, a currency lookup).

## Best practices

- For reading under an API — projections into DTOs.
- For changing — `Include` only what is needed.
- Check the command count in tests (the `RelationalEventId.CommandExecuted` log, as in the [code](code/Examples/Ex02_Include.cs)).
- Decide on `AsSplitQuery` by measuring, not by habit.

## Common mistakes

- ❌ Lazy loading in a JSON serializer → ✅ an avalanche of queries; use DTOs.
- ❌ Several nested collections in one query without splitting → ✅ `AsSplitQuery` or separate queries.
- ❌ `AutoInclude` on "heavy" navigations → ✅ only on light, always-needed ones.

## Related materials

- [Overview](overview.en.md), [basics](basics.en.md), [expert](expert.en.md)
- [C# · EF Core, advanced](../../../csharp/modules/15-ef-core/advanced.en.md)
- [SQL — JOINs](../../../sql/overview.en.md)

## Sources

- [Single vs. Split Queries](https://learn.microsoft.com/en-us/ef/core/querying/single-split-queries)
- [Lazy loading](https://learn.microsoft.com/en-us/ef/core/querying/related-data/lazy)
- [Loading Related Data](https://learn.microsoft.com/en-us/ef/core/querying/related-data/)
