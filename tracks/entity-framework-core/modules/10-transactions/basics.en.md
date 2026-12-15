---
title: "Transactions: basics"
lang: en
track: entity-framework-core
kind: module
doc: basics
slug: 10-transactions
part: 2
tags: [ef-core, transactions, savepoint, isolation-level, execution-strategy]
versions: "EF Core 11.0, .NET 11"
status: draft
updated: 2026-12-15
---

# Transactions: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on [saving data](../04-saving-data/basics.en.md). Code: [Ex02_Explicit.cs](code/Examples/Ex02_Explicit.cs).

## The implicit transaction

One call of `SaveChanges()` runs all commands in one transaction: all or none (checked in [saving data](../04-saving-data/advanced.en.md)). For a single operation this is enough.

## An explicit transaction

It is needed when several steps must be atomic: several `SaveChanges`, `ExecuteUpdate`, `ExecuteSql`.

```csharp
using var transaction = context.Database.BeginTransaction();
context.Products.Add(new Product { Name = "A", CategoryId = 1 });
context.SaveChanges();
context.Products.Add(new Product { Name = "B", CategoryId = 1 });
context.SaveChanges();
transaction.Commit();     // or transaction.Rollback()
```

Results of runs:

- inside the transaction the database shows 8 products, after `Rollback` — 6 again: **both** `SaveChanges` were undone;
- after `Commit` — 8;
- leaving without `Commit` (`Dispose`) rolls the transaction back: 6.

A habit: `using var transaction`, `Commit()` at the very end of the success path.

## Mixing ExecuteUpdate and SaveChanges

```csharp
using var tx = context.Database.BeginTransaction();
context.Products.Where(p => p.Name == "Robot").ExecuteUpdate(s => s.SetProperty(p => p.Price, 1m));
chess.Stock = 0;
context.SaveChanges();
tx.Commit();
```

With `Commit`: price `1`, stock `0`. With `Rollback`: price `25`, stock `5` — the undo covered both the bulk command and saving the entities. Without an explicit transaction `ExecuteUpdate` runs at once and is not rolled back together with `SaveChanges` ([saving data](../04-saving-data/advanced.en.md)).

## Common mistakes

- ❌ Forgetting `Commit` → ✅ the transaction rolls back on `Dispose`.
- ❌ Wrapping one `SaveChanges` in `BeginTransaction` → ✅ extra code.
- ❌ Keeping a transaction open during an HTTP call → ✅ keep it short.

## Related materials

- [Overview](overview.en.md), [advanced](advanced.en.md), [expert](expert.en.md)
- [C# · EF Core, basics](../../../csharp/modules/15-ef-core/basics.en.md)
- [PostgreSQL — transactions and isolation](../../../postgresql/overview.en.md)
- [Microsoft SQL Server — transactions and isolation](../../../mssql/overview.en.md)

## Sources

- [Using Transactions](https://learn.microsoft.com/en-us/ef/core/saving/transactions)
- [Saving Data: Basic](https://learn.microsoft.com/en-us/ef/core/saving/basic)
