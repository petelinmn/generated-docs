---
title: "Transactions: advanced"
lang: en
track: entity-framework-core
kind: module
doc: advanced
slug: 10-transactions
part: 2
tags: [ef-core, transactions, savepoint, isolation-level, execution-strategy]
versions: "EF Core 11.0, .NET 11"
status: draft
updated: 2026-12-15
---

# Transactions: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Code: [Ex02_Explicit.cs](code/Examples/Ex02_Explicit.cs), [Ex03_Behavior.cs](code/Examples/Ex03_Behavior.cs).

## Savepoints

```csharp
transaction.CreateSavepoint("after-keep");
// ... more work ...
transaction.RollbackToSavepoint("after-keep");
```

Only the part after the point is rolled back: in the example `Keep` stayed, `Drop` did not. EF Core itself uses savepoints inside `SaveChanges` when it is called in an already open transaction. Not all providers support savepoints (SQLite and SQL Server do).

## A shared transaction for two contexts

```csharp
second.Database.UseTransaction(transaction.GetDbTransaction());
```

Both contexts must work on one connection. The second context sees the first one's uncommitted data: `Count(p => p.Name == "Shared") == 1`, and after the first one rolls back nothing is left (checked).

## AutoTransactionBehavior

| Value | Behavior |
|---|---|
| `WhenNeeded` (default) | `SaveChanges` opens a transaction if there is more than one command |
| `Always` | always |
| `Never` | never: commands run one by one |

Example: we save `Good` and `Bad` (an invalid category). By default — `DbUpdateException` and **0** added. With `Never` — the exception and **1** added: `Good` stayed in the database. Turn the automatic transaction off only together with an explicit one.

## CurrentTransaction

`Database.CurrentTransaction` is `null` outside a transaction, an object inside: `(False, True, False)`. Helps in helper methods: "open a transaction if there is none yet".

## Isolation levels

```csharp
context.Database.BeginTransaction(IsolationLevel.Serializable);
```

In the example all three levels (`Serializable`, `ReadCommitted`, `ReadUncommitted`) were requested without an error: SQLite accepts the request, but the real semantics are decided by the database. In SQL Server and PostgreSQL the levels work differently: details in the articles about [PostgreSQL](../../../postgresql/overview.en.md) and [SQL Server](../../../mssql/overview.en.md).

> ⚠️ Проверить: how exactly SQLite applies `ReadCommitted`/`ReadUncommitted` (raising to `Serializable`) is described from the provider's documentation.

## Best practices

- A transaction is short: no I/O inside.
- One transaction per unit of work, boundaries at the service level.
- `Commit` only after all steps succeed.
- For concurrent changes combine a transaction with [tokens](../09-concurrency/basics.en.md).

## Common mistakes

- ❌ `AutoTransactionBehavior.Never` "for speed" → ✅ a partial result on an error.
- ❌ A shared transaction for contexts on different connections → ✅ you need `TransactionScope` or one connection.
- ❌ Expecting identical isolation on different databases → ✅ read the provider's documentation.

## Related materials

- [Overview](overview.en.md), [basics](basics.en.md), [expert](expert.en.md)
- [C# · EF Core, advanced](../../../csharp/modules/15-ef-core/advanced.en.md)
- [PostgreSQL — transactions and isolation](../../../postgresql/overview.en.md)
- [Microsoft SQL Server — transactions and isolation](../../../mssql/overview.en.md)

## Sources

- [Using Transactions](https://learn.microsoft.com/en-us/ef/core/saving/transactions)
- [Connection Resiliency](https://learn.microsoft.com/en-us/ef/core/miscellaneous/connection-resiliency)
