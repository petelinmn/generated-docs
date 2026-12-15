---
title: "Exercises: ORM and DbContext"
lang: en
track: entity-framework-core
kind: module
doc: exercises
slug: 01-orm-and-dbcontext
part: 1
tags: [ef-core, orm, dbcontext]
status: draft
updated: 2026-12-15
---

# Exercises: ORM and DbContext

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers; they are also runnable in [code/Solutions/](code/Solutions/), and their tests are in [code/Tests/](code/Tests/).

## 1. 🟢 A product catalogue

**Task:** describe a `Product` entity (`Id`, `Name`, `Price`) and a `CatalogContext`. Save three products and return the names of those cheaper than a given limit, from cheap to expensive.

**Expected result:** for products `Pen 2`, `Notebook 5`, `Backpack 40` and a limit of `10` — `["Pen", "Notebook"]`.

<details><summary>Hint</summary>

Open one `SqliteConnection` for `:memory:`, pass it to `UseSqlite`, call `EnsureCreated`. Do the filtering and ordering in the query, not after `ToList`.

</details>

<details><summary>Solution</summary>

```csharp
public static List<string> CheapProducts(decimal limit)
{
    using var connection = new SqliteConnection("DataSource=:memory:");
    connection.Open();
    using CatalogContext context = CreateCatalog(connection);
    context.Database.EnsureCreated();
    context.Products.AddRange(
        new Product { Name = "Pen", Price = 2m },
        new Product { Name = "Notebook", Price = 5m },
        new Product { Name = "Backpack", Price = 40m });
    context.SaveChanges();

    // Filtering and ordering run in the database; the limit travels as a parameter.
    return context.Products.Where(p => p.Price < limit).OrderBy(p => p.Price).Select(p => p.Name).ToList();
}
```

File: [Solutions.cs](code/Solutions/Solutions.cs).

</details>

## 2. 🟡 An SQL command counter

**Task:** write a method `CountCommands(Action<CatalogContext> work)` that runs `work` and returns the number of SQL commands sent to the database.

**Expected result:** for the work "add a product, `SaveChanges`, read the list" — `2`.

<details><summary>Hint</summary>

`LogTo(action, [RelationalEventId.CommandExecuted])` calls your action for each executed command. Reset the counter after `EnsureCreated` so that schema creation is not counted.

</details>

<details><summary>Solution</summary>

```csharp
public static int CountCommands(Action<CatalogContext> work)
{
    using var connection = new SqliteConnection("DataSource=:memory:");
    connection.Open();
    int count = 0;
    using CatalogContext context = CreateCatalog(connection, _ => count++);
    context.Database.EnsureCreated();
    count = 0;
    work(context);
    return count;
}
```

`CreateCatalog` plugs in `LogTo` only if a sink is passed. File: [Solutions.cs](code/Solutions/Solutions.cs).

</details>

## 3. 🔴 Two contexts — two versions of an object

**Task:** save a product with one context. Then read it with two different contexts, change the name in the first (without `SaveChanges`) and show that it is one row in the database but different objects in memory: return `(ReferenceEquals(p1, p2), p2.Name)`.

**Expected result:** `(False, "Pen")`.

<details><summary>Hint</summary>

Each context has its own `ChangeTracker` and its own identity map, so two contexts always return different instances, even for the same row.

</details>

<details><summary>Solution</summary>

```csharp
public static (bool sameInstance, string nameInSecond) TwoContexts()
{
    using var connection = new SqliteConnection("DataSource=:memory:");
    connection.Open();
    using CatalogContext first = CreateCatalog(connection);
    first.Database.EnsureCreated();
    first.Products.Add(new Product { Name = "Pen", Price = 2m });
    first.SaveChanges();

    using CatalogContext second = CreateCatalog(connection);
    Product p1 = first.Products.Single();
    Product p2 = second.Products.Single();
    p1.Name = "Changed in memory only";
    return (ReferenceEquals(p1, p2), p2.Name);
}
```

The change of `p1.Name` did not reach the database and is not visible in the second context. File: [Solutions.cs](code/Solutions/Solutions.cs).

</details>
