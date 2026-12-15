---
title: "Exercises: querying with LINQ"
lang: en
track: entity-framework-core
kind: module
doc: exercises
slug: 03-querying-with-linq
part: 1
tags: [ef-core, linq, iqueryable]
status: draft
updated: 2026-12-15
---

# Exercises: querying with LINQ

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers; they are also runnable in [code/Solutions/](code/Solutions/), and their tests are in [code/Tests/](code/Tests/). The data is the shop model from [Shop.cs](code/Examples/Shop.cs).

## 1. 🟢 The most expensive product of a category

**Task:** for each category return a string `Category: Product` with the most expensive product, categories in alphabetical order.

**Expected result:** `["Books: EF Core in Action", "Games: Chess", "Toys: Robot"]`.

<details><summary>Hint</summary>

Start from `context.Categories` and for each category take `c.Products.OrderByDescending(p => p.Price).Select(p => p.Name).First()` inside `Select`.

</details>

<details><summary>Solution</summary>

```csharp
public static List<string> TopPerCategory(ShopContext context) =>
    context.Categories
        .OrderBy(c => c.Name)
        .Select(c => c.Name + ": " + c.Products.OrderByDescending(p => p.Price).Select(p => p.Name).First())
        .ToList();
```

</details>

## 2. 🟡 A generic paging helper

**Task:** write a method `Page<T>(IOrderedQueryable<T> query, int page, int size)` that returns a page. The parameter must be exactly `IOrderedQueryable<T>` so that sorting cannot be forgotten.

**Expected result:** for products by price, page 1 of 2 — `["Cards", "Puzzle"]`.

<details><summary>Hint</summary>

`Skip((page - 1) * size).Take(size).ToList()`.

</details>

<details><summary>Solution</summary>

```csharp
public static List<T> Page<T>(IOrderedQueryable<T> query, int page, int size) =>
    query.Skip((page - 1) * size).Take(size).ToList();
```

The type `IOrderedQueryable<T>` turns the rule "pages only after `OrderBy`" into a compile error.

</details>

## 3. 🟡 Buyers of a category

**Task:** return the names of customers who ordered at least one product of a given category, without repeats, alphabetically.

**Expected result:** for `Books` — `["Ada", "Grace", "Linus"]`, for `Toys` — `["Ada"]`.

<details><summary>Hint</summary>

Start from `Customers` and check `Orders.Any(o => o.Lines.Any(l => ...))`: `Any` creates no duplicates, unlike a `JOIN`.

</details>

<details><summary>Solution</summary>

```csharp
public static List<string> BuyersOfCategory(ShopContext context, string category) =>
    context.Customers
        .Where(c => c.Orders.Any(o => o.Lines.Any(l => l.Product!.Category!.Name == category)))
        .OrderBy(c => c.Name)
        .Select(c => c.Name)
        .ToList();
```

</details>

## 4. 🔴 Orders with customer names without N+1

**Task:** return a list of strings `Name #OrderNumber` for all orders and the number of SQL commands spent on it. Exactly one command is needed.

**Expected result:** five strings and `1`.

<details><summary>Hint</summary>

Do not load whole orders and do not access `Customer` in a loop: make a projection `Select(o => o.Customer!.Name + " #" + o.Id)`. The command counter is `LogTo` with `RelationalEventId.CommandExecuted`.

</details>

<details><summary>Solution</summary>

```csharp
public static (List<string> rows, int commands) OrdersWithCustomer(ShopDatabase db)
{
    int commands = 0;
    using ShopContext context = db.CreateContext(_ => commands++);
    List<string> rows = context.Orders
        .OrderBy(o => o.Id)
        .Select(o => o.Customer!.Name + " #" + o.Id)
        .ToList();
    return (rows, commands);
}
```

The projection turns the access to `Customer` into a `JOIN` inside one query. File: [Solutions.cs](code/Solutions/Solutions.cs).

</details>
