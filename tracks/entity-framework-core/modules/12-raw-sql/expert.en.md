---
title: "Raw SQL: expert"
lang: en
track: entity-framework-core
kind: module
doc: expert
slug: 12-raw-sql
part: 2
tags: [ef-core, raw-sql, fromsql, sqlquery, executesql, sql-injection, keyless, views]
versions: "EF Core 11.0, .NET 11"
status: draft
updated: 2026-12-15
---

# Raw SQL: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Code: [Ex04_ViewsFunctions.cs](code/Examples/Ex04_ViewsFunctions.cs).

## Under the hood

- **A subquery.** Raw SQL is wrapped in a subquery `( ... ) AS "e"`, over which EF Core builds the rest of the query — hence the limitations: no `ORDER BY` without `TOP`/`OFFSET` on SQL Server, one statement, column names.
- **Parameters.** `FromSql` with interpolation builds a `FormattableString` and passes values as `DbParameter`s (`@p0`); `FromSqlRaw` takes a ready string and parameters that you create yourself.
- **Tracking.** The result of `FromSql` over entities is tracked like an ordinary query; `SqlQuery<T>` never.
- **A keyless entity.** `HasNoKey()` removes the key: objects are not tracked, and cannot be added or changed (`Add` → `InvalidOperationException`, checked). `ToView("Name")` binds it to a view; EF Core does not create the view on `EnsureCreated`, a migration creates it or you do (`CREATE VIEW` through `ExecuteSql`).
- **Database functions.** `[DbFunction("length")]` on a static method says the call must be translated into SQL: `Where(p => ReportContext.Length(p.Name) == 1)` runs in the database. The method body cannot be called.
- **`EF.Functions`.** A set of ready provider functions (`Like`, date functions and others): `EF.Functions.Like(c.Name, "T%")` → `LIKE 'T%'`.

## Reference

| API | What it does |
|---|---|
| `DbSet.FromSql($"...")` / `FromSqlInterpolated` | entities, interpolation → parameters |
| `DbSet.FromSqlRaw(sql, params)` | entities, a string and parameters by hand |
| `Database.SqlQuery<T>($"...")` / `SqlQueryRaw` | scalars and DTOs, composes with LINQ |
| `Database.ExecuteSql($"...")` / `ExecuteSqlRaw` | a command; the row count |
| `HasNoKey()`, `ToView`, `ToSqlQuery` | keyless entities, views, a query as a source |
| `[DbFunction]`, `HasDbFunction` | mapping a method to a database function |
| `EF.Functions.*` | provider functions |
| `AsEnumerable()` | stop translation, continue in memory |

## Gotchas

### Gotcha 1. Decimals on SQLite in raw SQL

SQLite stores `decimal` as text. Raw SQL compares text: `Price >= 30` returned `["C# in Depth", "Cards", "Chess", "EF Core in Action"]` — `Cards` with price 5 got into the list (`'5' >= '30'`), while LINQ (`p.Price >= min`) returned the correct three products (`ef_compare`). This is a SQLite provider feature; on SQL Server and PostgreSQL numbers compare as numbers. Comparing in LINQ or using integer columns saves you.

### Gotcha 2. A sort inside raw SQL

The order from a subquery is not guaranteed under further composition. Besides, sorting `decimal` in raw SQL on SQLite is textual: `ORDER BY Price` put `Puzzle` first (`'12' < '5'`), not the cheapest `Cards` (checked). Sort in LINQ or take the result through `AsEnumerable()`.

> ⚠️ Проверить: that the subquery order is lost on composition is described from the documentation; only the textual sort of `decimal` was confirmed by a run.

### Gotcha 3. `FromSqlRaw` with interpolation

`FromSqlRaw($"... {x}")` turns the interpolation into an ordinary string before the call — an injection (checked: `6` instead of `0`). The analyzer reports `EF1002`.

### Gotcha 4. Extra and missing columns

A missing entity column is an `InvalidOperationException` on materialization (checked); extra ones are ignored.

### Gotcha 5. The tracker after `ExecuteSql`

Objects in memory are not updated: `(2, 25, 26)` — two rows, `25` in memory, `26` in the database.

### Gotcha 6. Views must be created by you

`EnsureCreated` and tests on SQLite do not create the view: a keyless entity fails on the missing table. Create the view in a migration or in test setup.

## Code review checklist

- [ ] Values are passed as parameters (`FromSql($"...")`, explicit `DbParameter`s), with no concatenation and no `FromSqlRaw($"...")` anywhere.
- [ ] Dynamic identifiers (columns, tables) are checked against a whitelist.
- [ ] The raw SQL cannot be expressed with LINQ; the reason is written in a comment.
- [ ] The column list in `SELECT` is explicit and matches the entity or DTO.
- [ ] Sorting and paging are done in LINQ over the raw SQL, not inside it.
- [ ] After `ExecuteSql` there is no use of stale tracked objects.
- [ ] The raw SQL has a test on the target database (the behavior of numbers and text depends on the provider).

## Trade-offs and alternatives

| Approach | Pro | Con |
|---|---|---|
| LINQ | portable, type-safe | not everything is expressible |
| `FromSql` | the full power of SQL, entities | tied to the database |
| `SqlQuery<T>` | a DTO without an entity | no tracking and no `Include` |
| A view + a keyless entity | complex reports read like tables | the view lives in the database |
| Dapper alongside | speed, simplicity | a second data access path, no tracker |
| A stored procedure | logic closer to data | harder versioning and testing |

## Interview questions

**1. How does `FromSql` differ from `FromSqlRaw`?**

<details><summary>Answer</summary>

`FromSql` takes a `FormattableString` and turns interpolated values into parameters; `FromSqlRaw` is a ready string plus parameters by hand, so it is vulnerable with concatenation.

</details>

**2. (Trick) Is `FromSqlRaw($"... {x}")` safe?**

<details><summary>Answer</summary>

No: the interpolation happens before the call, the value ends up in the SQL text (checked: the injection returned all 6 rows).

</details>

**3. How do you get a scalar and an object without an entity?**

<details><summary>Answer</summary>

`Database.SqlQuery<int>` with a column `Value`, `SqlQuery<Dto>` — columns by name; the result composes with LINQ.

</details>

**4. What does `ExecuteSql` return and does it touch the tracker?**

<details><summary>Answer</summary>

The number of affected rows; the tracker is not updated (checked: `25` in memory, `26` in the database).

</details>

**5. How do you safely substitute a column name?**

<details><summary>Answer</summary>

Check it against a whitelist; an identifier cannot be passed as a parameter.

</details>

**6. What is a keyless entity?**

<details><summary>Answer</summary>

A type without a key (`HasNoKey`), for reading from a view or a query; not tracked, `Add` is not allowed (checked).

</details>

**7. (Trick) Why does `FromSql` with `ORDER BY` on a `decimal` on SQLite put `Puzzle` before `Cards`?**

<details><summary>Answer</summary>

The sort is textual: `'12' < '5'` (checked). Besides, the subquery order is not guaranteed under composition; sort in LINQ.

</details>

**8. How do you call a database function from LINQ?**

<details><summary>Answer</summary>

`[DbFunction]` on a static method or `EF.Functions`: the call is translated to SQL (checked: `length`, `LIKE`).

</details>

**9. (Trick) Why did `Price >= 30` in raw SQL on SQLite return a product for 5?**

<details><summary>Answer</summary>

SQLite stores `decimal` as text, `'5' >= '30'` is true; LINQ uses special comparison functions.

</details>

**10. Can you use `Include` with `FromSql`?**

<details><summary>Answer</summary>

Yes, if the SQL returns all entity columns (checked).

</details>

**11. When is raw SQL appropriate?**

<details><summary>Answer</summary>

Complex reports, database-specific features, ready procedures and views; if LINQ copes — stay on it.

</details>

## Cheat sheet

```text
FromSql($"...")          entities, interpolation → parameters
FromSqlRaw + a string    only with explicit parameters; concatenation = injection
SqlQuery<T>              scalars (Value) and DTOs
ExecuteSql               a command; the tracker does not know
Identifiers              a whitelist
decimal on SQLite        compared as text in raw SQL
```

## Related materials

- [Overview](overview.en.md), [basics](basics.en.md), [advanced](advanced.en.md)
- [C# · EF Core, expert](../../../csharp/modules/15-ef-core/expert.en.md)
- [SQL](../../../sql/overview.en.md)

## Sources

- [SQL Queries](https://learn.microsoft.com/en-us/ef/core/querying/sql-queries)
- [Keyless Entity Types](https://learn.microsoft.com/en-us/ef/core/modeling/keyless-entity-types)
- [User-defined function mapping](https://learn.microsoft.com/en-us/ef/core/querying/user-defined-function-mapping)
