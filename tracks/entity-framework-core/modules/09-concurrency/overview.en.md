---
title: "Concurrency"
lang: en
track: entity-framework-core
kind: module
doc: overview
slug: 09-concurrency
part: 2
levels: [1, 2, 3, 4, 5, 6]
tags: [ef-core, concurrency, optimistic-concurrency, concurrency-token, rowversion]
versions: "EF Core 11.0, .NET 11"
status: draft
updated: 2026-12-15
---

# Concurrency

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

When two users change one row, the second `UPDATE` may silently overwrite the first (a lost update). EF Core solves this optimistically: a property is marked as a concurrency token, its original value is added to the `WHERE`, and if the row changed, `SaveChanges` throws `DbUpdateConcurrencyException`.

## Key ideas

- **Optimistic approach:** no locks, the conflict is detected on write.
- **Concurrency token:** `IsConcurrencyToken()`, `[ConcurrencyCheck]`, `[Timestamp]`/`IsRowVersion()`.
- **The check in `WHERE`:** `... WHERE "Id" = @p1 AND "Balance" = @p2`; zero affected rows means a conflict.
- **The exception:** `DbUpdateConcurrencyException` with `Entries`.
- **Resolution:** database wins (`Reload`), client wins, merging values.
- **Atomic operations:** `ExecuteUpdate` with an expression in SQL knows no conflict.
- **The row may have been deleted:** a conflict is possible for `DELETE` too.

## Minimal example

```csharp
ada.Balance += 20;
try { context.SaveChanges(); }
catch (DbUpdateConcurrencyException e)
{
    e.Entries.Single().Reload();   // database wins
}
```

## When to use and when not

- ✅ Optimistic concurrency — when conflicts are rare (forms, profiles, orders).
- ✅ `ExecuteUpdate` with an expression — for counters and balances.
- ❌ Hot rows with constant conflicts: locks or a queue are needed.
- ❌ Ignoring the exception: a lost update is silent data corruption.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | the lost update, the token, `DbUpdateConcurrencyException` |
| [2. Advanced](advanced.en.md) | resolution strategies, retries, `ExecuteUpdate` |
| [3. Expert](expert.en.md) | the check SQL, `rowversion`, deleted rows, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | a quiz and [exercises](exercises.en.md) |
| [5. Runnable examples](code/) | `code/Examples/` and `code/Solutions/` |
| [6. Tests](code/) | `code/Tests/` — `dotnet test` in the `code/` folder |

## Related materials

- Next: [10 · Transactions](../10-transactions/overview.en.md)
- Previous module: [Change tracking](../08-change-tracking/overview.en.md)
- [C# · Concurrency (threads and synchronization)](../../../csharp/modules/18-concurrency/overview.en.md)
- [Track glossary](../../glossary.en.md)
- [12 · Concurrency (SQLAlchemy)](../../../sqlalchemy/modules/12-concurrency/overview.en.md)
