---
title: "Internals: expert"
lang: en
track: entity-framework-core
kind: module
doc: expert
slug: 15-internals
part: 3
tags: [ef-core, internals, expression-trees, iqueryable, model, detect-changes, snapshot, query-pipeline]
versions: "EF Core 11.0, .NET 11"
status: draft
updated: 2026-12-15
---

# Internals: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Code: [Ex04_ChangeDetection.cs](code/Examples/Ex04_ChangeDetection.cs).

## Under the hood

**The query pipeline.** A LINQ tree goes through stages: preprocessing, translation into a relational tree, SQL building, building the materializer. The result is cached (see [performance](../13-performance/advanced.en.md)); when the command runs, EF Core reads rows and creates objects.

> ⚠️ Проверить: the names of the pipeline stages and classes (`QueryTranslationPreprocessor`, `QueryableMethodTranslatingExpressionVisitor`, `ShapedQueryCompilingExpressionVisitor`, `QueryTranslationPostprocessor`) are given from the documentation and sources, not checked by a run. From outside only this is confirmed: the command goes out on enumeration and the read event fires once.

**Snapshots and change detection.** When an entity is loaded, the tracker keeps a snapshot of its values. `DetectChanges` compares current values with the snapshot and sets states. It is called automatically from `SaveChanges`, `Entry`, `Local`, `Add` and others. Checked with `AutoDetectChangesEnabled` off:

```csharp
c.ChangeTracker.AutoDetectChangesEnabled = false;
Product robot = c.Products.Single(p => p.Name == "Robot");
robot.Price = 99m;
c.Entry(robot).State;               // Unchanged — nobody compared yet
c.ChangeTracker.DetectChanges();
c.Entry(robot).State;               // Modified
```

The result is `(Unchanged, Modified)`. On large graphs `DetectChanges` is expensive — a known source of slowdown in bulk inserts; the fix is to turn off auto-detection and call it by hand, or to use notification entities.

**Original and current values.** The original comes from the snapshot, the current one from the object: after `robot.Price = 99m` `OriginalValues` gives `25`, `CurrentValues` gives `99`.

**Identity resolution.** A query by key that hits an already tracked row returns the same instance (checked: `ReferenceEquals` is `True`).

**Interceptors.** A command interceptor sees the execution stages: for an ordinary query the event `ReaderExecuting` and then `ReaderExecuted` (checked: `["ReaderExecuting", "ReaderExecuted"]`).

## Reference

| What | Where to look |
|---|---|
| Model metadata | `context.Model`, `FindEntityType`, `GetProperties` |
| Tracker state | `ChangeTracker.DebugView.ShortView` / `LongView` |
| The SQL of a query | `ToQueryString()`, the command log |
| Original values | `Entry(e).OriginalValues` |
| Change detection | `DetectChanges()`, `AutoDetectChangesEnabled` |
| Execution events | `DbCommandInterceptor`, `LogTo` |
| Internal services | `IInfrastructure<IServiceProvider>` |

## Deferred execution

Building a query sends no commands: for a `Where(...).OrderBy(...)` query the command counter after building is `0`, after `ToList()` it is `1` (checked: `(0, 1)`). The catch: a query kept in a variable and enumerated twice goes to the database twice.

## Gotchas

### Gotcha 1. `Func` instead of `Expression`

A delegate filter loads the whole table: `(6, 4)` — six entities loaded, four returned. The parameter type of a method must be `Expression<Func<...>>` if the method works with `IQueryable`.

### Gotcha 2. The state is not updated without `DetectChanges`

With auto-detection off an edit is not visible to the tracker: `Unchanged` until the explicit call. Even `SaveChanges` calls `DetectChanges`, but only if you did not turn it off in your code and forget to turn it back.

### Gotcha 3. The model is shared

You cannot refer to instance fields in `OnModelCreating`: the model is built once for the type. The cache will not tell apart an attempt to get it with different values.

### Gotcha 4. A method call inside `Where`

A method of your code does not translate (`could not be translated`, checked). The error shows only when the query runs — cover such queries with tests on a relational database (see [testing](../14-testing/expert.en.md)).

### Gotcha 5. Double enumeration

Each enumeration of an `IQueryable` is a new query to the database. Materialize once (`ToList()`) if you need the result several times.

## Code review checklist

- [ ] Parameters of filtering methods are `Expression<Func<...>>`, not `Func<...>`, if the method works with `IQueryable`.
- [ ] Queries have no calls to your own methods that do not translate to SQL.
- [ ] A query is not enumerated several times; the result is materialized once.
- [ ] Dynamic predicates are built with a whitelist check of the property name.
- [ ] `OnModelCreating` has no instance data; a tenant and the like go through filters or parameters.
- [ ] `AutoDetectChangesEnabled` is turned off only knowingly, with an explicit `DetectChanges`.
- [ ] There are no uses of `Microsoft.EntityFrameworkCore.Internal` or service replacement without a strong reason.

## Trade-offs and alternatives

| Approach | Pro | Con |
|---|---|---|
| `Expression` in `IQueryable` | the query goes to SQL | limited by translation |
| Moving to memory (`AsEnumerable`) | any C# code | the whole selection in memory |
| Dynamic trees | flexible filters | harder to read and test |
| Turning off auto-detection | faster on large graphs | the risk of missing changes |
| Replacing services | deep customization | tied to the internals of a version |

## Interview questions

**1. How does `Func<T,bool>` differ from `Expression<Func<T,bool>>`?**

<details><summary>Answer</summary>

`Func` is compiled code; `Expression` is a tree that can be read. EF Core translates the tree to SQL, so `IQueryable` accepts `Expression`.

</details>

**2. (Trick) What happens if you pass a `Func` to `Where` on an `IQueryable`?**

<details><summary>Answer</summary>

`Enumerable.Where` runs: the whole table is loaded and filtered in memory (checked: 6 loaded, 4 returned), with no error.

</details>

**3. When does EF Core send a query to the database?**

<details><summary>Answer</summary>

On enumeration (`ToList`, `foreach`, `Count`, `First`). Building an `IQueryable` sends no commands: `(0, 1)`.

</details>

**4. Why does a query with a call to your method fail?**

<details><summary>Answer</summary>

The method cannot be turned into SQL; `InvalidOperationException: ... could not be translated`. The fix is a translatable expression or `AsEnumerable()` after filtering on the server.

</details>

**5. How does EF Core know an entity changed?**

<details><summary>Answer</summary>

It compares current values with the snapshot at `DetectChanges` (called from `SaveChanges`, `Entry` and others).

</details>

**6. (Trick) Why is the state `Unchanged` after editing a property?**

<details><summary>Answer</summary>

Auto-detection is off and `DetectChanges` has not been called yet: `(Unchanged, Modified)` after the explicit call.

</details>

**7. How many times is the model built?**

<details><summary>Answer</summary>

Once per context type (given the configuration), the result is shared by all instances: `ReferenceEquals` gives `True`.

</details>

**8. Can you use a context instance field in `OnModelCreating`?**

<details><summary>Answer</summary>

You cannot rely on it: the model is cached and shared. For instance data use query filter parameters.

</details>

**9. What is identity resolution?**

<details><summary>Answer</summary>

One row by key is one instance per context: a repeated query returns the already tracked object.

</details>

**10. How do you see the SQL without running the query?**

<details><summary>Answer</summary>

`ToQueryString()`; for queries that already ran — the command log or an interceptor.

</details>

**11. Where are the internal EF Core services?**

<details><summary>Answer</summary>

In their own service provider, reachable through `IInfrastructure<IServiceProvider>`; it is cached by configuration.

</details>

## Cheat sheet

```text
Expression<Func<..>>   data: translated to SQL
Func<..>               code: runs in memory (the whole table)
IQueryable             accumulates a tree; SQL on enumeration
context.Model          metadata: tables, keys, relationships
DetectChanges          comparison with the snapshot
ChangeTracker.DebugView tracker state
The model is shared    one object per context type
```

## Related materials

- [Advanced level](advanced.en.md), [Change tracking](../08-change-tracking/expert.en.md), [Performance](../13-performance/expert.en.md).
- [LINQ in C#](../../../csharp/modules/07-linq/overview.en.md).

## Sources

See the list below.

## Related materials

- [Overview](overview.en.md), [basics](basics.en.md), [advanced](advanced.en.md)
- [C# · EF Core, expert](../../../csharp/modules/15-ef-core/expert.en.md)
- [LINQ in C#](../../../csharp/modules/07-linq/overview.en.md)

## Sources

- [How Queries Work](https://learn.microsoft.com/en-us/ef/core/querying/how-query-works)
- [Change Detection and Notifications](https://learn.microsoft.com/en-us/ef/core/change-tracking/change-detection)
- [Interceptors](https://learn.microsoft.com/en-us/ef/core/logging-events-diagnostics/interceptors)
