---
title: "Concurrency: basics"
lang: en
track: entity-framework-core
kind: module
doc: basics
slug: 09-concurrency
part: 2
tags: [ef-core, concurrency, optimistic-concurrency, concurrency-token, rowversion]
versions: "EF Core 11.0, .NET 11"
status: draft
updated: 2026-12-15
---

# Concurrency: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on [saving data](../04-saving-data/basics.en.md). Code: [Bank.cs](code/Examples/Bank.cs), [Ex02_Conflict.cs](code/Examples/Ex02_Conflict.cs).

## The lost update

Two users opened the same account with balance 100. The first added 10, the second added 20. Without protection the second `UPDATE` writes `120` and overwrites the first change: the right total is 130.

## The concurrency token

```csharp
modelBuilder.Entity<Account>().Property(a => a.Balance).IsConcurrencyToken();
// or [ConcurrencyCheck] on the property
```

EF Core remembers the original value of the token and adds it to the condition of `UPDATE`/`DELETE`:

```sql
UPDATE "Accounts" SET "Balance" = @p0
WHERE "Id" = @p1 AND "Balance" = @p2
```

If the row has already changed, the condition does not match, 0 rows are affected, and EF Core throws.

## A conflict in practice

```csharp
Account a1 = first.Accounts.Single(a => a.Owner == "Ada");    // 100
Account a2 = second.Accounts.Single(a => a.Owner == "Ada");   // 100
a1.Balance += 10; first.SaveChanges();                        // 110
a2.Balance += 20; second.SaveChanges();                       // DbUpdateConcurrencyException
```

Result: an exception, the database keeps `110` — nothing is silently lost. The token is checked in the `WHERE` of **any** update of the row: even if the second author changed only `Note`, the conflict still occurs (checked: `failed == true`, the note was not saved).

## What to do with the exception

At minimum — tell the user "the data changed, reload" and reload: `e.Entries.Single().Reload()`. Strategies in more detail are in the [advanced theory](advanced.en.md).

## Common mistakes

- ❌ Forgetting the token and getting lost updates → ✅ put it on changeable data.
- ❌ Catching the exception and repeating the write "as is" → ✅ decide whose data wins.
- ❌ Assuming the token protects only the changed column → ✅ it is checked on any `UPDATE` of the row.

## Related materials

- [Overview](overview.en.md), [advanced](advanced.en.md), [expert](expert.en.md)
- [C# · EF Core, basics](../../../csharp/modules/15-ef-core/basics.en.md)
- [C# · Concurrency (threads and synchronization)](../../../csharp/modules/18-concurrency/overview.en.md)

## Sources

- [Handling Concurrency Conflicts](https://learn.microsoft.com/en-us/ef/core/saving/concurrency)
- [Concurrency Tokens](https://learn.microsoft.com/en-us/ef/core/modeling/concurrency)
