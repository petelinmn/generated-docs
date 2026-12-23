---
title: "Performance: basics"
lang: en
track: entity-framework-core
kind: module
doc: basics
slug: 13-performance
part: 2
tags: [ef-core, performance, tosquerystring, projection, asnotracking, round-trips]
versions: "EF Core 11.0, .NET 11 (code verified on EF Core 10.0 and the .NET 10 SDK)"
status: draft
updated: 2026-12-23
---

# Performance: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [03 · LINQ queries](../03-querying-with-linq/basics.en.md), [07 · Loading related data](../07-loading-related-data/basics.en.md), [08 · Change tracking](../08-change-tracking/basics.en.md) · **Time:** ~2 h

## What this module is about

An application with EF Core almost always works correctly first and turns out slow only later. The causes are most often not in EF Core itself but in how many queries were sent, how much data they brought and what the context does with each row. The earlier modules met these causes one by one: projections ([module 03](../03-querying-with-linq/basics.en.md)), `AsNoTracking` ([module 08](../08-change-tracking/basics.en.md)), N+1 ([module 07](../07-loading-related-data/basics.en.md)). This module puts them into an order of actions: first measure, then read less, then go to the database less often.

The module answers these questions:

1. **How to see the SQL and the cost of a query** before optimizing.
2. **How to read only what is needed**: a projection instead of an entity.
3. **When to switch the tracker off.**
4. **How to count database calls** and find the extra ones.
5. **Why filtering must happen in the database**, not in memory.

After the module you can find typical causes of slow queries and remove them without special tools. The next step is [testing](../14-testing/basics.en.md).

## Preparation

The project from [module 01](../01-orm-and-dbcontext/basics.en.md#preparation) and the shop model are needed: [code/Examples/Shop.cs](code/Examples/Shop.cs) (shown in full in [module 03](../03-querying-with-linq/basics.en.md#preparation)). Put `Shop.cs` and `Ex02_Analyze.cs` next to `Program.cs`; tests are in [code/Tests/](code/Tests/) (`dotnet test` in the `code/` folder). Each example gets a fresh database. The examples run on a small test database, so instead of a stopwatch they count commands and columns: these numbers are deterministic and do not depend on the machine.

## The order of optimization

An analogy: a doctor does not treat "just in case" but first makes a diagnosis. Optimization without measurement often speeds up the wrong place and complicates the code. Database queries have only three levers, and they come in the order of return:

```mermaid
flowchart LR
    M["1. Measure:<br/>which SQL, how many commands"] --> A["2. Fewer commands:<br/>remove N+1, aggregates in the database"]
    A --> B["3. Less data:<br/>projection, filter in the database"]
    B --> C["4. Less EF work:<br/>AsNoTracking"]
```

On real databases the first thing to look at is the **number of calls** (each is a network round trip, usually a few milliseconds), then the **volume of data** (extra columns and rows), and only then the overhead of EF Core itself.

## Measure first

The file `Ex02_Analyze.cs`:

```csharp
// Example: looking at the SQL and at what a query costs, without a stopwatch.
// Module: entity-framework-core/13-performance (basics)
// Tests: dotnet test --filter "FullyQualifiedName~Ex02"
using Microsoft.EntityFrameworkCore;

namespace Examples;

public static class Analyze
{
    // ToQueryString shows the SQL without running the query.
    public static string QueryString(ShopDatabase db)
    {
        using ShopContext context = db.CreateContext();
        int min = 10;
        return context.Products.Where(p => p.Stock > min).OrderBy(p => p.Name).Select(p => p.Name).ToQueryString();
    }

    // A projection reads only the needed columns; an entity reads them all.
    public static (string entity, string projection) ColumnsRead(ShopDatabase db)
    {
        using ShopContext context = db.CreateContext();
        static string Select(string sql)
        {
            int from = sql.IndexOf("FROM", StringComparison.Ordinal);
            return sql[sql.IndexOf("SELECT", StringComparison.Ordinal)..from].Replace("SELECT", "").Trim().Replace("\"p\".", "").Replace("\"", "");
        }
        return (Select(context.Products.ToQueryString()), Select(context.Products.Select(p => new { p.Name, p.Price }).ToQueryString()));
    }

    // Tracking costs: tracked queries keep every entity, no-tracking ones keep nothing.
    public static (int tracked, int noTracking) TrackerFootprint(ShopDatabase db)
    {
        using ShopContext a = db.CreateContext();
        _ = a.Products.ToList();
        using ShopContext b = db.CreateContext();
        _ = b.Products.AsNoTracking().ToList();
        return (a.ChangeTracker.Entries().Count(), b.ChangeTracker.Entries().Count());
    }

    // The N+1 pattern shows up as a command count: every extra query is a round trip.
    public static (int perOrderCommands, int singleCommands) RoundTrips(ShopDatabase db)
    {
        int Count(Action<ShopContext> action)
        {
            int n = 0;
            using ShopContext c = db.CreateContext(_ => n++);
            action(c);
            return n;
        }

        int perOrder = Count(c =>
        {
            foreach (Order o in c.Orders.ToList())
            {
                _ = c.OrderLines.Where(l => l.OrderId == o.Id).Sum(l => l.Quantity);
            }
        });
        int single = Count(c => _ = c.Orders.Select(o => o.Lines.Sum(l => l.Quantity)).ToList());
        return (perOrder, single);
    }
}
```

A part of `Program.cs`:

```csharp
using Examples;

static ShopDatabase Fresh() => new();

using (var db = Fresh()) Console.WriteLine(Analyze.QueryString(db));
```

```text
.param set @min 10

SELECT "p"."Name"
FROM "Products" AS "p"
WHERE "p"."Stock" > @min
ORDER BY "p"."Name"
```

`ToQueryString()` shows the SQL without running the query. The variable `min` went as the parameter `@min` (the line `.param set` is an output annotation, not SQL), and `SELECT` has one column because the query ends with the projection `Select(p => p.Name)`. For queries that have already run, look at the command log (`LogTo`, as in `Shop.cs`): it shows the actual commands and timing.

## Read only what is needed

An entity reads all columns of the table. A projection reads only the listed ones:

```csharp
using (var db = Fresh())
{
    var (entity, projection) = Analyze.ColumnsRead(db);
    Console.WriteLine($"Product: {entity}\nSelect(Name, Price): {projection}");
}
```

```text
Product: Id, CategoryId, Name, Price, Stock
Select(Name, Price): Name, Price
```

In a table of five columns the difference is small, but real entities have dozens of columns, and some hold long text or binary data. A list of orders on a screen does not need the body of a letter and its attachments. The rule: for lists and reports use a projection to a DTO or an anonymous type; an entity is needed when you are going to change it.

## AsNoTracking

Every entity from a tracked query gets an entry in the tracker ([module 08](../08-change-tracking/basics.en.md)): this costs memory and time.

```csharp
using (var db = Fresh()) Console.WriteLine(Analyze.TrackerFootprint(db));
```

```text
(6, 0)
```

After reading six products an ordinary query left 6 entries in the tracker, a query with `AsNoTracking()` none. For read-only queries add `AsNoTracking()`; the default mode can be switched for the whole service. On thousands of rows the difference is visible in both speed and memory.

## The number of database calls

Every command is a network round trip to the database, and a loop with a query on each iteration turns one query into dozens or hundreds ([N+1, module 07](../07-loading-related-data/basics.en.md)).

```csharp
using (var db = Fresh()) Console.WriteLine(Analyze.RoundTrips(db));
```

```text
(6, 1)
```

The loop variant (a `foreach` over orders with a lines query for each) sent `6` commands: one query for orders and one for each of the five. The variant `Orders.Select(o => o.Lines.Sum(l => l.Quantity))` sent one: the database did the summing. For 5 orders the difference is unnoticeable, for 5000 orders it is 5001 calls instead of one. The method `RoundTrips` counts commands through the context's log, so the check does not depend on machine speed: this is how extra queries are caught in tests ([module 14](../14-testing/basics.en.md)).

## Move the work to the server

Filtering, sorting, aggregates and `Count` must run in the database, not after `ToList()`. The difference is clearly visible in the number of loaded objects:

```csharp
using var db = Fresh();

using var client = db.CreateContext();
int a = client.Products.ToList().Where(p => p.Stock > 10).Count();
Console.WriteLine($"client filter: loaded {client.ChangeTracker.Entries().Count()} entities, result {a}");

using var server = db.CreateContext();
int b = server.Products.Where(p => p.Stock > 10).Count();
Console.WriteLine($"server filter: {server.ChangeTracker.Entries().Count()} entities, result {b}");
```

```text
client filter: loaded 6 entities, result 2
server filter: 0 entities, result 2
```

The result is the same, the cost is different. `ToList()` pulled the whole table into memory and filtered in C# afterwards (6 loaded objects), while `Where` before `Count` became `SELECT COUNT(*) ... WHERE "p"."Stock" > 10`: the database sent a single number. On a table of a million rows the first variant means a million objects in memory. Likewise `Any()` is faster and cheaper than `Count() > 0`: it is translated into `SELECT EXISTS (...)` and stops at the first row found, while `Count` counts them all.

When only a piece of the result is needed (a list page), `Skip`/`Take` are used, and the limit also goes into SQL (`LIMIT`/`OFFSET` or `OFFSET ... FETCH`). Paging that stays fast as the page number grows is covered in [expert](expert.en.md#paging), query caching in [advanced](advanced.en.md).

## What counts as a slow query

"Slow" depends on load: a 50 ms query that runs once a day is irrelevant, while a 5 ms query called a thousand times a second is critical. So first find out which queries are the most frequent and the heaviest, and tackle those. Useful sources of information: the EF Core command log (`LogTo`, as in `Shop.cs`) with the execution time of every command, the statistics of the DBMS itself (for example, `pg_stat_statements` in PostgreSQL) and application monitoring. Optimize on the results of such measurements on data close to production: on a test database of six rows any query is fast, and the problems of N+1 and extra columns show only at volume.

## When to use

| Symptom | What to check |
|---|---|
| A page loads slower as the number of records grows | N+1: count commands, add `Include` or an aggregate |
| A query pulls lots of data of which little is needed | a `Select` projection |
| Large read-only selections | `AsNoTracking()` |
| `ToList()` at the start of a chain, the filter after it | move `Where`/`Count`/`Any` before `ToList()` |
| A query is slow though the SQL looks reasonable | indexes and the query plan ([expert](expert.en.md)) |
| The same query runs very often | compiled queries ([advanced](advanced.en.md)) |

| Lever | What it saves | The price |
|---|---|---|
| Fewer commands (remove N+1) | network round trips | the query gets more complex |
| Projection | traffic, memory | no entity: it cannot be changed through it |
| `AsNoTracking` | tracker memory and time | changes are not saved |
| Filter in the database | traffic and memory | needs translation to SQL (not everything translates) |
| Index | query time | slows writes, takes space |

The principles are common to any database: [SQL](../../../sql/overview.en.md) explains query plans and indexes in detail, and [PostgreSQL](../../../postgresql/overview.en.md) shows `EXPLAIN` on a live database.

## Try it yourself

<details>
<summary>1. How many commands does <code>RoundTrips</code> send if the database holds 50 orders?</summary>

`51` for the loop variant (1 + 50) and `1` for the aggregate variant. The number of commands grows with the number of orders in the first case and stays constant in the second.

</details>

<details>
<summary>2. What does <code>ToQueryString()</code> show for a query with <code>AsNoTracking()</code>?</summary>

The same SQL: tracking is a setting of in-memory materialization, not part of the query. `AsNoTracking` does not change the command text; it only declines to create tracker entries.

</details>

<details>
<summary>3. Why is <code>products.Where(p =&gt; p.Stock &gt; 10).Count()</code> better than <code>products.ToList().Count(p =&gt; p.Stock &gt; 10)</code>?</summary>

In the first case the database counts the rows and returns one number; in the second all products are loaded into memory and only then is the result counted. The behaviour is the same, the cost is different.

</details>

## Common beginner mistakes

- ❌ Optimize without measuring → ✅ first `ToQueryString()`, the command log and a call counter.
- ❌ `ToList()` at the start of a chain, the filter after → ✅ filters, sorting and aggregates before materialization.
- ❌ A query in a loop → ✅ one query with `Include`, a projection or an aggregate.
- ❌ Load a whole entity for two fields → ✅ a projection.
- ❌ Leave the tracker on in read-only queries → ✅ `AsNoTracking()`.
- ❌ `Count() > 0` to check for existence → ✅ `Any()`.

## Summary

- Optimization starts with measuring: `ToQueryString()`, the command log, a call counter.
- The levers in the order of return: fewer commands, less data, less tracker work.
- A projection reads only the needed columns; `AsNoTracking` removes tracker entries.
- Filters, sorting and aggregates run in the database: `ToList()` at the start of a chain pulls the whole table.
- The number of commands is a deterministic metric that is convenient to check with tests.

**Next:** how to check such code with automated tests and which database to run them on is in [testing](../14-testing/basics.en.md).

## Related materials

- [Module overview](overview.en.md)
- Next level: [advanced](advanced.en.md): the query cache, compiled queries
- Before: [12 · Raw SQL](../12-raw-sql/basics.en.md)
- Next module: [14 · Testing](../14-testing/basics.en.md)
- [C# · EF Core, basics](../../../csharp/modules/15-ef-core/basics.en.md)
- [SQL](../../../sql/overview.en.md)

## Sources

- [Efficient Querying](https://learn.microsoft.com/en-us/ef/core/performance/efficient-querying)
- [Tracking vs. No-Tracking Queries](https://learn.microsoft.com/en-us/ef/core/querying/tracking)
- [Performance Diagnosis](https://learn.microsoft.com/en-us/ef/core/performance/performance-diagnosis)
