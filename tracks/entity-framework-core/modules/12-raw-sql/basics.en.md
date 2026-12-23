---
title: "Raw SQL: basics"
lang: en
track: entity-framework-core
kind: module
doc: basics
slug: 12-raw-sql
part: 2
tags: [ef-core, raw-sql, fromsql, sqlquery, executesql, sql-injection]
versions: "EF Core 11.0, .NET 11 (code verified on EF Core 10.0 and the .NET 10 SDK)"
status: draft
updated: 2026-12-23
---

# Raw SQL: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [03 · LINQ queries](../03-querying-with-linq/basics.en.md), [10 · Transactions](../10-transactions/basics.en.md) · **Time:** ~2 h

## What this module is about

LINQ from [module 03](../03-querying-with-linq/basics.en.md) covers most queries, but not all. Sometimes a window function, an optimizer hint, a database function call or a ready-made reporting query is needed that is easier to write in SQL than to express in LINQ. EF Core lets you send your own SQL and still get objects, not rows. This module shows how to do it safely.

The module answers these questions:

1. **How to run your own `SELECT`** and get entities (`FromSql`).
2. **How to get scalars and arbitrary objects** (`SqlQuery`) and **run a command** (`ExecuteSql`).
3. **How to combine raw SQL with LINQ.**
4. **What SQL injection is** and how EF Core protects against it.

After the module you can write raw SQL where LINQ is not enough without opening a security hole. The next step is [performance](../13-performance/basics.en.md).

## Preparation

The project from [module 01](../01-orm-and-dbcontext/basics.en.md#preparation) and the shop model are needed: [code/Examples/Shop.cs](code/Examples/Shop.cs) (shown in full in [module 03](../03-querying-with-linq/basics.en.md#preparation)). Put `Shop.cs`, `Ex02_FromSql.cs` and `Ex03_SqlQuery.cs` next to `Program.cs`; tests are in [code/Tests/](code/Tests/) (`dotnet test` in the `code/` folder). The test data has 6 products with stocks of 10, 0, 7, 30, 5 and 100. Each example gets a fresh database.

## When LINQ is not enough

An analogy: a translator. LINQ is the translation of your queries into SQL that EF Core does for you. The translation is usually accurate, but the translator has a limited vocabulary: database-specific functions, complex reports, queries over views and stored procedures are unknown to it. Then you can write the phrase in the database's language yourself. The price: SQL is tied to a particular DBMS, and safety and correctness are the author's responsibility.

```mermaid
flowchart LR
    L["LINQ"] -- "translated by EF Core" --> SQL["SQL"]
    R["Your SQL:<br/>FromSql / SqlQuery / ExecuteSql"] --> SQL
    SQL --> DB[("Database")]
    DB --> O["Entities, DTOs, scalars, row count"]
```

| Method | What it returns | What for |
|---|---|---|
| `FromSql` | `IQueryable<T>` of entities | your own `SELECT`, the result is tracked entities |
| `Database.SqlQuery<T>` | `IQueryable<T>` of any types | scalars and DTOs, not necessarily entities |
| `Database.ExecuteSql` | number of affected rows | `UPDATE`, `DELETE`, `INSERT`, a procedure call |

## FromSql

The file `Ex02_FromSql.cs`:

```csharp
// Example: FromSql, parameters, composition and SQL injection.
// Module: entity-framework-core/12-raw-sql (basics)
// Tests: dotnet test --filter "FullyQualifiedName~Ex02"
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace Examples;

public static class FromSqlExamples
{
    static string OneLine(string message) => string.Join(' ', message.Split('\n').Skip(1).Select(l => l.Trim()));

    // An interpolated string becomes a parameter, not a part of the SQL text.
    public static (string[] names, string sql) Interpolated(ShopDatabase db)
    {
        var log = new List<string>();
        using ShopContext context = db.CreateContext(log.Add);
        int min = 7;
        string[] names = context.Products.FromSql($"SELECT * FROM Products WHERE Stock >= {min}").OrderBy(p => p.Name).Select(p => p.Name).ToArray();
        return (names, OneLine(log.Single()));
    }

    // Gotcha: SQLite stores decimal as TEXT; in raw SQL the comparison is textual ('5' >= '30'), unlike in LINQ.
    public static (string[] rawSql, string[] linq) DecimalComparesAsText(ShopDatabase db)
    {
        using ShopContext context = db.CreateContext();
        decimal min = 30m;
        string[] raw = context.Products.FromSql($"SELECT * FROM Products WHERE Price >= {min}").OrderBy(p => p.Name).Select(p => p.Name).ToArray();
        string[] linq = context.Products.Where(p => p.Price >= min).OrderBy(p => p.Name).Select(p => p.Name).ToArray();
        return (raw, linq);
    }

    // The result of FromSql is composable: LINQ wraps it as a subquery.
    public static string Composed(ShopDatabase db)
    {
        var log = new List<string>();
        using ShopContext context = db.CreateContext(log.Add);
        _ = context.Products.FromSql($"SELECT * FROM Products").Where(p => p.Stock > 0).OrderBy(p => p.Price).ToList();
        return OneLine(log.Single());
    }

    // Include works on top of FromSql when the SQL returns all entity columns.
    public static int WithInclude(ShopDatabase db)
    {
        using ShopContext context = db.CreateContext();
        return context.Products.FromSql($"SELECT * FROM Products").Include(p => p.Category).Count(p => p.Category!.Name == "Toys");
    }

    // Concatenation is injectable: the quote breaks out of the literal and the filter is gone.
    public static (int injected, int parameterized) Injection(ShopDatabase db)
    {
        using ShopContext context = db.CreateContext();
        string evil = "x' OR '1'='1";
#pragma warning disable EF1002
        int injected = context.Products.FromSqlRaw("SELECT * FROM Products WHERE Name = '" + evil + "'").Count();
#pragma warning restore EF1002
        int safe = context.Products.FromSql($"SELECT * FROM Products WHERE Name = {evil}").Count();
        return (injected, safe);
    }

    // FromSqlRaw with explicit parameters is the safe non-interpolated form.
    public static string[] RawWithParameter(ShopDatabase db)
    {
        using ShopContext context = db.CreateContext();
        return context.Products
            .FromSqlRaw("SELECT * FROM Products WHERE CategoryId = @category", new SqliteParameter("@category", 1))
            .OrderBy(p => p.Name).Select(p => p.Name).ToArray();
    }

    // A query that skips a column the entity needs fails at materialization.
    public static string MissingColumn(ShopDatabase db)
    {
        using ShopContext context = db.CreateContext();
        try
        {
            _ = context.Products.FromSql($"SELECT Id, Name FROM Products").ToList();
            return "ok";
        }
        catch (Exception e)
        {
            return e.GetType().Name;
        }
    }
}
```

A part of `Program.cs`:

```csharp
using Examples;

static ShopDatabase Fresh() => new();

using (var db = Fresh())
{
    var (names, sql) = FromSqlExamples.Interpolated(db);
    Console.WriteLine($"[{string.Join(", ", names)}]\n{sql}");
}
```

```text
[C# in Depth, Cards, Puzzle, Robot]
Executed DbCommand (1ms) [Parameters=[p0='?' (DbType = Int32)], CommandType='Text', CommandTimeout='30'] SELECT "e"."Name" FROM ( SELECT * FROM Products WHERE Stock >= @p0 ) AS "e" ORDER BY "e"."Name"
```

Walk-through. An **interpolated string** `$"... {min}"` is passed to the method, but EF Core does not glue it into text: `FromSql` takes a special type (`FormattableString`), sees the value `min` separately and turns it into the parameter `@p0`. The second output line is the command sent: `Stock >= @p0`, the value goes as a parameter. This is why the `$` form in `FromSql` is safe. The result is four products with a stock of at least 7.

## Composing with LINQ

The result of `FromSql` is an ordinary `IQueryable`. EF Core wraps your SQL into a subquery and adds the rest:

```csharp
using (var db = Fresh()) Console.WriteLine(FromSqlExamples.Composed(db));
using (var db = Fresh()) Console.WriteLine(FromSqlExamples.WithInclude(db));
```

```text
Executed DbCommand (1ms) [Parameters=[], CommandType='Text', CommandTimeout='30'] SELECT "e"."Id", "e"."CategoryId", "e"."Name", "e"."Price", "e"."Stock" FROM ( SELECT * FROM Products ) AS "e" WHERE "e"."Stock" > 0 ORDER BY "e"."Price" COLLATE EF_DECIMAL
2
```

Your `SELECT * FROM Products` became a subquery, and `Where` and `OrderBy` from LINQ were applied on top. `WithInclude` returned `2`: `Include(p => p.Category)` works over `FromSql` (the database has two products of the category Toys), provided the SQL returns **all columns** of the entity. If columns are missing, materialization fails:

```csharp
using (var db = Fresh()) Console.WriteLine(FromSqlExamples.MissingColumn(db));
```

```text
InvalidOperationException
```

`SELECT Id, Name FROM Products` has no `Price`, `Stock` or `CategoryId`, and EF Core cannot fill the object. Limits of composition: raw SQL must be a `SELECT` query (a stored procedure call cannot be composed), column names must match properties, and `ORDER BY` inside a subquery is not guaranteed by the documentation, so sorting is done in LINQ.

## A type trap: decimal in SQLite

Raw SQL follows the rules of the database itself, not those of LINQ. SQLite has no `decimal` type: prices are stored as `TEXT`, and in raw SQL the comparison is made as strings.

```csharp
using (var db = Fresh())
{
    var (raw, linq) = FromSqlExamples.DecimalComparesAsText(db);
    Console.WriteLine($"raw [{string.Join(", ", raw)}] linq [{string.Join(", ", linq)}]");
}
```

```text
raw [C# in Depth, Cards, Chess, EF Core in Action] linq [C# in Depth, Chess, EF Core in Action]
```

In the query `Price >= 30` raw SQL included `Cards` (price `5`): as a string `'5'` is greater than `'30'`. The LINQ version correctly did not include it: EF Core translates number comparison for SQLite its own way (like `COLLATE EF_DECIMAL` in `ORDER BY` above). This is a SQLite feature; in SQL Server and PostgreSQL `decimal` is a real type. The general conclusion: when moving to raw SQL, check the type semantics on your own DBMS.

## Scalars, DTOs and commands

`FromSql` returns entities. For the rest there is `context.Database`: `SqlQuery<T>` returns values of any types (scalars and DTOs), `ExecuteSql` returns the number of affected rows. The file `Ex03_SqlQuery.cs`:

```csharp
// Example: SqlQuery for scalars and DTOs, ExecuteSql for commands.
// Module: entity-framework-core/12-raw-sql (advanced)
// Tests: dotnet test --filter "FullyQualifiedName~Ex03"
using Microsoft.EntityFrameworkCore;

namespace Examples;

// A DTO that is not an entity: columns are matched by name.
public record CategoryTotal(string Category, decimal Total);

public static class SqlQueryExamples
{
    // Scalars must be returned in a column named Value.
    public static int[] Scalars(ShopDatabase db)
    {
        using ShopContext context = db.CreateContext();
        return context.Database.SqlQuery<int>($"SELECT Stock AS Value FROM Products ORDER BY Id").ToArray();
    }

    public static CategoryTotal[] Dto(ShopDatabase db)
    {
        using ShopContext context = db.CreateContext();
        return context.Database.SqlQuery<CategoryTotal>($"""
            SELECT c.Name AS Category, SUM(p.Price * p.Stock) AS Total
            FROM Products p JOIN Categories c ON c.Id = p.CategoryId
            GROUP BY c.Name ORDER BY c.Name
            """).ToArray();
    }

    // The DTO query is composable as well.
    public static string[] DtoComposed(ShopDatabase db)
    {
        using ShopContext context = db.CreateContext();
        return context.Database.SqlQuery<CategoryTotal>($"SELECT c.Name AS Category, 1.0 AS Total FROM Categories c")
            .Where(t => t.Category != "Toys").OrderBy(t => t.Category).Select(t => t.Category).ToArray();
    }

    // ExecuteSql sends a command and returns the number of affected rows; the tracker knows nothing about it.
    public static (int rows, decimal tracked, decimal inDatabase) ExecuteSqlVsTracker(ShopDatabase db)
    {
        using ShopContext context = db.CreateContext();
        Product robot = context.Products.Single(p => p.Name == "Robot");
        int rows = context.Database.ExecuteSql($"UPDATE Products SET Price = Price + 1 WHERE CategoryId = {robot.CategoryId}");
        decimal inDb = context.Database.SqlQuery<decimal>($"SELECT Price AS Value FROM Products WHERE Id = {robot.Id}").Single();
        return (rows, robot.Price, inDb);
    }

    // Dynamic identifiers cannot be parameters: validate against a whitelist.
    public static string SafeOrder(ShopDatabase db, string column)
    {
        string[] allowed = ["Name", "Stock"];
        if (!allowed.Contains(column))
        {
            throw new ArgumentException("column is not allowed", nameof(column));
        }

        using ShopContext context = db.CreateContext();
#pragma warning disable EF1002
        return context.Products.FromSqlRaw($"SELECT * FROM Products ORDER BY {column}").AsEnumerable().First().Name;
#pragma warning restore EF1002
    }
}
```

```csharp
using (var db = Fresh()) Console.WriteLine(string.Join(",", SqlQueryExamples.Scalars(db)));
using (var db = Fresh()) Console.WriteLine(string.Join(" | ", SqlQueryExamples.Dto(db)));
using (var db = Fresh()) Console.WriteLine(SqlQueryExamples.ExecuteSqlVsTracker(db));
```

```text
10,0,7,30,5,100
CategoryTotal { Category = Books, Total = 450.0 } | CategoryTotal { Category = Games, Total = 650.0 } | CategoryTotal { Category = Toys, Total = 535.0 }
(2, 25.0, 26.0)
```

Walk-through:

- `10,0,7,30,5,100` are the stocks of the six products. For scalars the column must be named `Value` (`SELECT Stock AS Value`).
- The line with `CategoryTotal` is a DTO: an arbitrary class, not an entity. Result columns are matched with properties by name. This is convenient for reports over several tables.
- `(2, 25.0, 26.0)`: `ExecuteSql` affected 2 rows (two toys). But the object `robot` loaded before the command holds the price `25.0`, while the database has `26.0`. The tracker knows nothing about raw SQL: the data in memory is stale ([module 08](../08-change-tracking/basics.en.md)). If fresh data is needed after the command, it is re-read (`Reload`).

## SQL injection

This is the main risk of raw SQL. **SQL injection** is the insertion of foreign SQL through user input: if a value is glued into the query text, the input can "break" a string literal and change the meaning of the command.

```csharp
using (var db = Fresh()) Console.WriteLine(FromSqlExamples.Injection(db));
```

```text
(6, 0)
```

The input `x' OR '1'='1`, concatenated in `FromSqlRaw("... WHERE Name = '" + evil + "'")`, turned the condition into "always true" and returned **all 6 rows**. Interpolation in `FromSql($"... {evil}")` sent the value as a parameter and returned `0` rows: there is no product with that name. The rule: **values only as parameters**. When `FromSqlRaw` is needed, pass parameters explicitly:

```csharp
using (var db = Fresh()) Console.WriteLine(string.Join(", ", FromSqlExamples.RawWithParameter(db)));
```

```text
C# in Depth, EF Core in Action
```

The parameter `@category` with `SqliteParameter` is the safe form without interpolation. A dangerous trap: `FromSqlRaw($"...{x}")` looks like interpolation, but `$` glues the string before the call. The compiler warns with the analyzer `EF1002`; do not suppress the warning without making sure the value is not from input. Column and table names cannot be passed as parameters; they are checked against a whitelist, as in `SafeOrder` above ([advanced](advanced.en.md)).

## When to use

| Scenario | What to take |
|---|---|
| The query is expressible in LINQ | LINQ (portability, compiler checks) |
| Window functions, `CTE`, DBMS specifics | `FromSql` / `SqlQuery` |
| A report over several tables into a DTO | `SqlQuery<T>` or a LINQ projection |
| A bulk change by condition | `ExecuteUpdate`/`ExecuteDelete`; more complex: `ExecuteSql` |
| Calling a stored procedure | `FromSql("EXEC ...")` / `ExecuteSql` (not composable) |
| Maximum speed and full control of SQL | Dapper next to EF Core |

| Criterion | LINQ | `FromSql` / `SqlQuery` | Dapper |
|---|---|---|---|
| Portability between DBMSs | yes | no | no |
| Compile-time checks | yes | no (a string) | no |
| Change tracking | yes | only `FromSql` with entities | no |
| Safe by default | yes | with `FromSql` interpolation | parameters by hand |
| SQL features | limited by translation | any | any |

More on queries is in the [SQL](../../../sql/overview.en.md) track, on SQL injection in the [application security](../../../application-security/overview.en.md) track.

## Try it yourself

<details>
<summary>1. What does <code>Injection</code> return if <code>FromSqlRaw</code> in the first line is replaced by <code>FromSql</code> with interpolation?</summary>

`(0, 0)`: the value goes as a parameter, so a search for the name `x' OR '1'='1` finds nothing. The danger is created by concatenation.

</details>

<details>
<summary>2. Why does <code>SqlQuery&lt;int&gt;("SELECT Stock FROM Products")</code> not work?</summary>

For scalars EF Core expects a column named `Value`: `SELECT Stock AS Value ...` is needed. For DTOs, columns are matched to class properties by name.

</details>

<details>
<summary>3. Is the <code>ExecuteSql</code> change saved if <code>SaveChanges()</code> is then called with no changes in the tracker?</summary>

The change is already in the database: `ExecuteSql` runs at once as a separate command, and `SaveChanges` is not needed for it. But without an explicit transaction the command cannot be rolled back together with `SaveChanges` ([module 10](../10-transactions/basics.en.md)).

</details>

## Common beginner mistakes

- ❌ `FromSqlRaw($"... {x}")` or concatenating values → ✅ `FromSql($"... {x}")` or explicit parameters.
- ❌ `SELECT *` in `FromSql` with extra or missing columns → ✅ list all columns of the entity.
- ❌ Expect `ORDER BY` in raw SQL to survive composition → ✅ sort in LINQ.
- ❌ Pass a column or table name as a parameter → ✅ a whitelist of allowed names.
- ❌ Assume the tracker sees the result of `ExecuteSql` → ✅ re-read the data or open a new context.
- ❌ Use raw SQL where LINQ is enough → ✅ it ties the code to a DBMS and bypasses compiler checks.

## Summary

- Raw SQL is available through `FromSql` (entities), `SqlQuery<T>` (scalars and DTOs) and `ExecuteSql` (commands).
- An interpolated string in `FromSql` becomes parameters; values must not be glued into the text.
- The result of `FromSql` composes with LINQ as a subquery but must return all columns of the entity.
- Raw SQL follows the rules of the DBMS, and `ExecuteSql` is invisible to the tracker.
- Column and table names are checked with a whitelist, not with parameters.

**Next:** once queries work, the question of speed arises: [performance](../13-performance/basics.en.md).

## Related materials

- [Module overview](overview.en.md)
- Next level: [advanced](advanced.en.md): `SqlQuery`, `ExecuteSql`, identifiers, stored procedures
- Before: [11 · Advanced modeling](../11-advanced-modeling/basics.en.md)
- Next module: [13 · Performance](../13-performance/basics.en.md)
- [C# · EF Core, basics](../../../csharp/modules/15-ef-core/basics.en.md)
- [SQL](../../../sql/overview.en.md)

## Sources

- [SQL Queries](https://learn.microsoft.com/en-us/ef/core/querying/sql-queries)
- [Querying: raw SQL and parameters](https://learn.microsoft.com/en-us/ef/core/querying/sql-queries#passing-parameters)
