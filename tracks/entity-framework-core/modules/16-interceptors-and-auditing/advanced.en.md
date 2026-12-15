---
title: "Interceptors and auditing: advanced"
lang: en
track: entity-framework-core
kind: module
doc: advanced
slug: 16-interceptors-and-auditing
part: 3
tags: [ef-core, interceptors, auditing, soft-delete, multitenancy, query-filters, save-changes, events]
versions: "EF Core 11.0, .NET 11"
status: draft
updated: 2026-12-15
---

# Interceptors and auditing: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md). Code: [Ex01_Interceptors.cs](code/Examples/Ex01_Interceptors.cs), [Ex02_CommandsAndEvents.cs](code/Examples/Ex02_CommandsAndEvents.cs), [Interceptors.cs](code/Examples/Interceptors.cs).

## An audit log in the same transaction

An interceptor can add new entities to the context: they are saved by the same `SaveChanges`, so the data and the audit record appear together or not at all:

```csharp
foreach (var entry in context.ChangeTracker.Entries<Note>())
{
    string changes = entry.State switch
    {
        EntityState.Added => $"Title={entry.Property(n => n.Title).CurrentValue}",
        EntityState.Deleted => $"Title={entry.Property(n => n.Title).OriginalValue}",
        _ => string.Join(", ", entry.Properties.Where(p => p.IsModified && !Equals(p.OriginalValue, p.CurrentValue))
                 .Select(p => $"{p.Metadata.Name}: {p.OriginalValue} -> {p.CurrentValue}")),
    };
    entries.Add(new AuditEntry { Entity = nameof(Note), Key = ..., Action = entry.State.ToString(), Changes = changes });
}
context.Set<AuditEntry>().AddRange(entries);
```

The result for "add, rename, delete" with the interceptors `SoftDelete → AuditStamp → AuditLog` (in this order):

```text
Added - Title=draft
Modified 1 Title: draft -> final, UpdatedAt: 01/01/2026 10:00:00 -> 01/01/2026 11:00:00
Modified 1 DeletedAt: null -> 01/01/2026 11:00:00, IsDeleted: False -> True
```

The key of an added row is not known before the write (the database issues it), so it is empty for `Added`. The deletion is recorded as `Modified`: soft delete ran before the audit. Registration order is execution order.

## Multitenancy: filter and stamp

Two steps. The reading side is a global filter that takes the tenant from a context property: `HasQueryFilter("Tenant", n => n.TenantId == TenantId)`. The writing side is an interceptor that sets `TenantId` on `Added` entities from the context, so application code cannot forget it:

```csharp
if (eventData.Context is ITenantContext tenant)
    foreach (var e in eventData.Context.ChangeTracker.Entries<ITenantOwned>().Where(e => e.State == EntityState.Added))
        e.Entity.TenantId = tenant.TenantId;
```

Verified on two contexts of one database: tenant `t1` sees `["a1", "a2"]`, `t2` sees `["b1"]`, and `IgnoreQueryFilters(["Tenant"])` sees all three. In the same context the tenant value is re-read on every query (after changing `TenantId` the second query returned another tenant's rows). More on filters in the [modeling module](../11-advanced-modeling/advanced.en.md).

## A command interceptor

`DbCommandInterceptor` sees the command before it is sent to the database. For example, append a comment with the source to the text:

```csharp
public override InterceptionResult<DbDataReader> ReaderExecuting(DbCommand command, CommandEventData eventData, InterceptionResult<DbDataReader> result)
{
    command.CommandText = $"-- source: {tag}{Environment.NewLine}{command.CommandText}";
    return result;
}
```

For a `Count()` query the command that was produced starts with the line `-- source: learn-app` (verified). For a single query there is the built-in `TagWith("dashboard: recent notes")`: the text of `ToQueryString()` gets the line `-- dashboard: recent notes`.

## Context events

When no intervention is needed, events are enough: `SavingChanges`, `SavedChanges`, `SaveChangesFailed` on the context and `Tracked`, `StateChanged` on the `ChangeTracker`. The real order for "load, change, save":

```text
Tracked(Unchanged, fromQuery=True)
SavingChanges
StateChanged(Unchanged->Modified)
StateChanged(Modified->Unchanged)
SavedChanges(1)
```

`StateChanged(Unchanged->Modified)` arrives after `SavingChanges`: the change is detected during saving ([internals](../15-internals/expert.en.md)). When the write fails, `SaveChangesFailed` fires and the exception is still thrown.

## Related materials

- [Basics](basics.en.md), [expert](expert.en.md).
- [Change tracking](../08-change-tracking/advanced.en.md), [transactions](../10-transactions/advanced.en.md).

## Sources

- [Interceptors](https://learn.microsoft.com/en-us/ef/core/logging-events-diagnostics/interceptors)
- [.NET events in EF Core](https://learn.microsoft.com/en-us/ef/core/logging-events-diagnostics/events)
- [Query tags](https://learn.microsoft.com/en-us/ef/core/querying/tags)
- [Multi-tenancy](https://learn.microsoft.com/en-us/ef/core/miscellaneous/multitenancy)
