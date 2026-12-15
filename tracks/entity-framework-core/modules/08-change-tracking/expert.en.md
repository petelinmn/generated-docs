---
title: "Change tracking: expert"
lang: en
track: entity-framework-core
kind: module
doc: expert
slug: 08-change-tracking
part: 2
tags: [ef-core, change-tracking, detectchanges, asnotracking, identity-resolution]
versions: "EF Core 11.0, .NET 11"
status: draft
updated: 2026-12-15
---

# Change tracking: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Code: [Ex05_Performance.cs](code/Examples/Ex05_Performance.cs).

## Under the hood

- **Snapshots.** By default when it starts tracking an entity EF Core copies the original values of all properties (snapshot change tracking). `DetectChanges` walks all tracked entities and compares current values with the snapshots — the cost is linear in the number of objects and properties.
- **When `DetectChanges` runs.** Automatically on `SaveChanges`, `Entry(...)`, `Local`, `Entries()` and other tracker accesses. `ChangeTracker.AutoDetectChangesEnabled = false` turns the automatics off: a change stays invisible (`Unchanged`) until an explicit `DetectChanges()` (checked).
- **References and keys.** `DetectChanges` also performs fix-up of navigations and foreign keys.
- **Change-tracking proxies.** An alternative to snapshots — `UseChangeTrackingProxies` (proxies report changes themselves, properties are `virtual`) or `INotifyPropertyChanged` with `ChangeTrackingStrategy.ChangedNotifications`: then `DetectChanges` is not needed.
- **Identity.** The tracker keeps a "type + key → entry" map; so two instances with one key in one context are impossible: an attempt to `Attach` the second throws.
- **Memory.** An entry and a snapshot are extra objects per entity; a long-lived context holds everything loaded (9 entries after repeated queries of the same 6 products and 3 customers — no duplicates, but no release either).

## Reference

| API | What it does |
|---|---|
| `ChangeTracker.Entries()` / `Entries<T>()` | all entries |
| `ChangeTracker.HasChanges()` | whether there are changes (runs `DetectChanges`) |
| `ChangeTracker.DetectChanges()` | explicit change detection |
| `ChangeTracker.AutoDetectChangesEnabled` | automatic `DetectChanges` |
| `ChangeTracker.Clear()` | forget everything |
| `ChangeTracker.QueryTrackingBehavior` | the default query mode |
| `ChangeTracker.DebugView.ShortView / LongView` | a text dump of the state |
| `ChangeTracker.Tracked`, `StateChanged` | events |
| `Entry(e).State`, `.Property`, `.Properties`, `.Reference`, `.Collection` | an entity entry |
| `Entry(e).OriginalValues`, `CurrentValues`, `GetDatabaseValues()` | value sets |
| `Entry(e).Reload()` | re-read |
| `AsNoTracking`, `AsTracking`, `AsNoTrackingWithIdentityResolution` | query modes |
| `Local` (of a `DbSet`) | tracked objects as a collection |

## Gotchas

### Gotcha 1. `HasChanges()` and `Entries()` are expensive

They run `DetectChanges`: in a loop over thousands of entities the cost is quadratic. Turn the automatics off for the duration of a bulk operation and call `DetectChanges()` once.

### Gotcha 2. With auto-detect off changes "vanish"

`ManualDetect`: `Unchanged` until `DetectChanges()` is called, then `Modified`. With the automatics off `SaveChanges` may also not see edits — call `DetectChanges()` yourself.

> ⚠️ Проверить: the behavior of `SaveChanges` with `AutoDetectChangesEnabled` off is described from the documentation; only `Entry().State` was confirmed by a run.

### Gotcha 3. A query does not refresh tracked objects

A repeated query returns the old object with your values (`99`), not the data from the database. You need `Reload` or `AsNoTracking`.

### Gotcha 4. Two instances with one key

`Attach` of a second object with an already tracked key throws `InvalidOperationException`. For disconnected objects use `SetValues` on the already tracked one or `Clear()` before attaching.

> ⚠️ Проверить: the exception on `Attach` is described from the documentation and was not run.

### Gotcha 5. `AsNoTracking` + `Include` without identity resolution

Five orders gave five customer instances instead of three; comparing customers by reference breaks.

### Gotcha 6. `StateChanged` does not fire on loading

On loading by a query `Tracked` arrives, and `StateChanged` only on later transitions (`Unchanged->Modified`).

## Code review checklist

- [ ] Read-only queries use `AsNoTracking` (with `...WithIdentityResolution` if shared instances are needed).
- [ ] The context is short-lived: no singleton context and no accumulation of entities.
- [ ] Incoming DTOs are applied through `SetValues` on a loaded entity, not by replacing the object.
- [ ] No changing of objects from `AsNoTracking` expecting them to be saved.
- [ ] In bulk operations auto-detection is turned off deliberately and `DetectChanges()` is called explicitly.

## Trade-offs and alternatives

| Approach | Pro | Con |
|---|---|---|
| Snapshots (default) | work with any POCO | `DetectChanges` is linear |
| Change-tracking proxies | no scanning | `virtual` properties, proxy types |
| `INotifyPropertyChanged` | no scanning, clean classes | manual implementation |
| `AsNoTracking` | fast and light | changes are not saved |
| Dapper / `ExecuteUpdate` | bypasses the tracker | no graph and events |

## Interview questions

**1. What is `ChangeTracker` and what is it for?**

<details><summary>Answer</summary>

It keeps tracked entities, their states and value snapshots; `SaveChanges` builds commands from it, and it provides identity.

</details>

**2. How does EF Core find out that a property changed?**

<details><summary>Answer</summary>

`DetectChanges` compares current values with the snapshot of originals (or gets notifications with proxies / `INotifyPropertyChanged`).

</details>

**3. When does `DetectChanges` run?**

<details><summary>Answer</summary>

Automatically on `SaveChanges`, `Entry`, `Entries`, `HasChanges`, `Local` and so on; turned off with `AutoDetectChangesEnabled = false`.

</details>

**4. (Trick) What does a repeated query of the same row return after `robot.Price = 99m`?**

<details><summary>Answer</summary>

The same object with `Price == 99`; `OriginalValue` is `25` (checked).

</details>

**5. How does `AsNoTracking` differ from `AsNoTrackingWithIdentityResolution`?**

<details><summary>Answer</summary>

The second returns one instance per entity within a query (3 customers instead of 5); neither tracks the result.

</details>

**6. (Trick) `SaveChanges` after changing an object from `AsNoTracking` — what happens?**

<details><summary>Answer</summary>

It returns `0`: the change is not seen, the database does not change (checked).

</details>

**7. How do you apply a DTO to an entity changing only the differing fields?**

<details><summary>Answer</summary>

`context.Entry(entity).CurrentValues.SetValues(dto)`: only the changed columns go into the `UPDATE`.

</details>

**8. What do `GetDatabaseValues` and `Reload` do?**

<details><summary>Answer</summary>

The first reads the current row without changing the object; the second loads it into the object and discards edits.

</details>

**9. How do you speed up a bulk insert or change with many entities?**

<details><summary>Answer</summary>

Turn `AutoDetectChangesEnabled` off, call `DetectChanges()` once, use `ExecuteUpdate`/`ExecuteDelete` or bulk tools.

</details>

**10. What are the `Tracked` and `StateChanged` events for?**

<details><summary>Answer</summary>

Logging and debugging: `Tracked` — an entity became tracked, `StateChanged` — a state change (not on loading).

</details>

**11. What does `ChangeTracker.Clear()` do and how does it differ from disposing the context?**

<details><summary>Answer</summary>

It forgets all entries but the context stays usable (checked: `0` entries, the next query returns a new object). `Dispose` releases the whole context.

</details>

## Cheat sheet

```text
Entries / State           what is tracked and in which state
DetectChanges             comparison with a snapshot; auto on SaveChanges/Entry
AsNoTracking              reading without the tracker
...WithIdentityResolution shared instances without the tracker
SetValues                 DTO onto an entity, differences only
Reload / GetDatabaseValues re-read / peek at the database
Clear                     forget everything
```

## Related materials

- [Overview](overview.en.md), [basics](basics.en.md), [advanced](advanced.en.md)
- [C# · EF Core, expert](../../../csharp/modules/15-ef-core/expert.en.md)

## Sources

- [Change Detection and Notifications](https://learn.microsoft.com/en-us/ef/core/change-tracking/change-detection)
- [Change Tracking in EF Core](https://learn.microsoft.com/en-us/ef/core/change-tracking/)
- [Tracking vs. No-Tracking Queries](https://learn.microsoft.com/en-us/ef/core/querying/tracking)
