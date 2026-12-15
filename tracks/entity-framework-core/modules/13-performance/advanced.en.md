---
title: "Performance: advanced"
lang: en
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

# Performance: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Code: [Ex03_Compiled.cs](code/Examples/Ex03_Compiled.cs).

## The query cache

EF Core translates the LINQ expression tree to SQL, and that is expensive. The result is cached by the **shape** of the query. A variable in the query becomes a parameter, so the same query with different values is compiled once (checked by counting `QueryCompilationStarting` events):

```csharp
foreach (int n in new[] { 1, 5, 10 })
    context.Products.Where(p => p.Stock > n).ToList();      // 1 compilation
```

Literal constants are part of the query shape — three different constants give three compilations:

```csharp
context.Products.Where(p => p.Stock > 1).ToList();
context.Products.Where(p => p.Stock > 5).ToList();
context.Products.Where(p => p.Stock > 10).ToList();         // 3 compilations
```

The result: `1` and `3`. The practical conclusion: pass values that change as variables, not as constants in the query text.

The cache lives not in the context but in the service provider (shared by contexts of one type and configuration): a second context with the same query does not compile it again — `(1, 0)`.

## EF.CompileQuery

A compiled query is a delegate: EF Core builds the translation once, and calls go without a cache lookup and without parsing the tree.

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

Keep the delegate in a `static readonly` field. The gain is noticeable only on hot paths (thousands of calls per second) and is measured with a benchmark, not assumed.

## Limits of compiled queries

- Parameters are only simple values and the context; you cannot pass an `IQueryable` or lambdas.
- The result is `IEnumerable<T>`, `IAsyncEnumerable<T>`, `Task<T>` or a single value; call `ToList` yourself.
- A dynamic query shape (conditional `Where`) cannot be expressed this way: one delegate per shape.

## Habits that save time

| Habit | Why |
|---|---|
| `Select` instead of loading an entity | fewer columns and traffic |
| `AsNoTracking` for reads | no tracker entries |
| One query instead of a loop | one network trip |
| Variables instead of constants | one plan in the cache |
| `Any()` instead of `Count() > 0` | does not count everything |

## Related materials

- [Basic level](basics.en.md), [expert level](expert.en.md).
- [Raw SQL](../12-raw-sql/basics.en.md): when LINQ is not enough.

## Sources

See the list below.

## Related materials

- [Overview](overview.en.md), [basics](basics.en.md), [expert](expert.en.md)
- [C# · EF Core, advanced](../../../csharp/modules/15-ef-core/advanced.en.md)
- [SQL](../../../sql/overview.en.md)

## Sources

- [Advanced Performance Topics](https://learn.microsoft.com/en-us/ef/core/performance/advanced-performance-topics)
- [Efficient Querying](https://learn.microsoft.com/en-us/ef/core/performance/efficient-querying)
