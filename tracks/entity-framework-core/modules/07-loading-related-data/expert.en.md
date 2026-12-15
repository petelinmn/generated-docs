---
title: "Loading related data: expert"
lang: en
track: entity-framework-core
kind: module
doc: expert
slug: 07-loading-related-data
part: 2
tags: [ef-core, include, lazy-loading, explicit-loading, split-query, n-plus-one]
versions: "EF Core 11.0, .NET 11"
status: draft
updated: 2026-12-15
---

# Loading related data: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

- **Include in the expression tree.** `Include` adds an `IncludeExpression`/navigation-expansion node to the query tree; translation turns it into a `JOIN` (for a reference and, in a single query, for a collection) or into separate queries with `AsSplitQuery`.
- **The join type.** A required navigation is an `INNER JOIN`, an optional one a `LEFT JOIN`; collections are always `LEFT JOIN` so that a parent without children is not lost.
- **Materialization.** For collections EF Core sorts by the parent keys and builds child rows into lists; hence the extra `ORDER BY` in single queries with collections.
- **Split queries.** Each extra query repeats the conditions of the original and joins the parent; row order is aligned by sorting by key, so without a stable sort mismatches are possible under concurrent changes.
- **The tracker.** For tracked queries related objects attach to parents by fix-up; for `AsNoTracking` with `Include` different paths may yield several instances of one entity (`AsNoTrackingWithIdentityResolution` merges them).
- **Proxies.** `UseLazyLoadingProxies` creates a dynamic subclass of the entity overriding `virtual` navigations; so the class cannot be `sealed`.

## Reference

| API | What it does |
|---|---|
| `Include(x => x.Nav)` | eager loading |
| `ThenInclude(...)` | the next level |
| `Include(x => x.Nav.Where(...))` | a filter; `Where`, `OrderBy`, `Skip`, `Take` are allowed |
| `Include("A.B")` | the string form |
| `AsSplitQuery()` / `AsSingleQuery()` | split / single query |
| `UseQuerySplittingBehavior` | the default mode in the provider |
| `Entry(e).Collection/Reference(...)` | `Load`, `LoadAsync`, `IsLoaded`, `Query` |
| `Navigation(...).AutoInclude()` | always include |
| `IgnoreAutoIncludes()` | turn off for a query |
| `UseLazyLoadingProxies()` | proxies; `virtual` navigations needed |
| `ILazyLoader` | lazy loading without proxies, via the constructor |
| `AsNoTrackingWithIdentityResolution()` | no tracker, but with a shared identity |

## Gotchas

### Gotcha 1. `Include` after a projection is ignored

`Include(...).Select(c => c.Name)` does not load orders: the projection defines the shape of the result. The query runs without an error (checked).

### Gotcha 2. Without proxies nothing loads lazily

The same loop that gives N+1 with proxies sees empty collections without them: `[0]`, one command. The code "works" but the data is wrong.

### Gotcha 3. `AsSplitQuery` gives no consistent snapshot

Between commands the data may change; parent rows without children, or children without a parent, are possible under concurrent writes. You need a transaction with a suitable isolation level (module 10) or a single query.

> ⚠️ Проверить: the behavior under concurrent writes is described from the documentation.

### Gotcha 4. Fix-up "repairs" what you did not load

After a separate query of orders `ada.Orders.Count == 2` although `Include` was not used (checked). It is convenient but makes the result depend on what else is loaded in the context.

### Gotcha 5. Explicit loading on a detached object

`Entry(e).Collection(...).Load()` requires the entity to be tracked by the context: for a `Detached` object the call throws.

> ⚠️ Проверить: the exception for `Detached` is described from the documentation, not run.

## Code review checklist

- [ ] No queries inside loops (N+1): `Include`, a projection or an aggregate.
- [ ] Several collections in one query — the Cartesian explosion is checked; the solution (`AsSplitQuery`) is justified by measurement.
- [ ] Lazy loading is not enabled in web code and serializers.
- [ ] `Include` is not used where a projection is enough.
- [ ] `AutoInclude` is only on light, always-needed navigations.

## Trade-offs and alternatives

| Approach | Pro | Con |
|---|---|---|
| `Include` (single) | one query, a snapshot | duplicated rows |
| `AsSplitQuery` | no row multiplication | several round trips, no snapshot |
| Projection | only needed fields | no entities to change |
| Explicit loading | control | more code |
| Lazy | least code | N+1, depends on the context lifetime |
| Two queries by hand | flexibility | assembling the graph yourself |

## Interview questions

**1. What ways of loading related data does EF Core have?**

<details><summary>Answer</summary>

Eager (`Include`), explicit (`Entry().Load()`), lazy (proxies or `ILazyLoader`), and also a projection into the needed shape.

</details>

**2. What is the N+1 problem and how do you find it?**

<details><summary>Answer</summary>

One query for the list plus a query per element. You find it in the command log (on three customers — 4 commands instead of one) and fix it with `Include`, a projection or an aggregate on the database side.

</details>

**3. (Trick) What does `Include` do after `Select`?**

<details><summary>Answer</summary>

Nothing: the result shape is already set by the projection; `Include` is ignored.

</details>

**4. What is a Cartesian explosion and how do you fight it?**

<details><summary>Answer</summary>

Several collections in one query multiply rows. Cured by `AsSplitQuery` or by splitting into separate queries.

</details>

**5. How is `AsSplitQuery` worse than a single query?**

<details><summary>Answer</summary>

Several round trips and no single snapshot of the data; a stable sort is needed.

</details>

**6. What is needed for lazy loading?**

<details><summary>Answer</summary>

The `Proxies` package, `UseLazyLoadingProxies()`, `virtual` navigations and unsealed classes; or `ILazyLoader` in the entity constructor.

</details>

**7. (Trick) Will related data load if lazy loading is on but the navigations are not `virtual`?**

<details><summary>Answer</summary>

No: a proxy cannot intercept the access. A run without proxies shows empty collections (`[0]`).

</details>

**8. How do you load only part of a collection?**

<details><summary>Answer</summary>

A filtered `Include(c => c.Orders.Where(...))` (`OrderBy`, `Skip`, `Take` are allowed) or `Entry().Collection().Query()`.

</details>

**9. How do you count related records without loading them?**

<details><summary>Answer</summary>

`Entry(e).Collection(...).Query().Count(...)` or a projection `Select(c => c.Orders.Count)`.

</details>

**10. Why `AutoInclude`, and how do you turn it off for one query?**

<details><summary>Answer</summary>

To always include a light navigation; `IgnoreAutoIncludes()` turns it off.

</details>

**11. What does `AsNoTrackingWithIdentityResolution` do?**

<details><summary>Answer</summary>

Runs the query without the tracker but returns one instance per entity rather than duplicates from `Include`.

</details>

## Cheat sheet

```text
Include/ThenInclude      eager, one query (JOIN)
Entry().Load()           explicit, when the decision comes later
Lazy proxies             virtual + Proxies: N+1
AsSplitQuery             a command per collection, no row multiplication
Projection               only needed fields
AutoInclude              always; IgnoreAutoIncludes turns it off
```

## Related materials

- [Overview](overview.en.md), [basics](basics.en.md), [advanced](advanced.en.md)
- [C# · EF Core, expert](../../../csharp/modules/15-ef-core/expert.en.md)
- [SQL — JOINs](../../../sql/overview.en.md)

## Sources

- [Loading Related Data](https://learn.microsoft.com/en-us/ef/core/querying/related-data/)
- [Single vs. Split Queries](https://learn.microsoft.com/en-us/ef/core/querying/single-split-queries)
- [Global query filters and Include](https://learn.microsoft.com/en-us/ef/core/querying/filters)
