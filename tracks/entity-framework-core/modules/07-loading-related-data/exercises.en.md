---
title: "Exercises: loading related data"
lang: en
track: entity-framework-core
kind: module
doc: exercises
slug: 07-loading-related-data
part: 2
tags: [ef-core, include, lazy-loading, explicit-loading, split-query, n-plus-one]
status: draft
updated: 2026-12-15
---

# Exercises: loading related data

🌐 [Русский](exercises.ru.md) · **English**

Solutions are in [code/Solutions/Solutions.cs](code/Solutions/Solutions.cs), tests in `code/Tests`; run `dotnet test` in the `code/` folder.

## 1. A customer's products

Load a customer with orders, lines and products in one command and return the sorted names of their products and the command count.

<details><summary>Hint</summary>

`Include(...).ThenInclude(...).ThenInclude(...)`.

</details>

<details><summary>Solution</summary>

```csharp
Customer loaded = c.Customers
    .Include(x => x.Orders).ThenInclude(o => o.Lines).ThenInclude(l => l.Product)
    .Single(x => x.Name == customer);
products = loaded.Orders.SelectMany(o => o.Lines).Select(l => l.Product!.Name).Order().ToArray();
```

For Ada: `["C# in Depth", "Puzzle", "Robot"]`, 1 command.

</details>

## 2. Filtered Include

Load only Ada's orders with a status other than `New` and return their count.

<details><summary>Hint</summary>

`Include(c => c.Orders.Where(...))`.

</details>

<details><summary>Solution</summary>

```csharp
context.Customers
    .Include(c => c.Orders.Where(o => o.Status != OrderStatus.New))
    .Single(c => c.Name == "Ada").Orders.Count;
```

Result: `2`.

</details>

## 3. No N+1

Return each customer's number of orders (by `Id`) in one command.

<details><summary>Hint</summary>

A projection with `Orders.Count`.

</details>

<details><summary>Solution</summary>

```csharp
c.Customers.OrderBy(x => x.Id).Select(x => x.Orders.Count).ToArray();
```

Result: `[2, 2, 1]`, one command.

</details>

## 4. Explicit loading

For the first order load the lines explicitly and return their count and the `IsLoaded` value.

<details><summary>Hint</summary>

`Entry(order).Collection(o => o.Lines).Load()`.

</details>

<details><summary>Solution</summary>

```csharp
var entry = context.Entry(order).Collection(o => o.Lines);
entry.Load();
return (order.Lines.Count, entry.IsLoaded);
```

Result: `(2, true)`.

</details>
