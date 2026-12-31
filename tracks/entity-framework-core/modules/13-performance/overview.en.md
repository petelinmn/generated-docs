---
title: "Performance"
lang: en
track: entity-framework-core
kind: module
doc: overview
slug: 13-performance
part: 3
levels: [1, 2, 3, 4, 5, 6]
tags: [ef-core, performance, compiled-queries, query-cache, context-pooling, keyset-paging, no-tracking, query-plan]
versions: "EF Core 11.0, .NET 11"
status: draft
updated: 2026-12-15
---

# Performance

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

EF Core performance is almost always decided not by the ORM itself but by the number and shape of queries: how many commands went to the database, how many columns and rows came back, how many entities are tracked. First measure (`ToQueryString`, the command log, the query plan), then fix: projections, `AsNoTracking`, keyset paging, compiled queries, context pooling.

## Key ideas

- **Measure first:** `ToQueryString()`, the command log, the query plan — not guesses.
- **Less data:** a `Select` projection reads only the needed columns.
- **`AsNoTracking`:** read-only queries add no tracker entries.
- **Fewer round trips:** N+1 is replaced by a single query with a subquery or `Include`.
- **Keyset paging** (`Id > last`) does not get more expensive with the page number, unlike `Skip`.
- **The query cache:** a variable becomes a parameter and is compiled once; different constants are different queries.
- **`EF.CompileQuery` and context pooling** remove overhead on hot paths.

## Minimal example

```csharp
int min = 10;
string sql = context.Products
    .Where(p => p.Stock > min).OrderBy(p => p.Name)
    .Select(p => p.Name)          // only one column is read
    .ToQueryString();             // the SQL, without running it
```

## When to use and when not

- ✅ Hot paths with thousands of calls per second: compiled queries, the pool.
- ✅ Lists and reports: projections, `AsNoTracking`, keyset paging.
- ❌ Optimizing without measurements: a micro-gain is not worth the complexity.
- ❌ Replacing a database index with EF tuning: a slow plan is not fixed by code.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | `ToQueryString`, projections, `AsNoTracking`, the number of round trips |
| [2. Advanced](advanced.en.md) | the query cache, `EF.CompileQuery`, constants versus parameters |
| [3. Expert](expert.en.md) | context pooling, keyset paging, the query plan and indexes, gotchas, interview questions, a code review checklist |
| [4. Self-check](quiz.en.md) | a quiz and [exercises](exercises.en.md) |
| [5. Runnable examples](code/) | `code/Examples/` and `code/Solutions/` |
| [6. Tests](code/) | `code/Tests/` — `dotnet test` in the `code/` folder |

## Related materials

- Next: [14 · Testing EF Core code](../14-testing/overview.en.md)
- Previous module: [Raw SQL](../12-raw-sql/overview.en.md)
- [SQL](../../../sql/overview.en.md)
- [Track glossary](../../glossary.en.md)
- [13 · Performance and pooling (SQLAlchemy)](../../../sqlalchemy/modules/13-performance-and-pooling/overview.en.md)
