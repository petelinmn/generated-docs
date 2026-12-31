---
title: "Loading related data"
lang: en
track: entity-framework-core
kind: module
doc: overview
slug: 07-loading-related-data
part: 2
levels: [1, 2, 3, 4, 5, 6]
tags: [ef-core, include, lazy-loading, explicit-loading, split-query, n-plus-one]
versions: "EF Core 11.0, .NET 11"
status: draft
updated: 2026-12-15
---

# Loading related data

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Navigation properties do not fill themselves: EF Core loads related data only on your command. There are three ways: eager (`Include`), explicit (`Entry().Load()`) and lazy (proxies). The main task is to get the needed data in the fewest queries and avoid the N+1 problem.

## Key ideas

- **`Include` / `ThenInclude`** — eager loading with one query and a `JOIN`.
- **Explicit loading:** `Entry(e).Collection(...).Load()` — when the decision is made after the first query.
- **Lazy loading** needs proxies and `virtual` navigations and easily gives N+1.
- **The N+1 problem:** one query for the list plus a query per element; cured by `Include`, a projection or an aggregate.
- **Cartesian explosion:** several collections in one query multiply rows; `AsSplitQuery` splits the query.
- **Filtered `Include`:** `Include(c => c.Orders.Where(...))`.
- **`AutoInclude`** always includes a navigation, `IgnoreAutoIncludes()` turns it off.

## Minimal example

```csharp
var ada = context.Customers
    .Include(c => c.Orders).ThenInclude(o => o.Lines)
    .Single(c => c.Name == "Ada");   // 1 command, 3 lines in 2 orders
```

## When to use and when not

- ✅ `Include` — when you need whole entities and their relationships.
- ✅ A projection (`Select`) — when only some fields are needed: it is more efficient.
- ❌ Lazy loading in loops and in web requests.
- ❌ `Include` of everything "just in case".

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | `Include`, `ThenInclude`, explicit loading, the command count |
| [2. Advanced](advanced.en.md) | N+1, `AsSplitQuery`, lazy loading, `AutoInclude` |
| [3. Expert](expert.en.md) | how an `Include` query is built, reference, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | a quiz and [exercises](exercises.en.md) |
| [5. Runnable examples](code/) | `code/Examples/` and `code/Solutions/` |
| [6. Tests](code/) | `code/Tests/` — `dotnet test` in the `code/` folder |

## Related materials

- Next: [08 · Change tracking](../08-change-tracking/overview.en.md)
- Previous module: [Migrations](../06-migrations/overview.en.md)
- [SQL — JOINs](../../../sql/overview.en.md)
- [Track glossary](../../glossary.en.md)
- [06 · Loading strategies (SQLAlchemy)](../../../sqlalchemy/modules/06-loading-strategies/overview.en.md)
