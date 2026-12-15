---
title: "Exercises: relationships"
lang: en
track: entity-framework-core
kind: module
doc: exercises
slug: 05-relationships
part: 1
tags: [ef-core, relationships, many-to-many]
status: draft
updated: 2026-12-15
---

# Exercises: relationships

🌐 [Русский](exercises.ru.md) · **English**

Solutions are in [code/Solutions/Solutions.cs](code/Solutions/Solutions.cs), tests in `code/Tests`; run `dotnet test` in the `code/` folder. Models: [Shop.cs](code/Examples/Shop.cs), [Library.cs](code/Examples/Library.cs).

## 1. One profile per author

Add a profile for author Julie and make sure a second profile for her is rejected by the database.

<details><summary>Hint</summary>

Do the second insert from a new context: in the same context fix-up replaces the old profile and there is no error.

</details>

<details><summary>Solution</summary>

```csharp
context.Profiles.Add(new AuthorProfile { AuthorId = julie.Id, Bio = "first" });
int first = context.SaveChanges();

using LibraryContext other = db.CreateContext();
other.Profiles.Add(new AuthorProfile { AuthorId = julie.Id, Bio = "second" });
try { other.SaveChanges(); rejected = false; }
catch (DbUpdateException) { rejected = true; }
```

Result: `(1, true)`.

</details>

## 2. Books with all tags

Return the titles of books that have **all** the given tags.

<details><summary>Hint</summary>

For each tag check `b.Tags.Any(...)` inside `All`.

</details>

<details><summary>Solution</summary>

```csharp
context.Books
    .Where(b => tags.All(tag => b.Tags.Any(t => t.Name == tag)))
    .OrderBy(b => b.Title)
    .Select(b => b.Title)
    .ToArray();
```

For `dotnet` and `data` — `EF Core in Action`.

</details>

## 3. Hierarchy

Return the names of a manager's direct reports and the number of employees without a manager.

<details><summary>Hint</summary>

For the roots filter by `ManagerId == null`.

</details>

<details><summary>Solution</summary>

```csharp
string[] reports = context.Employees
    .Where(e => e.Manager!.Name == manager)
    .OrderBy(e => e.Name).Select(e => e.Name).ToArray();
int roots = context.Employees.Count(e => e.ManagerId == null);
```

For `Boss`: `["Ann", "Bob"]` and `1`.

</details>

## 4. Deleting a customer with orders

Delete a shop customer and return the number of remaining customers and orders.

<details><summary>Hint</summary>

The relationship is required, so cascade does everything itself.

</details>

<details><summary>Solution</summary>

```csharp
context.Customers.Remove(context.Customers.Single(c => c.Name == name));
context.SaveChanges();
return (context.Customers.Count(), context.Orders.Count());
```

For Ada: `(2, 3)`.

</details>
