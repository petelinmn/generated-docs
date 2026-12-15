---
title: "Raw SQL: advanced"
lang: en
track: entity-framework-core
kind: module
doc: advanced
slug: 12-raw-sql
part: 2
tags: [ef-core, raw-sql, fromsql, sqlquery, executesql, sql-injection, keyless, views]
versions: "EF Core 11.0, .NET 11"
status: draft
updated: 2026-12-15
---

# Raw SQL: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Code: [Ex03_SqlQuery.cs](code/Examples/Ex03_SqlQuery.cs).

## SqlQuery: scalars and DTOs

```csharp
context.Database.SqlQuery<int>($"SELECT Stock AS Value FROM Products ORDER BY Id").ToArray();   // [10, 0, 7, 30, 5, 100]
```

A scalar result is read from the column named `Value`. For objects you introduce a type that is not an entity:

```csharp
public record CategoryTotal(string Category, decimal Total);
context.Database.SqlQuery<CategoryTotal>($"""
    SELECT c.Name AS Category, SUM(p.Price * p.Stock) AS Total
    FROM Products p JOIN Categories c ON c.Id = p.CategoryId GROUP BY c.Name ORDER BY c.Name
    """).ToArray();
// Books 450, Games 650, Toys 535
```

The type needs no key and no model registration; columns are matched by name. The result composes with LINQ: `Where`, `OrderBy`, `Select`.

## ExecuteSql

```csharp
int rows = context.Database.ExecuteSql($"UPDATE Products SET Price = Price + 1 WHERE CategoryId = {id}");
```

It returns the number of affected rows (`2` for a category of two products). **The tracker does not know about it**: the loaded `robot.Price` stays `25` while the database has `26` — like with `ExecuteUpdate` ([saving data](../04-saving-data/advanced.en.md)). For DDL and service commands `ExecuteSql` is the standard way.

## Identifiers cannot be parameterized

A column or table name, unlike a value, cannot be passed as a parameter. If it comes from outside — check it against a whitelist:

```csharp
string[] allowed = ["Name", "Stock"];
if (!allowed.Contains(column)) throw new ArgumentException("column is not allowed");
context.Products.FromSqlRaw($"SELECT * FROM Products ORDER BY {column}").AsEnumerable().First();
```

Checked values (`Stock`) pass, `"Price; DROP TABLE Products"` gives `ArgumentException`. Sorting here is done by the raw SQL, so the result is taken through `AsEnumerable()`: with composition (`First()` → `LIMIT`) the order from the subquery is not guaranteed by the documentation.

## Stored procedures

`FromSql($"EXEC dbo.GetOrders {id}")` returns entities (SQL Server), but you cannot compose LINQ over a procedure: add `.AsEnumerable()` before filters. SQLite has no stored procedures, so they were not run in the examples.

> ⚠️ Проверить: the syntax of calling stored procedures is described from the documentation, not run on SQLite.

## Best practices

- LINQ by default; raw SQL is a deliberate exception.
- Values are parameters; identifiers are a whitelist.
- Raw SQL in one place (a repository, a query class) and with a test.
- DTOs for reports instead of an "entity for a report".

## Common mistakes

- ❌ `SqlQuery<int>` without `AS Value` → ✅ the column must be named `Value`.
- ❌ Reading an object after `ExecuteSql` without `Reload` → ✅ the tracker is stale.
- ❌ Substituting a column name from a user request → ✅ a whitelist.

## Related materials

- [Overview](overview.en.md), [basics](basics.en.md), [expert](expert.en.md)
- [C# · EF Core, advanced](../../../csharp/modules/15-ef-core/advanced.en.md)
- [SQL](../../../sql/overview.en.md)

## Sources

- [SQL Queries](https://learn.microsoft.com/en-us/ef/core/querying/sql-queries)
- [Executing SQL: ExecuteSql](https://learn.microsoft.com/en-us/ef/core/saving/execute-insert-update-delete)
