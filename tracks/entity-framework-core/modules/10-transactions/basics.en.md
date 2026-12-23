---
title: "Transactions: basics"
lang: en
track: entity-framework-core
kind: module
doc: basics
slug: 10-transactions
part: 2
tags: [ef-core, transactions, begintransaction, commit, rollback, savepoint, unit-of-work]
versions: "EF Core 11.0, .NET 11 (code verified on EF Core 10.0 and the .NET 10 SDK)"
status: draft
updated: 2026-12-23
---

# Transactions: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [04 · Saving data](../04-saving-data/basics.en.md), [09 · Concurrency](../09-concurrency/basics.en.md) · **Time:** ~2 h

## What this module is about

In [module 04](../04-saving-data/basics.en.md) every `SaveChanges()` ran in one transaction, which gave "all or nothing" for a single save. But a real operation often consists of several steps: take an item from stock, create an order, update a balance. If these steps are separate calls, a failure in the middle leaves the data half changed. This module shows how to join several steps into one transaction.

The module answers these questions:

1. **What a transaction is** and which guarantees it gives.
2. **When the built-in** transaction of `SaveChanges` is enough.
3. **How to open an explicit transaction** and finish it (`Commit`, `Rollback`).
4. **How to roll back only a part** (savepoints) and how to share a transaction between contexts.

After the module you can write a multi-step operation so that it runs completely or leaves no trace. The next step is [advanced modeling](../11-advanced-modeling/basics.en.md).

## Preparation

The project from [module 01](../01-orm-and-dbcontext/basics.en.md#preparation) and the shop model are needed: [code/Examples/Shop.cs](code/Examples/Shop.cs) (shown in full in [module 03](../03-querying-with-linq/basics.en.md#preparation); here `ShopDatabase` only gets the extra property `Connection`, needed by the advanced level). Put `Shop.cs` and `Ex02_Explicit.cs` next to `Program.cs`; tests are in [code/Tests/](code/Tests/) (`dotnet test` in the `code/` folder). The test data has 6 products; `Robot` costs `25`, `Chess` has a stock of `5`. Each example gets a fresh database.

## A transaction: all or nothing

An analogy: a money transfer between accounts. Debiting one account and crediting another are two operations that make sense only together: if a failure happens after the debit, the money vanishes. A **transaction** joins operations so that they are applied completely (`Commit`) or not at all (`Rollback`). Databases promise four properties for transactions, **ACID**: atomicity (all or nothing), consistency (constraints are not violated), isolation (parallel transactions do not see each other's intermediate states) and durability (after commit the data does not disappear).

```mermaid
flowchart LR
    B["BeginTransaction"] --> S1["step 1:<br/>SaveChanges"] --> S2["step 2:<br/>SaveChanges"] --> C{"success?"}
    C -- yes --> OK["Commit:<br/>changes visible to all"]
    C -- error --> RB["Rollback:<br/>as if nothing happened"]
```

## The implicit transaction

A single `SaveChanges()` call already runs all its commands in one transaction: all or none. This is visible in an example with an error in the middle (the file `Ex03_Behavior.cs` from [advanced](advanced.en.md)): a product `Good` and a product `Bad` with a nonexistent category are saved. The database rejects the second, and the first one is rolled back too:

```text
(DbUpdateException, 0)
```

A `DbUpdateException`, and no product added. For a single save this is enough, and no explicit transaction is needed.

## The explicit transaction

It is needed when several steps must be atomic: several `SaveChanges` calls, bulk commands (`ExecuteUpdate`, `ExecuteDelete`) and raw SQL. The file `Ex02_Explicit.cs`:

```csharp
// Example: explicit transactions, savepoints and sharing a transaction.
// Module: entity-framework-core/10-transactions (basics)
// Tests: dotnet test --filter "FullyQualifiedName~Ex02"
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace Examples;

public static class Explicit
{
    static int ProductCount(ShopDatabase db)
    {
        using ShopContext fresh = db.CreateContext();
        return fresh.Products.Count();
    }

    // Two SaveChanges calls in one transaction: Rollback undoes both.
    public static (int duringTransaction, int afterRollback) RollbackUndoesBoth(ShopDatabase db)
    {
        using ShopContext context = db.CreateContext();
        using var transaction = context.Database.BeginTransaction();
        context.Products.Add(new Product { Name = "A", CategoryId = 1 });
        context.SaveChanges();
        context.Products.Add(new Product { Name = "B", CategoryId = 1 });
        context.SaveChanges();
        int during = context.Products.Count();
        transaction.Rollback();
        return (during, ProductCount(db));
    }

    public static int CommitKeepsBoth(ShopDatabase db)
    {
        using ShopContext context = db.CreateContext();
        using var transaction = context.Database.BeginTransaction();
        context.Products.Add(new Product { Name = "A", CategoryId = 1 });
        context.SaveChanges();
        context.Products.Add(new Product { Name = "B", CategoryId = 1 });
        context.SaveChanges();
        transaction.Commit();
        return ProductCount(db);
    }

    // Disposing without Commit rolls back.
    public static int DisposeWithoutCommit(ShopDatabase db)
    {
        using (ShopContext context = db.CreateContext())
        {
            using var transaction = context.Database.BeginTransaction();
            context.Products.Add(new Product { Name = "A", CategoryId = 1 });
            context.SaveChanges();
        }

        return ProductCount(db);
    }

    // A savepoint undoes only the part after it.
    public static string[] Savepoint(ShopDatabase db)
    {
        using ShopContext context = db.CreateContext();
        using var transaction = context.Database.BeginTransaction();
        context.Products.Add(new Product { Name = "Keep", CategoryId = 1 });
        context.SaveChanges();
        transaction.CreateSavepoint("after-keep");
        context.Products.Add(new Product { Name = "Drop", CategoryId = 1 });
        context.SaveChanges();
        transaction.RollbackToSavepoint("after-keep");
        transaction.Commit();
        using ShopContext fresh = db.CreateContext();
        return fresh.Products.Where(p => p.Name == "Keep" || p.Name == "Drop").Select(p => p.Name).ToArray();
    }

    // ExecuteUpdate and SaveChanges can share one atomic unit.
    public static (decimal price, int stock) BulkAndTrackedTogether(ShopDatabase db, bool commit)
    {
        using ShopContext context = db.CreateContext();
        using var transaction = context.Database.BeginTransaction();
        context.Products.Where(p => p.Name == "Robot").ExecuteUpdate(s => s.SetProperty(p => p.Price, 1m));
        Product chess = context.Products.Single(p => p.Name == "Chess");
        chess.Stock = 0;
        context.SaveChanges();
        if (commit)
        {
            transaction.Commit();
        }
        else
        {
            transaction.Rollback();
        }

        using ShopContext fresh = db.CreateContext();
        return (fresh.Products.Single(p => p.Name == "Robot").Price, fresh.Products.Single(p => p.Name == "Chess").Stock);
    }

    // Two contexts on one connection take part in the same transaction through UseTransaction.
    public static (int seenByOther, int afterRollback) SharedTransaction(ShopDatabase db)
    {
        using ShopContext first = db.CreateContext();
        using var transaction = first.Database.BeginTransaction();
        first.Products.Add(new Product { Name = "Shared", CategoryId = 1 });
        first.SaveChanges();

        using ShopContext second = db.CreateContext();
        second.Database.UseTransaction(transaction.GetDbTransaction());
        int seen = second.Products.Count(p => p.Name == "Shared");
        transaction.Rollback();
        return (seen, ProductCount(db) - 6);
    }
}
```

A part of `Program.cs`:

```csharp
using Examples;

static ShopDatabase Fresh() => new();

using (var db = Fresh()) Console.WriteLine(Explicit.RollbackUndoesBoth(db));
using (var db = Fresh()) Console.WriteLine(Explicit.CommitKeepsBoth(db));
using (var db = Fresh()) Console.WriteLine(Explicit.DisposeWithoutCommit(db));
```

```text
(8, 6)
8
6
```

Walk-through:

- `(8, 6)`: inside the transaction, after two `SaveChanges`, a query inside it sees 8 products (6 original and 2 new). After `Rollback` a new context sees 6 again: **both** saves were rolled back although each had already run on its own.
- `8`: after `Commit` the changes are durable.
- `6`: leaving the block without `Commit` rolls the transaction back: its `Dispose` treats an unfinished transaction as cancelled. This is why `using var transaction` is placed at once and `Commit()` is called at the very end of the successful path. If an exception is thrown in between, the rollback happens by itself.

A template for code with error handling:

```csharp
using Examples;
using Microsoft.EntityFrameworkCore;

using var db = new ShopDatabase();
using (var context = db.CreateContext())
{
    using var tx = context.Database.BeginTransaction();
    try
    {
        context.Products.ExecuteUpdate(s => s.SetProperty(p => p.Stock, 0));
        context.Products.Add(new Product { Name = "Bad", CategoryId = 999 });   // no such category
        context.SaveChanges();
        tx.Commit();
    }
    catch (DbUpdateException e)
    {
        Console.WriteLine("failed: " + e.InnerException!.Message);
    }
}

using var check = db.CreateContext();
Console.WriteLine($"stock sum {check.Products.Sum(p => p.Stock)}");
```

```text
failed: SQLite Error 19: 'FOREIGN KEY constraint failed'.
stock sum 152
```

The bulk command `ExecuteUpdate` zeroed the stock, then `SaveChanges` failed on the foreign key, `Commit` was not called, and leaving the block rolled the transaction back. The stock sum `152` equals the original (10 + 0 + 7 + 30 + 5 + 100): the zeroing was cancelled. Without an explicit transaction `ExecuteUpdate` runs at once and cannot be rolled back together with `SaveChanges`.

## Bulk commands and SaveChanges together

This is where an explicit transaction is valuable: `ExecuteUpdate` and a change of a tracked entity become one atomic operation. `BulkAndTrackedTogether` changes the price of `Robot` with a bulk command, zeroes the stock of `Chess` through the tracker and finally commits or rolls back:

```csharp
Console.WriteLine(Explicit.BulkAndTrackedTogether(db, commit: true));
Console.WriteLine(Explicit.BulkAndTrackedTogether(db, commit: false));
```

```text
(1.0, 0)
(25.0, 5)
```

With `Commit` the price is `1` and the stock `0`; with `Rollback` the old `25` and `5`: the cancellation covered both the bulk command and the entity save.

## Savepoints

A **savepoint** is a mark inside a transaction to which you can return without cancelling the whole transaction. The method `Savepoint` creates a point after the product `Keep`, adds `Drop`, rolls back to the point and commits the rest:

```text
Keep
```

Only `Keep` remains: everything after the point is cancelled, everything before it is committed. Savepoints are for optional steps whose failure can be survived. The method `SharedTransaction` shows something else: two contexts on one connection take part in one transaction through `UseTransaction`, and the second context sees the first one's data (`(1, 0)`: one row is visible inside, and after `Rollback` it is gone). More in [advanced](advanced.en.md).

## Where to draw the transaction boundary

A transaction should cover exactly the business operation that must be atomic and nothing extra. A good boundary is one use case: "place an order" (check the stock, decrease it, create the order). A bad boundary is a whole HTTP request or a user's whole working day: while a transaction is open, the database holds locks on the changed rows and other operations wait. Inside a transaction, avoid calling external services, sending e-mails and waiting for input: they cannot be rolled back together with the database, and the waiting time stretches the locks. First prepare the data and call external systems, then open the transaction quickly, run the steps and commit. For long processes (a form filled in over minutes) use optimistic concurrency from [module 09](../09-concurrency/basics.en.md) instead of a long transaction.

## When to use

| Scenario | What to take |
|---|---|
| One save (add an order with lines) | the implicit transaction of `SaveChanges`: nothing to write |
| Several `SaveChanges` as one operation | `BeginTransaction` + `Commit` |
| A bulk command and entity changes together | an explicit transaction |
| Some steps may be skipped on error | savepoints |
| Two contexts must work atomically | `UseTransaction` on a shared connection |
| The operation spans several databases or services | not a database transaction: distributed schemes (outbox, saga) |

| Criterion | Implicit (`SaveChanges`) | Explicit (`BeginTransaction`) | `TransactionScope` |
|---|---|---|---|
| What it covers | one save | any number of steps | any number of steps, including different connections |
| Code | none | `using`, `Commit` | `using`, `Complete()` |
| Cost | minimal | small | higher (may become distributed) |
| When to take | by default | several steps in one database | old code, several resources |

The subtleties of isolation levels and locks are in [advanced](advanced.en.md) and in the database materials: [PostgreSQL](../../../postgresql/overview.en.md), [Microsoft SQL Server](../../../mssql/overview.en.md). Atomicity across services is a topic of [system design](../../../system-design/overview.en.md).

## Try it yourself

<details>
<summary>1. What does <code>Explicit.RollbackUndoesBoth</code> return if <code>transaction.Rollback()</code> is replaced by <code>transaction.Commit()</code>?</summary>

`(8, 8)`: the commit makes both added products visible to a new context.

</details>

<details>
<summary>2. Is an explicit transaction needed to add an order together with three lines?</summary>

No. The order graph is saved with one `SaveChanges`, which already runs in a transaction: either the order with its lines or nothing.

</details>

<details>
<summary>3. What stays in the database if an exception happens in an explicit transaction before <code>Commit()</code> and there is no handler?</summary>

Nothing from this transaction: it is rolled back when the `using` is left. The context is left in an odd state (it still holds unsaved entities), so after an error a new context is usually created.

</details>

## Common beginner mistakes

- ❌ Forget `Commit` → ✅ without it the transaction is rolled back on `Dispose` and the changes are not saved.
- ❌ Wrap a single `SaveChanges` in `BeginTransaction` → ✅ it is already atomic.
- ❌ Keep a transaction open during an HTTP call or while waiting for a user → ✅ keep it short: it holds locks.
- ❌ Call `ExecuteUpdate` outside a transaction and expect a rollback together with `SaveChanges` → ✅ open an explicit transaction.
- ❌ Keep using the context after a failed transaction → ✅ create a new one.

## Summary

- A transaction runs several operations as one: `Commit` makes all permanent, `Rollback` cancels all.
- A single `SaveChanges` is already atomic; an explicit transaction is needed for several steps, including bulk commands.
- Leaving a block without `Commit` rolls the transaction back.
- A savepoint rolls back a part of a transaction; `UseTransaction` shares a transaction between contexts.
- Transactions must be short: they hold locks.

**Next:** so far the model has been described with properties and relationships. How to describe composite values (owned types), convert a type on write (value converters) and store data without a property in the class (shadow properties) is in [advanced modeling](../11-advanced-modeling/basics.en.md).

## Related materials

- [Module overview](overview.en.md)
- Next level: [advanced](advanced.en.md): savepoints, isolation, retry strategies
- Before: [09 · Concurrency](../09-concurrency/basics.en.md)
- Next module: [11 · Advanced modeling](../11-advanced-modeling/basics.en.md)
- [C# · EF Core, basics](../../../csharp/modules/15-ef-core/basics.en.md)
- [PostgreSQL: transactions and isolation](../../../postgresql/overview.en.md)
- [Microsoft SQL Server: transactions and isolation](../../../mssql/overview.en.md)

## Sources

- [Using Transactions](https://learn.microsoft.com/en-us/ef/core/saving/transactions)
- [Saving Data: Basic](https://learn.microsoft.com/en-us/ef/core/saving/basic)
