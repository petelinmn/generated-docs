---
title: "Interceptors and auditing: expert"
lang: en
track: entity-framework-core
kind: module
doc: expert
slug: 16-interceptors-and-auditing
part: 3
tags: [ef-core, interceptors, auditing, soft-delete, multitenancy, query-filters, save-changes, events]
versions: "EF Core 11.0, .NET 11"
status: draft
updated: 2026-12-15
---

# Interceptors and auditing: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Code: [Ex01_Interceptors.cs](code/Examples/Ex01_Interceptors.cs), [Ex02_CommandsAndEvents.cs](code/Examples/Ex02_CommandsAndEvents.cs).

## Under the hood

**The kinds of interceptors.** The namespace `Microsoft.EntityFrameworkCore.Diagnostics` (checked against the EF Core 11.0 assembly) has these interfaces and base classes:

| Interface | Base class | What it intercepts |
|---|---|---|
| `ISaveChangesInterceptor` | `SaveChangesInterceptor` | `SavingChanges`, `SavedChanges`, `SaveChangesFailed`, `SaveChangesCanceled`, `ThrowingConcurrencyException` (each with an async pair) |
| `IDbCommandInterceptor` | `DbCommandInterceptor` | command execution: reader, `ExecuteNonQuery`, scalar, command creation and failure |
| `IDbConnectionInterceptor` | `DbConnectionInterceptor` | opening and closing the connection |
| `IDbTransactionInterceptor` | `DbTransactionInterceptor` | transaction begin, commit and rollback, savepoints |
| `IMaterializationInterceptor` | — | creating an object and initializing properties while reading |
| `IQueryExpressionInterceptor` | — | the query expression tree before compilation |
| `IIdentityResolutionInterceptor` | `UpdatingIdentityResolutionInterceptor`, `IgnoringIdentityResolutionInterceptor` | a conflict when attaching an object whose key is already tracked |
| `IInstantiationBindingInterceptor` | — | choice of the entity constructor |

**Registration.** `AddInterceptors(...)` in the context options. One instance serves all contexts built from those options: verified with a counter — two contexts, two `SavingChanges` calls on one instance (`2`). So state in an interceptor must be thread-safe (`Interlocked`, immutable fields) or absent. For dependencies from DI, register the interceptor as a service and add it through `AddInterceptors(sp.GetRequiredService<...>())` in the `AddDbContext((sp, options) => ...)` overload.

**The result of an interceptor.** The `InterceptionResult<T>` parameter lets you suppress the operation: `InterceptionResult<int>.SuppressWithResult(0)` cancels saving without an exception. Verified: the call returned `0` and the table has `0` rows.

**Two entry points — two implementations.** Synchronous `SaveChanges` calls `SavingChanges`, asynchronous `SaveChangesAsync` calls `SavingChangesAsync`. If only the synchronous method is overridden, the asynchronous path is not touched by the interceptor: verified, `CreatedAt` is set after `SaveChanges` (`True`) and empty after `SaveChangesAsync` (`False`).

**Commands.** A query goes through `ReaderExecuting`, while the bulk `ExecuteUpdate`/`ExecuteDelete` go through `NonQueryExecuting`. An interceptor that overrides only `ReaderExecuting` misses `ExecuteUpdate`: verified — after adding `NonQueryExecuting` the command with `UPDATE` is tagged (`1`). `SaveChangesInterceptor` does not fire for `ExecuteUpdate`: the `UpdatedAt` stamp stayed the same (verified: `False`).

## Reference

| What | How |
|---|---|
| Register | `optionsBuilder.AddInterceptors(a, b)` |
| Order | as registered: the first is called first |
| Cancel an operation | `InterceptionResult<int>.SuppressWithResult(0)` (for saving) |
| Change a command | assign `command.CommandText` in `ReaderExecuting`/`NonQueryExecuting` |
| Entities being saved | `eventData.Context.ChangeTracker.Entries<T>()` (calls `DetectChanges`) |
| Query tag | `query.TagWith("text")` |
| Events | `SavingChanges`, `SavedChanges`, `SaveChangesFailed`, `ChangeTracker.Tracked`, `StateChanged` |
| Ignore a filter | `IgnoreQueryFilters()` or `IgnoreQueryFilters(["Name"])` |

## Gotchas

### Gotcha 1. The order of interceptors

An audit registered before soft delete sees `Deleted`; registered after it sees `Modified` (verified: the record `Modified 1 DeletedAt: null -> ..., IsDeleted: False -> True`). Decide the order deliberately and pin it with a test.

### Gotcha 2. Only the synchronous method

An interceptor with a single `SavingChanges` silently does nothing for `SaveChangesAsync` (`(True, False)`). Always override both versions.

### Gotcha 3. `ExecuteUpdate` and `ExecuteDelete` bypass the save interceptor

Bulk operations create no `ChangeTracker` entries: neither timestamps, nor soft delete, nor auditing run. Fill `UpdatedAt` in the expression itself (`SetProperty`) and do not use `ExecuteDelete` for soft-deleted entities.

### Gotcha 4. A filter without the tenant value

An entity whose `TenantId` differs from the tenant of the context is invisible even right after it is added: a query for it returns nothing (this is how the first version of the example broke, where a note had `TenantId = ""`). Stamp the tenant before saving.

### Gotcha 5. The key of an added entity

In `SavingChanges` the database-generated key is not known yet. For auditing inserts, record what you already have or use `SavedChanges` with a separate record.

### Gotcha 6. Events do not intervene

The `SavingChanges` event cannot cancel saving or substitute the result; for that you need an interceptor.

## Code review checklist

- [ ] Both the synchronous and the asynchronous methods of the interceptor are overridden.
- [ ] The registration order of interceptors is fixed and covered by a test.
- [ ] The interceptor has no mutable state without synchronization: the instance is shared between contexts.
- [ ] Time comes from `TimeProvider`, not from `DateTime.UtcNow`.
- [ ] `ExecuteUpdate`/`ExecuteDelete` are not used on entities with auditing, soft delete or a tenant without explicitly replacing the rules.
- [ ] Global filters (tenant, soft delete) are covered by tests, and every `IgnoreQueryFilters` is justified.
- [ ] The interceptor holds no business logic and does not touch the database on its own initiative.

## Trade-offs and alternatives

| Approach | Pro | Con |
|---|---|---|
| A `SaveChanges` interceptor | the rule lives in one place | implicit; does not see `ExecuteUpdate` |
| Overriding `SaveChanges` in the context | easier to read | one context only, no reuse |
| Events | no subclass needed | cannot intervene |
| Database triggers | work for any client | logic outside the code; harder to test |
| Temporal tables (SQL Server) | history without code | tied to the DBMS |
| An explicit application layer | transparent | can be bypassed |

## Interview questions

**1. How does an interceptor differ from a context event?**

<details><summary>Answer</summary>

An interceptor can change or cancel the operation (`SuppressWithResult`), an event only observes. An event needs no subclass and no registration in the options.

</details>

**2. (Trick) Why did the interceptor not run on `SaveChangesAsync`?**

<details><summary>Answer</summary>

Only `SavingChanges` was overridden; the asynchronous path calls `SavingChangesAsync`. Verified: `(True, False)`.

</details>

**3. In what order do interceptors run?**

<details><summary>Answer</summary>

In registration order. Soft delete before auditing gives a `Modified` record, otherwise `Deleted`.

</details>

**4. How do you cancel saving without an exception?**

<details><summary>Answer</summary>

`InterceptionResult<int>.SuppressWithResult(0)` in `SavingChanges`: `0` is returned and no row is written.

</details>

**5. (Trick) Does a save interceptor run on `ExecuteUpdate`?**

<details><summary>Answer</summary>

No: bulk operations bypass `SaveChanges`, `UpdatedAt` does not change. A command interceptor sees the command through `NonQueryExecuting`.

</details>

**6. How do you make auditing atomic with the data change?**

<details><summary>Answer</summary>

Add the audit records to the context inside `SavingChanges`: they are saved by the same `SaveChanges` transaction.

</details>

**7. Why does an insert have no key in the audit?**

<details><summary>Answer</summary>

The key is issued by the database during the write; in `SavingChanges` it does not exist yet. Record the property values or create the record after saving.

</details>

**8. How do you implement soft delete?**

<details><summary>Answer</summary>

An interceptor turns `Deleted` into `Modified` with the `IsDeleted` flag, a global filter hides such rows, `IgnoreQueryFilters(["SoftDelete"])` shows them.

</details>

**9. How does the filter learn the current tenant?**

<details><summary>Answer</summary>

The filter expression reads a context property; the value is passed as a query parameter and re-read on every execution. After `TenantId` changes, the same context sees another tenant's rows.

</details>

**10. Why take time from `TimeProvider` in an interceptor?**

<details><summary>Answer</summary>

A test replaces the clock and checks exact values (`2026-01-01 10:00` and `2026-01-02 10:00`).

</details>

**11. (Trick) One interceptor instance — one context?**

<details><summary>Answer</summary>

No: the instance is shared by all contexts with those options (a counter saw `2` saves from two contexts). State must be thread-safe.

</details>

**12. How does `ReaderExecuting` differ from `NonQueryExecuting`?**

<details><summary>Answer</summary>

Queries go through the reader, commands without a result set (`ExecuteUpdate`, `ExecuteDelete`) through `ExecuteNonQuery`. A tag in one method does not affect the other.

</details>

## Cheat sheet

```text
AddInterceptors(a, b)          order = execution order
SaveChangesInterceptor         SavingChanges + SavingChangesAsync (both!)
DbCommandInterceptor           ReaderExecuting / NonQueryExecuting
SuppressWithResult(0)          cancel saving without an exception
ExecuteUpdate/ExecuteDelete    bypass the save interceptor
HasQueryFilter("Name", ...)    soft delete, tenant
IgnoreQueryFilters(["Name"])   turn off one filter
TagWith("...")                 a query tag in SQL
```

## Related materials

- [Advanced level](advanced.en.md), [Internals](../15-internals/expert.en.md), [Concurrency](../09-concurrency/expert.en.md).

## Sources

- [Interceptors](https://learn.microsoft.com/en-us/ef/core/logging-events-diagnostics/interceptors)
- [ExecuteUpdate and ExecuteDelete](https://learn.microsoft.com/en-us/ef/core/saving/execute-insert-update-delete)
- [Global query filters](https://learn.microsoft.com/en-us/ef/core/querying/filters)
