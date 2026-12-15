---
title: "Transactions: expert"
lang: en
track: entity-framework-core
kind: module
doc: expert
slug: 10-transactions
part: 2
tags: [ef-core, transactions, savepoint, isolation-level, execution-strategy]
versions: "EF Core 11.0, .NET 11"
status: draft
updated: 2026-12-15
---

# Transactions: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Code: [Ex04_Strategy.cs](code/Examples/Ex04_Strategy.cs).

## Under the hood

- **The implicit transaction.** `SaveChanges` through `IRelationalConnection` opens a transaction if there are several commands (or always, per `AutoTransactionBehavior`), runs the batches, then commits. If there is already a `CurrentTransaction`, it uses it.
- **The execution strategy.** `IExecutionStrategy` wraps an action in a loop: `Execute(() => ...)` calls the delegate, and on an exception that `ShouldRetryOn` considers transient it waits and repeats until `maxRetryCount` is exhausted; then it throws `RetryLimitExceededException`. By default SQLite has `NonRetryingExecutionStrategy` (checked); for SQL Server it is enabled explicitly with `EnableRetryOnFailure()`.
- **Why the whole unit is repeated.** If the failure came on `Commit`, it is unknown whether the changes were applied. So the delegate must contain the whole transaction and be repeatable.
- **Why `Clear` on a retry.** The context keeps the states of the previous attempt: after the rollback the database "forgot" the insert and the tracker did not, and the next attempt hits an identity conflict (see the gotchas).
- **`TransactionScope`.** Supported at the level of the provider's ADO.NET: the connection enlists in an ambient transaction; works for SQL Server, depends on the implementation for other providers. Distributed transactions in .NET Core are limited.

## Reference

| API | What it does |
|---|---|
| `Database.BeginTransaction([isolation])` | an explicit transaction |
| `IDbContextTransaction.Commit/Rollback` | finishing |
| `CreateSavepoint` / `RollbackToSavepoint` / `ReleaseSavepoint` | savepoints |
| `Database.UseTransaction(dbTransaction)` | join someone else's |
| `Database.CurrentTransaction` | the current transaction or `null` |
| `Database.AutoTransactionBehavior` | `WhenNeeded` / `Always` / `Never` |
| `Database.CreateExecutionStrategy()` | an execution strategy |
| `EnableRetryOnFailure(...)` | turn on retries (SQL Server, Npgsql) |
| `ExecutionStrategy.ShouldRetryOn(ex)` | which errors are transient |
| `ExecutionStrategy.Execute / ExecuteAsync` | run a unit with retries |
| `RetryLimitExceededException` | retries exhausted |

## Gotchas

### Gotcha 1. A retry with a "dirty" tracker

The second attempt with the same context without `ChangeTracker.Clear()` fails: the first insert got key 7, the rollback returned the counter, the new insert gets 7 again — an identity conflict: `DbUpdateException` with an inner `InvalidOperationException` (checked). The fix is `Clear()` at the start of the unit or a new context per attempt.

### Gotcha 2. An explicit transaction outside `Execute` with retries enabled

If the strategy retries, `BeginTransaction` **must** be inside the `Execute` delegate, otherwise with retries enabled EF Core throws `InvalidOperationException` ("the strategy does not support user-initiated transactions").

> ⚠️ Проверить: the exception for a transaction outside `Execute` is described from the documentation and was not reproduced in the examples (on SQLite the strategy does not retry).

### Gotcha 3. Side effects inside a repeatable unit

Sending an email or calling an API inside the delegate happens several times. Move them out or make them idempotent.

### Gotcha 4. `AutoTransactionBehavior.Never`

An error on the second of two objects leaves the first in the database (checked: `1`). Without an explicit transaction you lose the atomicity of `SaveChanges`.

### Gotcha 5. An unknown outcome when `Commit` fails

A dropped connection during the commit does not say whether the transaction was applied. A repeatable unit must be idempotent or check the result.

### Gotcha 6. Non-transient errors are not retried

`InvalidOperationException` causes no retries: one attempt (checked). The list of transient errors is set by `ShouldRetryOn`; the limit is `RetryLimitExceededException` after 4 attempts (the first + 3 retries, checked).

## Code review checklist

- [ ] An explicit transaction exists where a chain of steps must be atomic, and is not around a single `SaveChanges`.
- [ ] `Commit` is at the end of the success path; the transaction is short, with no external calls inside.
- [ ] `AutoTransactionBehavior.Never` is not used without an explicit transaction.
- [ ] A repeatable unit inside `Execute` starts with `ChangeTracker.Clear()` and has no side effects.
- [ ] The isolation level is chosen deliberately and tested on the real database.

## Trade-offs and alternatives

| Approach | Pro | Con |
|---|---|---|
| The implicit transaction | nothing to write | only one `SaveChanges` |
| An explicit transaction | atomicity of several steps | longer locks |
| An execution strategy | resilience to transient failures | repeatable code, no user transactions outside `Execute` |
| `TransactionScope` | the ambient model | depends on the provider, distributed ones limited |
| Saga / compensations | between services | complexity |

## Interview questions

**1. Is `SaveChanges` atomic?**

<details><summary>Answer</summary>

Yes: it runs in a transaction; on an error everything is rolled back (checked: not a single record).

</details>

**2. When is an explicit transaction needed?**

<details><summary>Answer</summary>

When a chain must be atomic: several `SaveChanges`, `ExecuteUpdate`, raw SQL.

</details>

**3. What happens if you leave `using` without `Commit`?**

<details><summary>Answer</summary>

The transaction rolls back on `Dispose` (checked: 6 products).

</details>

**4. What is a savepoint?**

<details><summary>Answer</summary>

A mark inside a transaction you can roll back to without undoing earlier work (`CreateSavepoint`/`RollbackToSavepoint`).

</details>

**5. (Trick) `AutoTransactionBehavior.Never` and an error on the second object — what is in the database?**

<details><summary>Answer</summary>

The first object is saved (checked: `1`): atomicity is lost.

</details>

**6. How do you share a transaction between two contexts?**

<details><summary>Answer</summary>

One connection and `UseTransaction(dbTransaction)` on the second context.

</details>

**7. What is an execution strategy and why is it needed?**

<details><summary>Answer</summary>

An object that repeats a whole unit of work on transient failures; needed for cloud databases.

</details>

**8. (Trick) Why must a repeatable unit start with `ChangeTracker.Clear()`?**

<details><summary>Answer</summary>

Otherwise the tracker holds the state of the cancelled attempt and the second insert hits an identity conflict (checked).

</details>

**9. How many times does the delegate run with `maxRetryCount: 3` if it always throws a transient error?**

<details><summary>Answer</summary>

4 times, then `RetryLimitExceededException` (checked).

</details>

**10. Are non-transient errors retried?**

<details><summary>Answer</summary>

No: one attempt and the original exception (checked).

</details>

**11. Which isolation levels do you know and what does `Serializable` give?**

<details><summary>Answer</summary>

`ReadUncommitted`, `ReadCommitted`, `RepeatableRead`, `Serializable`, `Snapshot`; `Serializable` rules out anomalies at the price of locks or retries. Support depends on the database.

</details>

## Cheat sheet

```text
SaveChanges                 already atomic
BeginTransaction/Commit     several steps; without Commit — rollback
Savepoint                   rolls back a part
UseTransaction              a shared transaction (one connection)
ExecutionStrategy.Execute   repeats the whole unit; Clear() at the start
AutoTransactionBehavior     Never — a partial result
```

## Related materials

- [Overview](overview.en.md), [basics](basics.en.md), [advanced](advanced.en.md)
- [C# · EF Core, expert](../../../csharp/modules/15-ef-core/expert.en.md)
- [PostgreSQL — transactions and isolation](../../../postgresql/overview.en.md)
- [Microsoft SQL Server — transactions and isolation](../../../mssql/overview.en.md)

## Sources

- [Connection Resiliency](https://learn.microsoft.com/en-us/ef/core/miscellaneous/connection-resiliency)
- [Using Transactions](https://learn.microsoft.com/en-us/ef/core/saving/transactions)
- [Isolation levels](https://learn.microsoft.com/en-us/dotnet/api/system.data.isolationlevel)
