---
title: "Change tracking: advanced"
lang: en
track: entity-framework-core
kind: module
doc: advanced
slug: 08-change-tracking
part: 2
tags: [ef-core, change-tracking, detectchanges, asnotracking, identity-resolution]
versions: "EF Core 11.0, .NET 11"
status: draft
updated: 2026-12-15
---

# Change tracking: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Code: [Ex03_Values.cs](code/Examples/Ex03_Values.cs), [Ex04_NoTracking.cs](code/Examples/Ex04_NoTracking.cs).

## Property values

```csharp
var price = context.Entry(robot).Property(p => p.Price);
price.OriginalValue;   // 25
price.CurrentValue;    // 27
price.IsModified;      // true after DetectChanges
```

Result of a run: `(25, 27, True)`. Which properties changed: `Entry(e).Properties.Where(p => p.IsModified)` → `["Price", "Stock"]` if the price and stock were changed.

## SetValues: a DTO onto an entity

```csharp
context.Entry(robot).CurrentValues.SetValues(dto);
```

`SetValues` copies values from an object of the same type or a dictionary. Only really different ones are marked changed: on a price change `IsModified` is set on one column, and the `UPDATE` contains only `"Price"` (checked). This is a safe way to apply incoming data to a loaded entity.

## Values in the database: GetDatabaseValues and Reload

- `GetDatabaseValues()` reads the row from the database without touching the tracked object: with price `100` in the database the object keeps `25`, and `GetDatabaseValues()["Price"]` returns `100`. The basis of conflict handling ([module 09](../../overview.en.md#part-2-advanced-topics)).
- `Reload()` re-reads the row into the object and discards changes: `(99, 25, Unchanged)`.

## Identity without the tracker

```csharp
orders.AsNoTracking().Include(o => o.Customer)   // 5 customer instances for 5 orders
orders.AsNoTrackingWithIdentityResolution().Include(o => o.Customer)   // 3
```

Without the tracker the same customer is materialized anew for every order. `AsNoTrackingWithIdentityResolution` keeps an internal table for the duration of the query and returns one object per row, but the result is still not tracked.

## Events

```csharp
context.ChangeTracker.Tracked += (_, e) => ...;        // an entity became tracked
context.ChangeTracker.StateChanged += (_, e) => ...;   // OldState -> NewState
```

In the example loading one product raised `Tracked` once; `SaveChanges` after an edit gave the transitions `Unchanged->Modified`, `Modified->Unchanged`. Loading by a query does not raise `StateChanged` — `Tracked` exists for that.

## Best practices

- Reading — `AsNoTracking`; for reports with `Include` — `AsNoTrackingWithIdentityResolution`.
- For incoming DTOs — `SetValues` on a loaded entity.
- Short contexts; in long-lived ones — `ChangeTracker.Clear()`.
- Events — for logging and debugging, not for business logic.

## Common mistakes

- ❌ Using `Entry(e).State` to check changes without understanding `DetectChanges` → ✅ see the [expert theory](expert.en.md).
- ❌ Expecting shared instances from `AsNoTracking` + `Include` → ✅ you need `...WithIdentityResolution`.
- ❌ Building logic on `StateChanged` events for loading → ✅ use `Tracked`.

## Related materials

- [Overview](overview.en.md), [basics](basics.en.md), [expert](expert.en.md)
- [C# · EF Core, advanced](../../../csharp/modules/15-ef-core/advanced.en.md)

## Sources

- [Accessing Tracked Entities](https://learn.microsoft.com/en-us/ef/core/change-tracking/entity-entries)
- [Change Tracking Events](https://learn.microsoft.com/en-us/ef/core/change-tracking/events)
- [Tracking vs. No-Tracking Queries](https://learn.microsoft.com/en-us/ef/core/querying/tracking)
