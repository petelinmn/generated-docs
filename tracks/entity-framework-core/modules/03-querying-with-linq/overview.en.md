---
title: "Querying with LINQ"
lang: en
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

# Querying with LINQ

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

A query in EF Core is written in LINQ over `DbSet<T>`: `Where`, `OrderBy`, `Select`, `GroupBy`. This is not ordinary LINQ over an in-memory collection: the expressions build an **expression tree**, which the provider translates to SQL when the query is enumerated. So it is important to know what translates, what does not, when the query runs and how many commands go to the database.

## Key ideas

- **`IQueryable<T>` is a description of a query.** Operators such as `Where` and `Select` execute nothing; the SQL goes out at `ToList`, `First`, `Count`, `foreach` (deferred execution).
- **Every enumeration is a new query to the database:** building a query — 0 commands, one enumeration — 1, two — 2.
- **Variables turn into parameters:** a closure is read at execution, not when the query is built, and SQL gets a parameter, not text.
- **Not everything translates.** A method that exists only in C# inside `Where` gives `InvalidOperationException ... could not be translated`; `AsEnumerable()` switches to LINQ to Objects.
- **A projection in `Select` fetches only the needed columns** and adds `JOIN`s over navigations itself.
- **`GroupBy` and aggregates** (`Count`, `Sum`, `Max`) translate to `GROUP BY`; a filter on an aggregate to `HAVING`.
- **Paging needs a stable `ORDER BY`**, otherwise pages overlap or lose rows.

## Minimal example

```csharp
// Filtering and ordering happen in the database; only the names come back.
public static List<string> CheapInStock(ShopContext context, decimal maxPrice) =>
    context.Products
        .Where(p => p.Price <= maxPrice && p.Stock > 0)
        .OrderBy(p => p.Price)
        .Select(p => p.Name)
        .ToList();
```

For `maxPrice = 25` the result is `["Cards", "Puzzle", "Robot"]`. The query went to SQLite as one command (for SQLite a `decimal` comparison is expressed with the function `ef_compare`):

```text
SELECT "p"."Name"
FROM "Products" AS "p"
WHERE ef_compare("p"."Price", @maxPrice) <= 0 AND "p"."Stock" > 0
ORDER BY "p"."Price" COLLATE "EF_DECIMAL"
```

## When to use and when not

- ✅ Ordinary queries: filters, sorting, projections, aggregates, paging.
- ✅ Composed queries: conditions are added step by step, and the SQL is still one statement.
- ❌ Logic that cannot be expressed in SQL (your own method, a complex algorithm): first narrow the selection in the database, then `AsEnumerable()`.
- ❌ Complex reports with window functions and CTEs: `FromSql` ([module 12](../../overview.en.md#part-2-advanced-topics)) or [Dapper](../../../csharp/libraries/dapper/overview.en.md).

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | query operators, projections, `First`/`Single`/`Any`/`Count`, deferred execution, `ToQueryString` |
| [2. Advanced](advanced.en.md) | what translates, `AsEnumerable`, `Contains`/`Like`, composed queries, paging, `GroupBy` |
| [3. Expert](expert.en.md) | the translation pipeline; parameterisation; an operator reference; gotchas; interview questions |
| [4. Self-check](quiz.en.md) | a quiz and [exercises](exercises.en.md) |
| [5. Runnable examples](code/) | `code/Examples/` and `code/Solutions/` |
| [6. Tests](code/) | `code/Tests/` — `dotnet test` in the `code/` folder |

## Related materials

- Next: [04 · Saving data](../04-saving-data/overview.en.md)
- Prerequisites: [02 · Modelling basics](../02-modeling-basics/overview.en.md), [C# · LINQ](../../../csharp/modules/07-linq/overview.en.md)
- The same in one module: [C# · EF Core](../../../csharp/modules/15-ef-core/overview.en.md)
- The query language: [SQL · SELECT](../../../sql/overview.en.md)
- Pagination and filtering: [recipe](../../../csharp/recipes/pagination-filtering/overview.en.md)
- The same in other tracks: [Python · Databases](../../../python/modules/20-databases/overview.en.md) (SQLAlchemy queries)
