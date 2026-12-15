---
title: "Performance: expert"
lang: en
track: entity-framework-core
kind: module
doc: expert
slug: 13-performance
part: 3
tags: [ef-core, performance, compiled-queries, query-cache, context-pooling, keyset-paging, no-tracking, query-plan]
versions: "EF Core 11.0, .NET 11"
status: draft
updated: 2026-12-15
---

# Performance: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Code: [Ex04_PoolingPaging.cs](code/Examples/Ex04_PoolingPaging.cs).

## Under the hood

A query goes through a pipeline: expression tree → preprocessing → translation into a SQL tree → SQL text → execution → materialization. The cache stores the translation result, so the "expensive" part runs once per query shape. The pipeline is described in more detail in the module on EF Core internals.

**Context pooling.** Creating a context is cheap but not free: the service provider is configured, services are assembled. The pool keeps ready instances and on `Dispose` returns the context to the pool, resetting its state (the tracker is cleared). Checked: after the return, the second `CreateDbContext` gives the same instance with `0` tracked entities:

```csharp
using ServiceProvider provider = new ServiceCollection()
    .AddPooledDbContextFactory<ShopContext>(o => o.UseSqlite(connection))
    .BuildServiceProvider();
var factory = provider.GetRequiredService<IDbContextFactory<ShopContext>>();
ShopContext first = factory.CreateDbContext();   // 6 entities after ToList
first.Dispose();                                 // returned to the pool, tracker reset
ShopContext second = factory.CreateDbContext();  // same instance, 0 entries
```

The result: `(True, 0)`. So in a pooled context you cannot keep your own state fields: they are not reset after the return (only the EF state is reset).

## Reference

| Technique | Effect | Cost |
|---|---|---|
| `Select` | fewer columns | entity tracking is lost |
| `AsNoTracking` | no tracker entries | no automatic identity resolution |
| `AsNoTrackingWithIdentityResolution` | one entity per key without the tracker | costlier than `AsNoTracking` |
| `EF.CompileQuery` | no cache lookup | static delegates, limits |
| `AddDbContextPool`, `AddPooledDbContextFactory` | contexts are reused | no state in the context |
| `AsSplitQuery` | no Cartesian product | several round trips, possible inconsistency |
| `ExecuteUpdate`, `ExecuteDelete` | bulk changes in one command | the tracker does not know |
| An index on the filter column | a search instead of a scan | slows writes, takes space |

## Paging

`Skip(n).Take(m)` becomes `LIMIT m OFFSET n` — the database still walks the skipped rows, and the cost grows with the page number. The query (checked):

```sql
SELECT "p"."Id", "p"."CategoryId", "p"."Name", "p"."Price", "p"."Stock"
FROM "Products" AS "p"
ORDER BY "p"."Id"
LIMIT @p1 OFFSET @p
```

Keyset paging continues from the last key and uses the index:

```csharp
int lastId = 3;
context.Products.Where(p => p.Id > lastId).OrderBy(p => p.Id).Take(2).ToQueryString();
```

```sql
WHERE "p"."Id" > @lastId
ORDER BY "p"."Id"
LIMIT @p
```

For `lastId = 3` the page is `["Puzzle", "Chess"]`. The downside: you cannot jump to an arbitrary page, and the sort key must be unique (for a composite order add `Id` as the last criterion).

## The query plan and indexes

An index is created in the model: `modelBuilder.Entity<Product>().HasIndex(p => p.Name)`. Checking with the SQLite plan (`EXPLAIN QUERY PLAN`, checked):

```text
WHERE Name = 'x'  →  SEARCH Products USING INDEX IX_Products_Name (Name=?)
WHERE Price = 1   →  SCAN Products
```

`SEARCH` through an index, `SCAN` is a full pass over the table. The plan format depends on the database (`EXPLAIN ANALYZE` in PostgreSQL, the plan in SSMS for SQL Server); look at the plan in the database that will be in production. More in the materials on [SQL](../../../sql/overview.en.md).

## Gotchas

### Gotcha 1. Constants bloat the cache

Three constants — three compilations (checked: `3`), with a variable — `1`. If the value comes from user input and is inserted as a constant in the expression tree, the query cache grows without bound.

### Gotcha 2. State in a pooled context

A context from the pool comes back as the same instance (`(True, 0)`): a field you added survives `Dispose` and can leak between requests. Only the EF Core state is reset.

### Gotcha 3. `Skip` without `OrderBy`

Without an order the pages are undefined. Always sort by a unique key.

### Gotcha 4. `AsNoTracking` and changes

An entity from such a query is not tracked: editing a property does not reach `SaveChanges`.

### Gotcha 5. The pool and scoped dependencies

> ⚠️ Проверить: a pooled context is created once and cannot take scoped services through the constructor; the documentation suggests `IDbContextFactory` and passing state through `OnConfiguring` — the behavior was not reproduced by a run.

## Code review checklist

- [ ] Lists and reports use a projection, not whole entities.
- [ ] Read-only queries have `AsNoTracking`.
- [ ] There are no database calls inside a loop (N+1); the number of commands is checked in the log.
- [ ] Values that change are passed as variables, not as constants in the expression.
- [ ] Paging sorts by a unique key; keyset paging is considered for large tables.
- [ ] Filter and sort columns are covered by an index; the query plan is checked.
- [ ] The optimization is confirmed by a measurement (log, benchmark), not by a guess.

## Trade-offs and alternatives

| Approach | Pro | Con |
|---|---|---|
| Plain LINQ | simple, readable | cache overhead on a hot path |
| `EF.CompileQuery` | minimum overhead | static delegates, no dynamics |
| Context pooling | cheap creation | no state allowed |
| Dapper alongside | maximum speed | a second access path, no tracker |
| A materialized view | fast reports | data lag, maintenance |

## Interview questions

**1. Where do you start optimizing EF Core?**

<details><summary>Answer</summary>

With a measurement: the command log, `ToQueryString`, the query plan, a benchmark. The problem is almost always the number and shape of queries, not the ORM itself.

</details>

**2. How does a projection help performance?**

<details><summary>Answer</summary>

It reads only the needed columns (`Name, Price` instead of five) and creates no tracked entities.

</details>

**3. What does `AsNoTracking` do?**

<details><summary>Answer</summary>

It adds no tracker entries: after reading six products there are `0` against `6` for an ordinary query. Changes to such entities are not saved.

</details>

**4. (Trick) How many times is a query with three constants compiled?**

<details><summary>Answer</summary>

Three times (checked); with a variable — once, because it becomes a parameter.

</details>

**5. Where does the query cache live?**

<details><summary>Answer</summary>

In the service provider shared by contexts with the same configuration, not in the context instance: a second context does not compile the same query again.

</details>

**6. When is `EF.CompileQuery` needed?**

<details><summary>Answer</summary>

On hot paths with very frequent calls of one query of a fixed shape. The gain is confirmed by a benchmark; it is not needed for rare queries.

</details>

**7. What does context pooling do and why is it dangerous?**

<details><summary>Answer</summary>

It returns instances from the pool and resets the EF state (the tracker is cleared, `(True, 0)`). It is dangerous to keep your own state in the context: it is not reset.

</details>

**8. (Trick) Why is `Skip(100000)` slow?**

<details><summary>Answer</summary>

The database still walks the skipped rows (`LIMIT .. OFFSET ..`). Keyset paging (`Id > last`) uses the index and does not depend on the page number.

</details>

**9. How do you check that a query uses an index?**

<details><summary>Answer</summary>

Look at the query plan: in SQLite `SEARCH ... USING INDEX` against `SCAN`; in other databases `EXPLAIN` or the tool's planner.

</details>

**10. Why is `ToList().Where(...)` bad?**

<details><summary>Answer</summary>

The filter runs in memory after the whole table is loaded. Keep the condition in the `IQueryable` so that it goes into SQL.

</details>

**11. How do you avoid N+1?**

<details><summary>Answer</summary>

One query with a subquery in the projection (`1` command against `6`) or `Include`; check the number of commands in the log.

</details>

## Cheat sheet

```text
ToQueryString()        SQL without running
Select(...)            only the needed columns
AsNoTracking()         0 tracker entries
Where(p => p.X > n)    variable → one plan; constant → a plan per value
EF.CompileQuery        a static delegate for a hot path
Id > last + OrderBy Id keyset paging
HasIndex + the plan    SEARCH instead of SCAN
```

## Related materials

- [Advanced level](advanced.en.md), [Raw SQL](../12-raw-sql/expert.en.md), [Change tracking](../08-change-tracking/expert.en.md).
- [SQL](../../../sql/overview.en.md).

## Sources

See the list below.

## Related materials

- [Overview](overview.en.md), [basics](basics.en.md), [advanced](advanced.en.md)
- [C# · EF Core, expert](../../../csharp/modules/15-ef-core/expert.en.md)
- [SQL](../../../sql/overview.en.md)

## Sources

- [Advanced Performance Topics](https://learn.microsoft.com/en-us/ef/core/performance/advanced-performance-topics)
- [Efficient Updating](https://learn.microsoft.com/en-us/ef/core/performance/efficient-updating)
- [Indexes](https://learn.microsoft.com/en-us/ef/core/modeling/indexes)
