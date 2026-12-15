---
title: "Raw SQL"
lang: en
track: entity-framework-core
kind: module
doc: overview
slug: 12-raw-sql
part: 2
levels: [1, 2, 3, 4, 5, 6]
tags: [ef-core, raw-sql, fromsql, sqlquery, executesql, sql-injection, keyless, views]
versions: "EF Core 11.0, .NET 11"
status: draft
updated: 2026-12-15
---

# Raw SQL

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

LINQ covers most queries, but not all: complex reports, database-specific functions, stored procedures. For these there are `FromSql` (entities), `SqlQuery<T>` (scalars and DTOs) and `ExecuteSql` (commands). The main rule — parameters instead of concatenation: the interpolated string `FromSql($"...{x}")` is safe, `FromSqlRaw("..." + x)` is not.

## Key ideas

- **`FromSql`** returns entities and composes with LINQ: `Where`, `OrderBy`, `Include`.
- **Interpolation means parameters:** values in `{...}` become `@p0` parameters.
- **`FromSqlRaw` + concatenation is SQL injection.**
- **`Database.SqlQuery<T>`** — scalars (the `Value` column) and DTOs with no entity.
- **`ExecuteSql`** — `INSERT`/`UPDATE`/`DELETE`/DDL; returns the row count, does not touch the tracker.
- **Views:** a keyless entity `HasNoKey().ToView(...)`.
- **Database functions:** `[DbFunction]`, `EF.Functions` — function calls right in LINQ.

## Minimal example

```csharp
int min = 7;
var names = context.Products
    .FromSql($"SELECT * FROM Products WHERE Stock >= {min}")   // parameter @p0
    .OrderBy(p => p.Name)                                      // composed on top
    .Select(p => p.Name).ToArray();
```

## When to use and when not

- ✅ Reports with window functions, CTEs, database-specific features.
- ✅ Stored procedures and views that already exist in the database.
- ❌ Anything LINQ can express: raw SQL ties the code to the database.
- ❌ Concatenating strings from user input.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | `FromSql`, parameters, composing with LINQ, injection |
| [2. Advanced](advanced.en.md) | `SqlQuery<T>`, `ExecuteSql`, an identifier whitelist |
| [3. Expert](expert.en.md) | views, database functions, gotchas (decimals on SQLite), interview questions, a code review checklist |
| [4. Self-check](quiz.en.md) | a quiz and [exercises](exercises.en.md) |
| [5. Runnable examples](code/) | `code/Examples/` and `code/Solutions/` |
| [6. Tests](code/) | `code/Tests/` — `dotnet test` in the `code/` folder |

## Related materials

- Next: [13 · Performance](../13-performance/overview.en.md)
- Previous module: [Advanced modeling](../11-advanced-modeling/overview.en.md)
- [SQL](../../../sql/overview.en.md)
- [Track glossary](../../glossary.en.md)
