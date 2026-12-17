---
title: "03 · Product search"
lang: en
track: entity-framework-core
kind: code-review
doc: task
slug: 03-product-search
part: 3
tags: [code-review]
versions: ".NET 11, EF Core 11, SQLite, xUnit v3"
status: draft
updated: 2026-12-16
---


# 03 · Product search 🔴

🌐 [Русский](03-product-search.ru.md) · **English**

**[All tasks](overview.en.md)**

## PR context

A name search for a storefront; the `term` string comes from the user. Requirements:

- Products whose name **contains** `term`, case-insensitively; the `%` and `_` characters in the query are ordinary characters.
- Order: by name, then by number; pages are numbered from zero.
- The page size is 1 to 100 (more is capped at 100, less than 1 is an error).
- The data is only read.

## Code

`ProductSearch.cs`:

```csharp
using Microsoft.EntityFrameworkCore;

namespace Review.ProductSearch;

public sealed class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
}

public sealed class StoreDb(DbContextOptions<StoreDb> options) : DbContext(options)
{
    public DbSet<Product> Products => Set<Product>();
}

public static class Search
{
    public static async Task<List<Product>> Find(StoreDb db, string term, int page, int pageSize)
    {
        var sql = "SELECT * FROM Products WHERE Name LIKE '%" + term + "%'";
        return await db.Products
            .FromSqlRaw(sql)
            .Skip(page * pageSize)
            .Take(pageSize)
            .ToListAsync();
    }
}
```

## How to work through it

Write your comments the way you would leave them in the PR: the line, what will happen, how serious it is, how to fix it. Only then open the walkthrough.

## Walkthrough

<details><summary>How many problems there are</summary>

**5 problems:** 1 blocker, 3 important and 1 minor. There is also one place that looks suspicious but is correct.

</details>

<details><summary>Problem 1</summary>

**Line 20 · blocker · SQL injection**

The user's string is pasted into the query text. The value `zzz' OR 1=1 OR Name LIKE '` turns the condition into "always true" and returns the whole catalog; with `UNION` other tables can be read. Values are passed as parameters: `FromSqlInterpolated`, or better plain LINQ (`EF.Functions.Like`). `FromSqlRaw` with string concatenation is not acceptable.

**PR comment:** "Blocker: SQL injection, use parameters"

</details>

<details><summary>Problem 2</summary>

**Line 20 · important · `%` and `_` are not escaped**

Even with parameters the user's wildcard characters stay wildcards: searching for "%" returns everything. Escape `\`, `%` and `_` and pass the escape character as the third argument of `EF.Functions.Like`.

**PR comment:** "Escape the wildcard characters"

</details>

<details><summary>Problem 3</summary>

**Line 23 · important · pages without `ORDER BY`**

Without `ORDER BY` the row order is undefined: pages may overlap or skip products. The requirement says name, then number; the second key makes the order fully determined for equal names.

**PR comment:** "`OrderBy(...).ThenBy(...)` is needed"

</details>

<details><summary>Problem 4</summary>

**Line 24 · important · the page size is unbounded**

A client asks for `pageSize=1000000` and gets the whole catalog: load and memory. Cap it from above and check the lower bound. The page number is checked too: a negative one gives a wrong offset.

**PR comment:** "Cap `pageSize` and check the bounds"

</details>

<details><summary>Problem 5</summary>

**Line 25 · minor · entities are tracked needlessly**

The result is only displayed, so change tracking wastes memory. Add `AsNoTracking()`.

**PR comment:** "nit: `AsNoTracking()`"

</details>

<details><summary>Traps: what is fine here</summary>

**Line 18.** The method takes the context as a parameter instead of creating its own: the caller controls it (lifetime, transaction) and a test plugs in an in-memory database. That is right.

</details>

<details><summary>Comments that do not count</summary>

`LIKE '%…%'` with a leading `%` cannot use an ordinary index, and on a big table a full-text search is needed.

</details>

<details><summary>Fixed code and tests</summary>

The tests show the problems on the original code and check the fixes: [code/Fixed/ProductSearch.cs](code/Fixed/ProductSearch.cs), [code/Tests/ProductSearchTests.cs](code/Tests/ProductSearchTests.cs).

```bash
cd tracks/entity-framework-core/code-review/code
dotnet test --filter "FullyQualifiedName~ProductSearchTests"
```

</details>

<details><summary>Related materials</summary>

- [Raw SQL](../modules/12-raw-sql/overview.en.md)
- [Querying with LINQ](../modules/03-querying-with-linq/overview.en.md)
- [Performance](../modules/13-performance/overview.en.md)

</details>

<details><summary>Sources</summary>

- [SQL queries](https://learn.microsoft.com/en-us/ef/core/querying/sql-queries)
- [EF.Functions.Like](https://learn.microsoft.com/en-us/dotnet/api/microsoft.entityframeworkcore.dbfunctionsextensions.like)
- [Pagination](https://learn.microsoft.com/en-us/ef/core/querying/pagination)

</details>
