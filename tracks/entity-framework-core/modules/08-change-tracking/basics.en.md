---
title: "Change tracking: basics"
lang: en
track: entity-framework-core
kind: module
doc: basics
slug: 08-change-tracking
part: 2
tags: [ef-core, change-tracking, detectchanges, asnotracking, identity-resolution]
versions: "EF Core 11.0, .NET 11"
status: draft
updated: 2026-12-15
---

# Change tracking: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on [saving data](../04-saving-data/basics.en.md) and [loading related data](../07-loading-related-data/basics.en.md). Code: [Ex02_Identity.cs](code/Examples/Ex02_Identity.cs), [Ex04_NoTracking.cs](code/Examples/Ex04_NoTracking.cs).

## What the tracker keeps

Every entity returned by a query, added or attached gets an entry (`EntityEntry`) with a state and a snapshot of the original values.

```csharp
context.Products.ToList();
context.ChangeTracker.Entries().Count();   // 6
```

With `AsNoTracking()` there are no entries: `0` (checked).

## Identity

Within one context a table row is one object:

```csharp
var first  = context.Products.Single(p => p.Name == "Robot");
var second = context.Products.Single(p => p.Name == "Robot");
ReferenceEquals(first, second);   // true; in another context: false
```

The query goes to the database again, but instead of a new object the already tracked one is returned. So **a repeated query does not overwrite your unsaved changes**: after `robot.Price = 99m` a second read gives `99`, while `OriginalValue` stays `25`.

## Find

`Find(key)` looks in the tracker first and only then goes to the database: two calls of `Find(1)` are one command (checked).

## States after edits

6 products loaded, one changed, one removed, one added — `DetectChanges` gives `Unchanged: 4`, `Modified: 1`, `Deleted: 1`, `Added: 1`. `SaveChanges` builds commands from this set ([saving data](../04-saving-data/expert.en.md)).

## AsNoTracking

```csharp
var products = context.Products.AsNoTracking().ToList();
```

Faster and lighter on memory, but `SaveChanges` does not see changes of such objects: `robot.Price = 99m` → `SaveChanges()` returned `0`, the database kept `25`. The rule: read without the tracker, change with it.

The mode can be set for a context: `ChangeTracker.QueryTrackingBehavior = QueryTrackingBehavior.NoTracking`; then tracking is turned on with `AsTracking()`: `(0, 6)`.

## Common mistakes

- ❌ Changing entities from `AsNoTracking` and expecting them to be saved → ✅ load with the tracker or use `Update`/`Attach`.
- ❌ One context for the whole application → ✅ a context per unit of work.
- ❌ Thinking a repeated query refreshes the object → ✅ use `Reload`.

## Related materials

- [Overview](overview.en.md), [advanced](advanced.en.md), [expert](expert.en.md)
- [C# · EF Core, basics](../../../csharp/modules/15-ef-core/basics.en.md)

## Sources

- [Change Tracking in EF Core](https://learn.microsoft.com/en-us/ef/core/change-tracking/)
- [Tracking vs. No-Tracking Queries](https://learn.microsoft.com/en-us/ef/core/querying/tracking)
- [Accessing Tracked Entities](https://learn.microsoft.com/en-us/ef/core/change-tracking/entity-entries)
