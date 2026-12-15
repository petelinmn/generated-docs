---
title: "Exercises: transactions"
lang: en
track: entity-framework-core
kind: module
doc: exercises
slug: 10-transactions
part: 2
tags: [ef-core, transactions, savepoint, isolation-level, execution-strategy]
status: draft
updated: 2026-12-15
---

# Exercises: transactions

🌐 [Русский](exercises.ru.md) · **English**

Solutions are in [code/Solutions/Solutions.cs](code/Solutions/Solutions.cs), tests in `code/Tests`; run `dotnet test` in the `code/` folder.

## 1. Selling a product

In one transaction decrease a product's stock and save; if the stock is short — roll back and return `false`.

<details><summary>Hint</summary>

Check the stock before the change and call `Rollback()` in the refusal branch.

</details>

<details><summary>Solution</summary>

```csharp
using var transaction = context.Database.BeginTransaction();
Product p = context.Products.Single(x => x.Name == product);
if (p.Stock < quantity)
{
    transaction.Rollback();
    return (false, p.Stock);
}

p.Stock -= quantity;
context.SaveChanges();
transaction.Commit();
return (true, p.Stock);
```

`Robot`, 1: `(true, 6)`; `Chess`, 9: `(false, 5)`.

</details>

## 2. Keep only the first

Add two products; the second is invalid. With a savepoint keep the first and return the saved names.

<details><summary>Hint</summary>

`CreateSavepoint` after the first `SaveChanges`, `RollbackToSavepoint` in `catch`.

</details>

<details><summary>Solution</summary>

```csharp
transaction.CreateSavepoint("first");
context.Products.Add(new Product { Name = "Second", CategoryId = 999 });
try { context.SaveChanges(); }
catch (DbUpdateException) { transaction.RollbackToSavepoint("first"); }
transaction.Commit();
```

Result: `["First"]`.

</details>

## 3. A unit with a retry

Run a unit of work through a strategy that retries on `TimeoutException` and return the attempt count.

<details><summary>Hint</summary>

Do not forget `ChangeTracker.Clear()` at the start of the delegate.

</details>

<details><summary>Solution</summary>

```csharp
strategy.Execute(() =>
{
    attempts++;
    context.ChangeTracker.Clear();
    using var tx = context.Database.BeginTransaction();
    context.Products.Add(new Product { Name = "Retried", CategoryId = 1 });
    context.SaveChanges();
    if (attempts < 3) throw new TimeoutException();
    tx.Commit();
});
```

Result: `3` attempts, one `Retried` product in the database.

</details>

## 4. Nothing is left

Show that a failing `SaveChanges` with an invalid foreign key leaves nothing in the database by default.

<details><summary>Hint</summary>

Add `Good` and `Bad` (category 999) and count products with a new context.

</details>

<details><summary>Solution</summary>

```csharp
context.Products.Add(new Product { Name = "Good", CategoryId = 1 });
context.Products.Add(new Product { Name = "Bad", CategoryId = 999 });
try { context.SaveChanges(); } catch (DbUpdateException) { }
using ShopContext fresh = db.CreateContext();
return fresh.Products.Count() - 6;
```

Result: `0`.

</details>
