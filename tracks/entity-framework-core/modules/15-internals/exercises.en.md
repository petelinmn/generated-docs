---
title: "Exercises: internals"
lang: en
track: entity-framework-core
kind: module
doc: exercises
slug: 15-internals
part: 3
tags: [ef-core, internals, expression-trees, iqueryable, model, detect-changes, snapshot, query-pipeline]
status: draft
updated: 2026-12-15
---

# Exercises: internals

🌐 [Русский](exercises.ru.md) · **English**

Solutions are in [code/Solutions/Solutions.cs](code/Solutions/Solutions.cs), tests in `code/Tests`; run `dotnet test` in the `code/` folder.

## 1. A dynamic filter

Return the names of products whose numeric property chosen by name is greater than a value, alphabetically.

<details><summary>Hint</summary>

`Expression.GreaterThan(Expression.Property(p, name), Expression.Constant(value))`.

</details>

<details><summary>Solution</summary>

```csharp
Expressions.FilterBy(context.Products, "Stock", 5).OrderBy(p => p.Name).Select(p => p.Name).ToArray();
```

Result: `["C# in Depth", "Cards", "Puzzle", "Robot"]`.

</details>

## 2. Table metadata

Get the table name and columns of the `Order` entity from the model.

<details><summary>Hint</summary>

`Model.FindEntityType(typeof(Order))`.

</details>

<details><summary>Solution</summary>

```csharp
var e = context.Model.FindEntityType(typeof(Order))!;
(e.GetTableName(), e.GetProperties().Select(p => p.Name).ToArray());
```

Result: `Orders`, `Id, CustomerId, PlacedAt, Status`.

</details>

## 3. Deferred execution

Count the commands after building the query and after `ToList()`.

<details><summary>Hint</summary>

Pass a counter to `CreateContext(_ => n++)`.

</details>

<details><summary>Solution</summary>

```csharp
int n = 0;
using var c = db.CreateContext(_ => n++);
var q = c.Products.Where(p => p.Stock > 5).OrderBy(p => p.Name);
int afterBuild = n;
q.ToList();
```

Result: `(0, 1)`.

</details>

## 4. Original and current

Change a price and show the original and current values from the tracker.

<details><summary>Hint</summary>

`Entry(e).OriginalValues.GetValue<decimal>("Price")`.

</details>

<details><summary>Solution</summary>

```csharp
robot.Price = 99m;
var entry = c.Entry(robot);
(entry.OriginalValues.GetValue<decimal>("Price"), entry.CurrentValues.GetValue<decimal>("Price"));
```

Result: `(25, 99)`.

</details>
