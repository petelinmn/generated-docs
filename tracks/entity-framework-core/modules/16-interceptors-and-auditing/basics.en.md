---
title: "Interceptors and auditing: basics"
lang: en
track: entity-framework-core
kind: module
doc: basics
slug: 16-interceptors-and-auditing
part: 3
tags: [ef-core, interceptors, auditing, soft-delete, multitenancy, query-filters, save-changes, events]
versions: "EF Core 11.0, .NET 11"
status: draft
updated: 2026-12-15
---

# Interceptors and auditing: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on [saving data](../04-saving-data/basics.en.md) and [change tracking](../08-change-tracking/basics.en.md). Code: [Ex01_Interceptors.cs](code/Examples/Ex01_Interceptors.cs), the model is in [Notes.cs](code/Examples/Notes.cs).

## Why interceptors

A rule like "every row has a creation time" is easy to forget in one of a hundred places that call `SaveChanges`. An interceptor is a class that EF Core calls itself at the right moment; it is registered once in the context options:

```csharp
optionsBuilder.AddInterceptors(new AuditStampInterceptor(TimeProvider.System));
```

For saving, the base class is `SaveChangesInterceptor`: the methods `SavingChanges` (before the write) and `SavedChanges` (after), each with an asynchronous pair. `eventData.Context` holds the context, from which you take the `ChangeTracker`.

## Timestamps

An interface `IAuditable` with `CreatedAt` and `UpdatedAt`, and an interceptor that sets them from a `TimeProvider` (tests replace it with a controllable clock):

```csharp
foreach (var entry in context.ChangeTracker.Entries<IAuditable>())
{
    if (entry.State == EntityState.Added) { entry.Entity.CreatedAt = now; entry.Entity.UpdatedAt = now; }
    else if (entry.State == EntityState.Modified) entry.Entity.UpdatedAt = now;
}
```

Verified: after adding at 10:00 on January 1 and editing the next day, `CreatedAt` stayed `2026-01-01 10:00` and `UpdatedAt` became `2026-01-02 10:00`.

## Soft delete

Instead of `DELETE` the row is marked with a flag. The interceptor turns the `Deleted` state into `Modified` and sets `IsDeleted`:

```csharp
entry.State = EntityState.Modified;
entry.Entity.IsDeleted = true;
entry.Entity.DeletedAt = now;
```

To keep marked rows out of queries, attach a [global filter](../11-advanced-modeling/basics.en.md) to the entity: `HasQueryFilter("SoftDelete", n => !n.IsDeleted)`. Verified: after `Remove` a normal query returned `["keep"]`, a query with `IgnoreQueryFilters(["SoftDelete"])` returned `["keep", "drop"]`; the removed entity has `IsDeleted` equal to `True`.

## What an interceptor does not always do

- `SaveChangesInterceptor` is not called for `ExecuteUpdate` and `ExecuteDelete`: they bypass `SaveChanges` (details in the [expert level](expert.en.md)).
- It is registered for the whole context type, not for individual queries.

## Related materials

- [Advanced level](advanced.en.md): audit log, tenants, commands, events.
- [Saving data](../04-saving-data/basics.en.md).
- [Advanced modeling](../11-advanced-modeling/basics.en.md): global filters.

## Sources

- [Interceptors](https://learn.microsoft.com/en-us/ef/core/logging-events-diagnostics/interceptors)
- [Global query filters](https://learn.microsoft.com/en-us/ef/core/querying/filters)
