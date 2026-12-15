---
title: "Exercises: interceptors and auditing"
lang: en
track: entity-framework-core
kind: module
doc: exercises
slug: 16-interceptors-and-auditing
part: 3
tags: [ef-core, interceptors, auditing, soft-delete, multitenancy, query-filters, save-changes, events]
status: draft
updated: 2026-12-15
---

# Exercises: interceptors and auditing

🌐 [Русский](exercises.ru.md) · **English**

Solutions are in [code/Solutions/Solutions.cs](code/Solutions/Solutions.cs), tests are in `code/Tests`; run: `dotnet test` in the `code/` folder.

## 1. Forbid an empty title

Write an interceptor that throws `InvalidOperationException("A note needs a title.")` when a note with an empty title is saved. Show the message and the number of rows in the table.

<details><summary>Hint</summary>

`SavingChanges`, `Entries<Note>()`, the states `Added` and `Modified`; an exception before the write leaves the table empty.

</details>

<details><summary>Solution</summary>

```csharp
foreach (var entry in eventData.Context!.ChangeTracker.Entries<Note>())
{
    if (entry.State is EntityState.Added or EntityState.Modified && string.IsNullOrWhiteSpace(entry.Entity.Title))
        throw new InvalidOperationException("A note needs a title.");
}
```

Result: `("A note needs a title.", 0)`.

</details>

## 2. Restore

Soft-delete a note, then restore it: clear the flag on the row found with `IgnoreQueryFilters(["SoftDelete"])`. Show the number of visible notes before and after.

<details><summary>Hint</summary>

Find the row without the soft-delete filter, assign `IsDeleted = false`, `DeletedAt = null` and save.

</details>

<details><summary>Solution</summary>

```csharp
Note deleted = context.Notes.IgnoreQueryFilters(["SoftDelete"]).Single();
deleted.IsDeleted = false;
deleted.DeletedAt = null;
context.SaveChanges();
```

Result: `(0, 1)`.

</details>

## 3. How many audit records

With the audit interceptor create two notes, clear the log, change both and save once. How many `Modified` records are in the log?

<details><summary>Hint</summary>

One record per changed entity.

</details>

<details><summary>Solution</summary>

```csharp
a.Title = "a2";
b.Title = "b2";
context.SaveChanges();
context.AuditEntries.Count(e => e.Action == "Modified");
```

Result: `2`.

</details>

## 4. Tenants

Three notes: two of tenant `t1`, one of `t2`. How many does the reader of each tenant see?

<details><summary>Hint</summary>

The writer's `TenantId` is stamped by the interceptor from the context; the reader sets its own `TenantId` before querying.

</details>

<details><summary>Solution</summary>

```csharp
reader.TenantId = tenant;
reader.Notes.Count();
```

Result: `t1` — `2`, `t2` — `1`.

</details>
