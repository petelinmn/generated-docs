---
title: "Querying with LINQ: basics"
lang: en
track: entity-framework-core
kind: module
doc: basics
slug: 03-querying-with-linq
part: 1
tags: [ef-core, linq, iqueryable, deferred-execution, projection]
versions: "EF Core 11.0, .NET 11"
status: draft
updated: 2026-12-15
---

# Querying with LINQ: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [02 · Modelling basics](../02-modeling-basics/overview.en.md), [C# · LINQ](../../../csharp/modules/07-linq/overview.en.md) · **Time:** ~1.5 h

## Why it matters

Queries are how you read data. Three things matter: what runs in the database, when the query goes out and how much data comes back. All examples of the module use a small shop model: categories, products, customers, orders ([Shop.cs](code/Examples/Shop.cs)).

## Query operators

```csharp
public static List<string> CheapInStock(ShopContext context, decimal maxPrice) =>
    context.Products
        .Where(p => p.Price <= maxPrice && p.Stock > 0)
        .OrderBy(p => p.Price)
        .Select(p => p.Name)
        .ToList();
```

- `Where` is the condition (`WHERE`), `OrderBy`/`ThenBy` is sorting (`ORDER BY`), `Select` chooses columns.
- A C# condition turns into SQL; the value `maxPrice` goes as the parameter `@maxPrice`.
- The result for `25`: `["Cards", "Puzzle", "Robot"]`.

The SQL can be seen with the `ToQueryString()` method:

```text
.param set @maxPrice '25.0'

SELECT "p"."Name"
FROM "Products" AS "p"
WHERE ef_compare("p"."Price", @maxPrice) <= 0 AND "p"."Stock" > 0
ORDER BY "p"."Price" COLLATE "EF_DECIMAL"
```

(`ef_compare` and `EF_DECIMAL` are a quirk of the SQLite provider for `decimal`; in SQL Server and PostgreSQL the comparison looks ordinary.) Code: [Ex02_Queries.cs](code/Examples/Ex02_Queries.cs).

## Projections

`Select` with a new object fetches only the needed columns, and EF Core adds the `JOIN` over a navigation itself:

```csharp
context.Products
    .OrderBy(p => p.Name)
    .Select(p => new ProductCard(p.Name, p.Price, p.Category!.Name))
    .ToList();
```

```text
SELECT "p"."Name", "p"."Price", "c"."Name"
FROM "Products" AS "p"
INNER JOIN "Categories" AS "c" ON "p"."CategoryId" = "c"."Id"
ORDER BY "p"."Name"
```

A projection does not load whole entities, creates no tracked objects and reads less data — the main way to speed up reading. The first card: `ProductCard { Name = "C# in Depth", Price = 45, Category = "Books" }`.

## Operators that run the query

| Operator | Result | If there are no rows / several |
|---|---|---|
| `ToList()` | a list | an empty list |
| `First()` / `FirstOrDefault()` | the first row | an exception / `null` |
| `Single()` / `SingleOrDefault()` | the only row | an exception / `null`; more than one — an exception |
| `Any()` | `true`/`false` | |
| `Count()` | a number | |

For `Terminals` on the test data: `First` by price is `Cards`, `Single` by name is `Chess`, `Any(Stock == 0)` is `True`, `Count(Price > 20)` is `4`. `SingleOrDefault(p => p.Price > 0)` with six rows throws `InvalidOperationException`, and for a missing name returns `null`.

## Deferred execution

A query is a description, not a result. It runs when enumerated:

```csharp
IQueryable<Product> q = c.Products.Where(p => p.Price > 10);   // 0 commands
_ = q.ToList();                                                 // 1 command
_ = q.Count();                                                  // one more command
```

The result of the check (the number of SQL commands for "build", "enumerate once", "enumerate twice"): `(0, 1, 2)`.

A variable in a query is read at the moment of execution:

```csharp
decimal limit = 10m;
IQueryable<Product> query = context.Products.Where(p => p.Price > limit);
int first = query.Count();   // 5
limit = 40m;
int second = query.Count();  // 2
```

The result is `(5, 2)`: changing `limit` between enumerations changed the query too. Code: [Ex03_Deferred.cs](code/Examples/Ex03_Deferred.cs).

## Beginner mistakes

- ❌ Calling `ToList()` and only then `Where` → ✅ filter before `ToList()`: otherwise the whole table is loaded into memory (in the example 6 rows were loaded to keep 4).
- ❌ Enumerating one `IQueryable` several times, thinking the result is cached → ✅ each time is a new command; keep the result in a list.
- ❌ `First()` without `OrderBy` → ✅ without sorting the "first" row is undefined.
- ❌ `Single()` where several rows are allowed → ✅ use `First`.

## Related materials

- [Module overview](overview.en.md)
- [C# · LINQ](../../../csharp/modules/07-linq/overview.en.md)
- [C# · EF Core, basics](../../../csharp/modules/15-ef-core/basics.en.md)
- [SQL: SELECT](../../../sql/overview.en.md)

## Sources

- [Querying Data](https://learn.microsoft.com/en-us/ef/core/querying/)
- [How Queries Work](https://learn.microsoft.com/en-us/ef/core/querying/how-query-works)
- [Client vs. Server Evaluation](https://learn.microsoft.com/en-us/ef/core/querying/client-eval)
