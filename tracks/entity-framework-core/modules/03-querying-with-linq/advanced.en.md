---
title: "Querying with LINQ: advanced"
lang: en
track: entity-framework-core
kind: module
doc: advanced
slug: 03-querying-with-linq
part: 1
tags: [ef-core, linq, query-translation, groupby, pagination, client-evaluation]
versions: "EF Core 11.0, .NET 11"
status: draft
updated: 2026-12-15
---

# Querying with LINQ: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md): operators, projections, deferred execution.

## What translates and what does not

A method that exists only in C# cannot be translated by the provider:

```csharp
static bool IsRound(decimal price) => price % 10 == 0;

context.Products.Where(p => IsRound(p.Price)).Select(p => p.Name).ToList();
```

The result: `InvalidOperationException` with the text `The LINQ expression 'DbSet<Product>() .Where(p => IsRound(p.Price))' could not be translated. Either rewrite the query in a form that can be translated, or switch to client evaluation explicitly by inserting a call to 'AsEnumerable', ...`. There are two ways out:

1. **Rewrite with translatable operations** (`p.Price % 10 == 0` would translate on its own).
2. **First narrow in the database, then `AsEnumerable()`** and finish in memory:

```csharp
context.Products
    .Where(p => p.Stock > 0)       // runs in the database
    .AsEnumerable()
    .Where(p => IsRound(p.Price))  // runs in memory, on the rows that remain
    .Select(p => p.Name)
    .ToList();
```

The result: `["Chess"]`. Remember: after `AsEnumerable()` the whole rest runs in memory, so call it as late as possible.

In a top-level `Select` untranslatable code is allowed: EF Core translates what it can and runs the projection on the client. The error occurs only in `Where`, `OrderBy`, `GroupBy` and the like. Code: [Ex04_Translation.cs](code/Examples/Ex04_Translation.cs).

## `Contains`, `Like` and string comparison

| Expression | SQL on SQLite |
|---|---|
| `ids.Contains(p.Id)` for `int[] ids = [1, 3, 5]` | `"p"."Id" IN (@ids1, @ids2, @ids3)` |
| `p.Name.Contains("s")` | `instr("p"."Name", @namePart) > 0` |
| `EF.Functions.Like(p.Name, "C%")` | `"p"."Name" LIKE 'C%'`: the result is `["C# in Depth", "Cards", "Chess"]` |

The translation depends on the provider and the database: `Contains` on a string is `instr` in SQLite (case-sensitive), and in SQL Server it is `LIKE`/`CHARINDEX` with case depending on the column collation. For patterns you need `EF.Functions.Like`.

## Composed queries

Filters that depend on input are assembled step by step: each `Where` adds a condition, and the SQL stays one statement.

```csharp
IQueryable<Product> query = context.Products;
if (!string.IsNullOrEmpty(namePart)) query = query.Where(p => p.Name.Contains(namePart));
if (maxPrice is not null) query = query.Where(p => p.Price <= maxPrice);
if (categoryId is not null) query = query.Where(p => p.CategoryId == categoryId);
return query.OrderBy(p => p.Id);
```

For `("s", 30, null)` EF Core produces:

```text
WHERE instr("p"."Name", @namePart) > 0 AND ef_compare("p"."Price", @maxPrice) <= 0
ORDER BY "p"."Id"
```

and returns `["Chess", "Cards"]` ("Puzzle" has no lowercase `s`). Do not write `if/else` with several full queries — conditions combine without duplication.

## Paging

```csharp
context.Products.OrderBy(p => p.Price).ThenBy(p => p.Id).Skip((page - 1) * size).Take(size)
```

The first page of two products: `["Cards", "Puzzle"]`, the second: `["Robot", "Chess"]`. `ThenBy(p => p.Id)` makes the order **stable**: with equal prices rows could otherwise swap places between queries, and pages would overlap. `Skip` is slow at large offsets (the database skips rows): for long lists use keyset pagination, see the [recipe](../../../csharp/recipes/pagination-filtering/overview.en.md).

## Grouping and aggregates

```csharp
context.Products
    .GroupBy(p => p.Category!.Name)
    .OrderBy(g => g.Key)
    .Select(g => new CategoryStat(g.Key, g.Count(), g.Max(p => p.Price)))
```

```text
SELECT "c"."Name", COUNT(*), ef_max("p"."Price")
FROM "Products" AS "p"
INNER JOIN "Categories" AS "c" ON "p"."CategoryId" = "c"."Id"
GROUP BY "c"."Name"
ORDER BY "c"."Name"
```

The result: `Books 2 / 50`, `Games 2 / 30`, `Toys 2 / 25`. A condition on an aggregate — a `Where` after `GroupBy` — becomes `HAVING`: cities with more than one order — `["Helsinki", "London"]`. An aggregate over related rows (`o.Lines.Sum(l => l.Quantity * l.UnitPrice)`) EF Core translates into a subquery; the order totals are `69, 25, 50, 50, 90`. Code: [Ex05_Grouping.cs](code/Examples/Ex05_Grouping.cs).

## Best practices

- Filter and project before materialisation; `ToList()` at the end.
- For reading, project to a DTO instead of loading entities.
- Every `Skip/Take` with a full ordering.
- Assemble conditions step by step through `IQueryable` instead of copying queries.
- Look at the SQL (`ToQueryString`, `LogTo`) for non-trivial queries.

## Common mistakes

- ❌ Your own method in `Where` → ✅ turn it into EF expressions or narrow the selection and `AsEnumerable()`.
- ❌ `AsEnumerable()` at the beginning → ✅ at the end, after all server conditions.
- ❌ `Count() > 0` instead of `Any()` → ✅ `Any()` stops at the first row.
- ❌ Calculations with `DateTime.Now` inside a query → ✅ compute the value beforehand into a variable; you get a parameter and a reproducible query.

## Comparison with other tracks

- In SQLAlchemy a query is built from `select(...)` objects, not from an expression tree: [Python · Databases](../../../python/modules/20-databases/overview.en.md).

## Related materials

- [Module overview](overview.en.md), [basics](basics.en.md), [expert](expert.en.md)
- [C# · EF Core, advanced theory](../../../csharp/modules/15-ef-core/advanced.en.md)
- [Recipe: pagination and filtering](../../../csharp/recipes/pagination-filtering/overview.en.md)

## Sources

- [Client vs. Server Evaluation](https://learn.microsoft.com/en-us/ef/core/querying/client-eval)
- [Complex Query Operators](https://learn.microsoft.com/en-us/ef/core/querying/complex-query-operators)
- [Pagination](https://learn.microsoft.com/en-us/ef/core/querying/pagination)
- [Single and Split Queries](https://learn.microsoft.com/en-us/ef/core/querying/single-split-queries)
