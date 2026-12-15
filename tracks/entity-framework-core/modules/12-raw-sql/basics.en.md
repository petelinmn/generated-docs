---
title: "Raw SQL: basics"
lang: en
track: entity-framework-core
kind: module
doc: basics
slug: 12-raw-sql
part: 2
tags: [ef-core, raw-sql, fromsql, sqlquery, executesql, sql-injection, keyless, views]
versions: "EF Core 11.0, .NET 11"
status: draft
updated: 2026-12-15
---

# Raw SQL: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on [LINQ queries](../03-querying-with-linq/basics.en.md). Code: [Ex02_FromSql.cs](code/Examples/Ex02_FromSql.cs).

## FromSql

```csharp
int min = 7;
var names = context.Products
    .FromSql($"SELECT * FROM Products WHERE Stock >= {min}")
    .OrderBy(p => p.Name).Select(p => p.Name).ToArray();
// ["C# in Depth", "Cards", "Puzzle", "Robot"]
```

An interpolated string is not concatenated: `{min}` becomes the parameter `@p0`. The resulting command (checked):

```sql
SELECT "e"."Name" FROM ( SELECT * FROM Products WHERE Stock >= @p0 ) AS "e" ORDER BY "e"."Name"
```

## Composing with LINQ

The result of `FromSql` is an ordinary `IQueryable`: EF Core wraps your SQL in a subquery and adds the rest:

```sql
SELECT ... FROM ( SELECT * FROM Products ) AS "e" WHERE "e"."Stock" > 0 ORDER BY "e"."Price" COLLATE "EF_DECIMAL"
```

`Include` works too: `FromSql(...).Include(p => p.Category)` — provided the SQL returns all entity columns. If columns are missing (`SELECT Id, Name ...`), materialization fails with `InvalidOperationException` (checked).

Limitations: the SQL must be a `SELECT` query (not a stored procedure when composing), columns must match property names, an an `ORDER BY` inside the subquery is not guaranteed by the documentation — sort in LINQ.

## SQL injection

```csharp
string evil = "x' OR '1'='1";
context.Products.FromSqlRaw("SELECT * FROM Products WHERE Name = '" + evil + "'").Count();  // 6 — everything
context.Products.FromSql($"SELECT * FROM Products WHERE Name = {evil}").Count();              // 0
```

Concatenation gives `6` — the input broke out of the string literal. Interpolation gives `0` — the value went as a parameter. The rule: **values only as parameters**. If you need `FromSqlRaw`, pass parameters explicitly:

```csharp
context.Products.FromSqlRaw("SELECT * FROM Products WHERE CategoryId = @category", new SqliteParameter("@category", 1));
```

## Common mistakes

- ❌ `FromSqlRaw($"...{x}")` — interpolation, but through Raw: it is the same concatenation → ✅ `FromSql($"...")`.
- ❌ `SELECT *` with extra or missing columns → ✅ list the needed ones.
- ❌ Expecting an `ORDER BY` in raw SQL to survive composition → ✅ sort in LINQ.

## Related materials

- [Overview](overview.en.md), [advanced](advanced.en.md), [expert](expert.en.md)
- [C# · EF Core, basics](../../../csharp/modules/15-ef-core/basics.en.md)
- [SQL](../../../sql/overview.en.md)

## Sources

- [SQL Queries](https://learn.microsoft.com/en-us/ef/core/querying/sql-queries)
- [Querying: raw SQL and parameters](https://learn.microsoft.com/en-us/ef/core/querying/sql-queries#passing-parameters)
