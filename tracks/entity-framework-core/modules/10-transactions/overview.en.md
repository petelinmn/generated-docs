---
title: "Transactions"
lang: en
track: entity-framework-core
kind: module
doc: overview
slug: 10-transactions
part: 2
levels: [1, 2, 3, 4, 5, 6]
tags: [ef-core, transactions, savepoint, isolation-level, execution-strategy]
versions: "EF Core 11.0, .NET 11"
status: draft
updated: 2026-12-15
---

# Transactions

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Every `SaveChanges` already runs in a transaction. An explicit transaction (`BeginTransaction`) is needed when one atomic unit includes several `SaveChanges`, `ExecuteUpdate` or raw SQL. For cloud databases an execution strategy is added: it repeats the whole unit of work on transient failures.

## Key ideas

- **The implicit transaction:** one `SaveChanges` — all or nothing.
- **Explicit:** `BeginTransaction()`, then `Commit()` or `Rollback()`; without `Commit` a `Dispose` rolls back.
- **Savepoints:** `CreateSavepoint` / `RollbackToSavepoint`.
- **A shared transaction:** `UseTransaction` for two contexts on one connection.
- **Isolation levels:** `BeginTransaction(IsolationLevel...)`; support depends on the database.
- **An execution strategy:** `CreateExecutionStrategy().Execute(...)` repeats the whole unit on transient errors.
- **`AutoTransactionBehavior`:** the implicit transaction can be turned off, but then a partial result is possible.

## Minimal example

```csharp
using var tx = context.Database.BeginTransaction();
context.Products.Add(a); context.SaveChanges();
context.Products.Where(p => p.Stock == 0).ExecuteDelete();
tx.Commit();   // both steps or neither
```

## When to use and when not

- ✅ An explicit transaction — several steps that must be atomic.
- ✅ An execution strategy — cloud databases with transient failures.
- ❌ An explicit transaction around one `SaveChanges`: it is already atomic.
- ❌ Long transactions with calls to external services: locks and timeouts.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | implicit and explicit transactions, rollback, `Commit` |
| [2. Advanced](advanced.en.md) | savepoints, a shared transaction, isolation, `AutoTransactionBehavior` |
| [3. Expert](expert.en.md) | execution strategies, retry gotchas, `TransactionScope`, interview questions |
| [4. Self-check](quiz.en.md) | a quiz and [exercises](exercises.en.md) |
| [5. Runnable examples](code/) | `code/Examples/` and `code/Solutions/` |
| [6. Tests](code/) | `code/Tests/` — `dotnet test` in the `code/` folder |

## Related materials

- Next: [11 · Advanced modeling](../11-advanced-modeling/overview.en.md)
- Previous module: [Concurrency](../09-concurrency/overview.en.md)
- [PostgreSQL — transactions and isolation](../../../postgresql/overview.en.md)
- [Microsoft SQL Server — transactions and isolation](../../../mssql/overview.en.md)
- [Patterns and architecture](../17-patterns-and-architecture/overview.en.md): Unit of Work, repository, events after the commit
- [Track glossary](../../glossary.en.md)
