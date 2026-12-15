---
title: "Exercises: change tracking"
lang: en
track: entity-framework-core
kind: module
doc: exercises
slug: 08-change-tracking
part: 2
tags: [ef-core, change-tracking, detectchanges, asnotracking, identity-resolution]
status: draft
updated: 2026-12-15
---

# Exercises: change tracking

🌐 [Русский](exercises.ru.md) · **English**

Solutions are in [code/Solutions/Solutions.cs](code/Solutions/Solutions.cs), tests in `code/Tests`; run `dotnet test` in the `code/` folder.

## 1. States in the tracker

Load all products, change the first one's stock and return the number of `Unchanged` and `Modified` entries.

<details><summary>Hint</summary>

Call `DetectChanges()` before counting.

</details>

<details><summary>Solution</summary>

```csharp
List<Product> products = context.Products.ToList();
products[0].Stock += 1;
context.ChangeTracker.DetectChanges();
return (context.ChangeTracker.Entries().Count(e => e.State == EntityState.Unchanged),
        context.ChangeTracker.Entries().Count(e => e.State == EntityState.Modified));
```

Result: `(5, 1)`.

</details>

## 2. Reading for a report

Read products with categories without the tracker but with shared category instances. Return the number of products, the number of distinct categories and the number of entries in the tracker.

<details><summary>Hint</summary>

`AsNoTrackingWithIdentityResolution()` + `Include`.

</details>

<details><summary>Solution</summary>

```csharp
List<Product> list = context.Products.AsNoTrackingWithIdentityResolution().Include(p => p.Category).ToList();
return (list.Count, list.Select(p => p.Category).Distinct().Count(), context.ChangeTracker.Entries().Count());
```

Result: `(6, 3, 0)`.

</details>

## 3. A DTO onto an entity

Apply a DTO to a loaded product and return the names of the changed properties; save.

<details><summary>Hint</summary>

`Entry(entity).CurrentValues.SetValues(dto)`, then `Properties.Where(p => p.IsModified)`.

</details>

<details><summary>Solution</summary>

```csharp
context.Entry(entity).CurrentValues.SetValues(dto);
string[] modified = context.Entry(entity).Properties
    .Where(p => p.IsModified).Select(p => p.Metadata.Name).Order().ToArray();
context.SaveChanges();
```

For a new price `30` of `Robot`: `["Price"]`.

</details>

## 4. Undoing edits

Change the price of a loaded product and undo the edit; return the price and the state.

<details><summary>Hint</summary>

`Entry(e).Reload()`.

</details>

<details><summary>Solution</summary>

```csharp
robot.Price = 1m;
context.Entry(robot).Reload();
return (robot.Price, context.Entry(robot).State);
```

Result: `(25, Unchanged)`.

</details>
