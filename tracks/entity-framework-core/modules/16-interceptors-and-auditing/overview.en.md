---
title: "Interceptors and auditing"
lang: en
track: entity-framework-core
kind: module
doc: overview
slug: 16-interceptors-and-auditing
part: 3
levels: [1, 2, 3, 4, 5, 6]
tags: [ef-core, interceptors, auditing, soft-delete, multitenancy, query-filters, save-changes, events]
versions: "EF Core 11.0, .NET 11"
status: draft
updated: 2026-12-15
---

# Interceptors and auditing

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Interceptors hook into the work of EF Core: they see and can change SQL commands, saving, connections and transactions. They are the place for rules that must hold on every save regardless of application code: timestamps, soft delete, an audit log, tenant stamping. Context events (`SavingChanges`, `Tracked`, `StateChanged`) are simpler but only observe.

## Key ideas

- **`SaveChangesInterceptor`** runs before and after `SaveChanges`; the `ChangeTracker` and the context are available in it.
- **Registration order is execution order:** the soft-delete interceptor must come before auditing, otherwise the audit sees `Deleted` instead of `Modified`.
- **Sync and async methods are separate:** if only `SavingChanges` is overridden, `SaveChangesAsync` is not intercepted.
- **`DbCommandInterceptor`** changes command text and parameters, measures time, writes logs.
- **`SuppressWithResult`** cancels the operation without an exception.
- **Global query filters** hide soft-deleted rows and other tenants' rows; the tenant value is read from the context on every query.
- **Events** (`SavingChanges`, `SavedChanges`, `SaveChangesFailed`, `ChangeTracker.Tracked`/`StateChanged`) are a lightweight alternative, but cannot intervene.

## Minimal example

```csharp
public sealed class AuditStampInterceptor(TimeProvider clock) : SaveChangesInterceptor
{
    public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
    {
        foreach (var e in eventData.Context!.ChangeTracker.Entries<IAuditable>().Where(e => e.State == EntityState.Added))
            e.Entity.CreatedAt = clock.GetUtcNow().UtcDateTime;
        return result;
    }
}
// options.AddInterceptors(new AuditStampInterceptor(TimeProvider.System));
```

## When to use and when not to

- ✅ Cross-cutting save rules: timestamps, soft delete, auditing, multitenancy.
- ✅ Diagnostics: a tag and the timing of every command.
- ❌ Business logic: an interceptor is invisible in the calling code, hard to read and to test.
- ❌ When a database default (`HasDefaultValueSql`) or an override of `SaveChanges` in a single context is enough.

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | the save interceptor, timestamps, soft delete |
| [2. Advanced](advanced.en.md) | audit log, multitenancy, command interceptor, events |
| [3. Expert](expert.en.md) | order and async, suppressing an operation, gotchas, interview questions, code review checklist |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| [5. Runnable examples](code/) | `code/Examples/` and `code/Solutions/` |
| [6. Tests](code/) | `code/Tests/` — `dotnet test` in the `code/` folder |

## Related materials

- Previous module: [Internals](../15-internals/overview.en.md)
- Next module: [Patterns and architecture](../17-patterns-and-architecture/overview.en.md)
- [Advanced modeling: global filters](../11-advanced-modeling/overview.en.md)
- [Change tracking](../08-change-tracking/overview.en.md)
- [Track glossary](../../glossary.en.md)
