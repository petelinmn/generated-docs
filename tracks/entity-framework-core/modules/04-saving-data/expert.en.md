---
title: "Saving data: expert"
lang: en
track: entity-framework-core
kind: module
doc: expert
slug: 04-saving-data
part: 1
tags: [ef-core, savechanges, detectchanges, batching, interview]
versions: "EF Core 11.0, .NET 11"
status: draft
updated: 2026-12-15
---

# Saving data: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

```mermaid
flowchart LR
    A["SaveChanges()"] --> B["DetectChanges<br/>comparison with a snapshot"]
    B --> C["Collecting commands<br/>INSERT/UPDATE/DELETE"]
    C --> D["Sorting by dependencies<br/>parents before children"]
    D --> E["Transaction<br/>command batches"]
    E --> F["Reading generated values<br/>RETURNING"]
    F --> G["AcceptAllChanges<br/>states → Unchanged"]
```

- **DetectChanges.** The tracker keeps a snapshot of the original values and compares the current ones with it before saving. The same happens on `Entry(e)`, so a changed property shows as `Modified` at once (checked); with `AutoDetectChangesEnabled = false` the state stays `Unchanged` until an explicit `DetectChanges()`.
- **Command order.** EF Core sorts operations topologically: a parent is inserted before its children, children are deleted before the parent. The order of `Add` calls does not matter.
- **Transaction.** If there is no outer one, `SaveChanges` opens its own and commits it after all commands; an error means rollback.
- **Generated values.** Keys and default values are read back: SQLite and PostgreSQL use `RETURNING`, SQL Server `OUTPUT`.
- **`AcceptAllChanges`.** After success `Added`/`Modified` become `Unchanged`, `Deleted` disappear from the tracker. On an error the states do not change.

## Reference

| What | Detail |
|---|---|
| `SaveChanges()` | the number of affected rows; `DbUpdateException` on a database error |
| `SaveChangesAsync(ct)` | the same without blocking a thread |
| `SaveChanges(bool acceptAllChangesOnSuccess)` | `false` — do not accept changes (rare, for external transactions) |
| `Entry(e).State` | `Detached/Unchanged/Added/Modified/Deleted` |
| `Entry(e).Property(x).IsModified` | mark a single column |
| `Entry(e).Reload()` | re-read values from the database |
| `ChangeTracker.Clear()` | forget all tracked objects |
| `ChangeTracker.TrackGraph` | a state rule for every graph node |
| `ChangeTracker.AutoDetectChangesEnabled` | automatic `DetectChanges` |
| `ExecuteUpdate`, `ExecuteDelete` | bulk commands bypassing the tracker |
| `EnableDetailedErrors`, `EnableSensitiveDataLogging` | details of write errors |
| `MaxBatchSize` (in `UseSqlServer(o => o.MaxBatchSize(n))`) | batch size, depends on the provider |

## Gotchas

### Gotcha 1. `Entry(...).State` runs `DetectChanges` by itself

```csharp
product.Price = 27m;
context.Entry(product).State   // Modified, without SaveChanges or DetectChanges
```

Result of a run: `Modified`. If you need the state to stay `Unchanged`, turn `AutoDetectChangesEnabled` off: then it changes only after an explicit `DetectChanges()`.

### Gotcha 2. `Update` overwrites all columns

`Update(new Product { Id = 3, Name = "Robot", Price = 26m, ... })` gives `UPDATE ... SET "CategoryId", "Name", "Price", "Stock"`. Everything that did not come from the client gets zeroed.

### Gotcha 3. After `ExecuteUpdate` the tracker is stale

Result: `tracked = 25`, `100` in the database until `Reload` is called. `SaveChanges` on such an object may overwrite the fresh value with the old one if you changed another field: only changed ones are updated, but the snapshot is the old one.

### Gotcha 4. A failed save leaves entities `Added`

After `DbUpdateException` `good` stayed `Added`, and the database has 6 products (everything was rolled back). A repeated `SaveChanges` without fixing the cause fails again.

### Gotcha 5. SQLite does not batch

Ten inserts are ten commands. Conclusions about the number of queries made on SQLite are wrong for SQL Server: there they are combined into batches.

### Gotcha 6. Deleting by a stub with extra data

`Remove(new Product { Id = 6, Name = "stub" })` is one command `DELETE ... WHERE "Id" = @p0`. The other fields of the stub are ignored unless concurrency is configured: with a concurrency token the stub must carry its value.

## Code review checklist

- [ ] One `SaveChanges` per unit of work, not a call in a loop.
- [ ] Objects from outside use a DTO + loading or `Attach` with `IsModified`, not a blind `Update`.
- [ ] Bulk changes go through `ExecuteUpdate`/`ExecuteDelete`, not loading thousands of rows.
- [ ] `DbUpdateException` is handled, and after it the context is not used "as is".
- [ ] After `ExecuteUpdate` loaded objects are not used without `Reload`.

## Trade-offs and alternatives

| Approach | Pro | Con |
|---|---|---|
| Tracker + `SaveChanges` | graphs, a transaction, portability | loading and memory |
| `ExecuteUpdate`/`ExecuteDelete` | speed, one command | bypasses the tracker, interceptors and the `SaveChanges` transaction |
| Raw SQL (`ExecuteSql`) | full control | no typing |
| Bulk libraries / `COPY` | millions of rows | an external dependency, depends on the database |

## Interview questions

**1. What does `SaveChanges()` do step by step?**

<details><summary>Answer</summary>

Calls `DetectChanges`, collects commands, sorts them by dependencies, runs them in a transaction in batches, reads generated values and accepts the changes (states → `Unchanged`).

</details>

**2. What does `SaveChanges()` return and when does it send nothing?**

<details><summary>Answer</summary>

The number of affected rows. If there are no changes — `0` and no commands (checked: `(0, 0)`).

</details>

**3. How does `Update` differ from `Attach` + `IsModified`?**

<details><summary>Answer</summary>

`Update` marks all columns as changed; `Attach` + `IsModified` only the chosen ones. The first overwrites everything that did not arrive.

</details>

**4. What happens on `Add` of a parent with new children?**

<details><summary>Answer</summary>

The whole graph becomes `Added`, `SaveChanges` inserts the parent, then the children, and sets the foreign keys (checked: 3 rows for an order with two lines).

</details>

**5. What is the risk of `ExecuteUpdate` for already loaded objects?**

<details><summary>Answer</summary>

The tracker is not updated: the object keeps the old value (`25` vs `100` in the database) until `Reload` is called or a new context is created.

</details>

**6. (Trick) What does `Entry(e).State` show after changing a property without `SaveChanges`?**

<details><summary>Answer</summary>

`Modified`: `Entry` calls `DetectChanges` itself. To get `Unchanged` you must turn `AutoDetectChangesEnabled` off.

</details>

**7. Is `SaveChanges` atomic?**

<details><summary>Answer</summary>

Yes, it runs in one transaction: on an error everything is rolled back (checked: 6 products after the failure), and the entities stay in their previous states (`Added`).

</details>

**8. How do you delete a row without loading it?**

<details><summary>Answer</summary>

`Remove` on a stub object with the key, or `ExecuteDelete`. Both forms send one `DELETE` without a `SELECT`.

</details>

**9. How does EF Core order commands?**

<details><summary>Answer</summary>

Topologically, by foreign keys: parents are inserted before children, children are deleted before parents. The order of `Add` in code does not matter.

</details>

**10. (Trick) Why may the number of commands on SQLite differ from SQL Server?**

<details><summary>Answer</summary>

SQLite does not batch: ten inserts are ten commands. SQL Server combines them into batches (up to `MaxBatchSize`), so there are fewer commands.

</details>

**11. What does `ChangeTracker.Clear()` do and when is it needed?**

<details><summary>Answer</summary>

It forgets all tracked objects without touching the database. Used after a save error or before reusing a long-lived context.

</details>

## Cheat sheet

```text
Add/Update/Remove     change the state, the database is not touched
SaveChanges           DetectChanges → commands → transaction → keys back
Update                all columns; Attach + IsModified — chosen ones
ExecuteUpdate/Delete  immediate, bypass the tracker
Error                 everything rolls back, entities stay Added
SQLite                no batching
```

## Related materials

- [Module overview](overview.en.md), [basics](basics.en.md), [advanced](advanced.en.md)
- [C# · EF Core, expert theory](../../../csharp/modules/15-ef-core/expert.en.md)

## Sources

- [Saving Data](https://learn.microsoft.com/en-us/ef/core/saving/)
- [Change Detection and Notifications](https://learn.microsoft.com/en-us/ef/core/change-tracking/change-detection)
- [Efficient Updating](https://learn.microsoft.com/en-us/ef/core/performance/efficient-updating)
