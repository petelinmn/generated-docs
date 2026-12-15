---
title: "Quiz: interceptors and auditing"
lang: en
track: entity-framework-core
kind: module
doc: quiz
slug: 16-interceptors-and-auditing
part: 3
tags: [ef-core, interceptors, auditing, soft-delete, multitenancy, query-filters, save-changes, events]
status: draft
updated: 2026-12-15
---

# Quiz: interceptors and auditing

🌐 [Русский](quiz.ru.md) · **English**

> Answer yourself first, then open the answer. The icon shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 Which base class do you use to run code on every `SaveChanges`?

- A) `DbCommandInterceptor`
- B) `ChangeTracker`
- C) `SaveChangesInterceptor`
- D) `ModelBuilder`

<details><summary>Answer</summary>

**C.** `SaveChangesInterceptor` with the methods `SavingChanges` and `SavedChanges`.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 How do you register an interceptor?

- A) `optionsBuilder.AddInterceptors(...)`
- B) in `OnModelCreating`
- C) with an attribute on the entity
- D) in `appsettings.json`

<details><summary>Answer</summary>

**A.** Interceptors are added to the context options.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What does a soft-delete interceptor do with the `Deleted` state?

- A) leaves it as is
- B) cancels saving
- C) turns it into `Added`
- D) turns it into `Modified` and sets `IsDeleted`

<details><summary>Answer</summary>

**D.** An `UPDATE` with a flag is sent instead of `DELETE`.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 How do you hide soft-deleted rows from all queries?

- A) `AsNoTracking`
- B) a global `HasQueryFilter` filter
- C) `Include`
- D) an index

<details><summary>Answer</summary>

**B.** The filter is added to every query of the entity; `IgnoreQueryFilters` turns it off.
→ [Basics](basics.en.md)

</details>

## 5. 🟢 Why does the interceptor take time from `TimeProvider`?

- A) it is faster
- B) EF Core requires it
- C) a test can control the clock and check exact values
- D) to get local time

<details><summary>Answer</summary>

**C.** A test replaces the clock (`10:00` and `10:00` of the next day).
→ [Basics](basics.en.md)

</details>

## 6. 🟡 How do you add an audit record so that it is saved together with the data?

- A) add the entity to the context inside `SavingChanges`
- B) with a separate `SaveChanges` afterwards
- C) write to a file
- D) it is impossible

<details><summary>Answer</summary>

**A.** The entity goes out with the same `SaveChanges`, in the same transaction.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 What does the audit see if soft delete is registered earlier?

- A) `Deleted`
- B) `Added`
- C) nothing
- D) `Modified`

<details><summary>Answer</summary>

**D.** Registration order is execution order; the record is `Modified ... IsDeleted: False -> True`.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 Where does the tenant filter get the current tenant from?

- A) a static variable
- B) a context property read on every query
- C) the model cache
- D) the connection string

<details><summary>Answer</summary>

**B.** After `TenantId` changes, the same context sees another tenant's rows.
→ [Advanced](advanced.en.md)

</details>

## 9. 🟡 What does `TenantStampInterceptor` do?

- A) filters reads
- B) deletes other tenants' rows
- C) sets `TenantId` on new entities from the context
- D) encrypts data

<details><summary>Answer</summary>

**C.** Application code cannot forget the tenant.
→ [Advanced](advanced.en.md)

</details>

## 10. 🟡 What does `TagWith("dashboard: recent notes")` show in `ToQueryString()`?

- A) the line `-- dashboard: recent notes` before the SQL
- B) nothing
- C) an error
- D) a query plan

<details><summary>Answer</summary>

**A.** The tag ends up as a comment in the SQL.
→ [Advanced](advanced.en.md)

</details>

## 11. 🔴 An interceptor overrides only `SavingChanges`. What happens on `SaveChangesAsync`?

- A) it runs
- B) an exception
- C) it runs twice
- D) it does not run

<details><summary>Answer</summary>

**D.** The async path calls `SavingChangesAsync`: verified `(True, False)`.
→ [Expert](expert.en.md)

</details>

## 12. 🔴 Does `SaveChangesInterceptor` run on `ExecuteUpdate`?

- A) yes
- B) no, a bulk operation bypasses `SaveChanges`
- C) only inside a transaction
- D) only for SQLite

<details><summary>Answer</summary>

**B.** `UpdatedAt` does not change; a `DbCommandInterceptor` sees the command (`NonQueryExecuting`).
→ [Expert](expert.en.md)

</details>
