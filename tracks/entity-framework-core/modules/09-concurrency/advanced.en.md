---
title: "Concurrency: advanced"
lang: en
track: entity-framework-core
kind: module
doc: advanced
slug: 09-concurrency
part: 2
tags: [ef-core, concurrency, optimistic-concurrency, concurrency-token, rowversion]
versions: "EF Core 11.0, .NET 11"
status: draft
updated: 2026-12-15
---

# Concurrency: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Code: [Ex03_Resolution.cs](code/Examples/Ex03_Resolution.cs).

The exception has `Entries` — the entities in conflict. Three sets of values are available for each: `CurrentValues` (yours), `OriginalValues` (what you read) and `GetDatabaseValues()` (what is there now; `null` if the row was deleted).

## Database wins

Give up your edits and take the fresh data:

```csharp
catch (DbUpdateConcurrencyException e) { e.Entries.Single().Reload(); }
```

The balance became `110` (the competitor's value), the `+20` edit is lost by the developer's decision.

## Client wins

Accept the database values as the originals and write your own:

```csharp
var entry = e.Entries.Single();
entry.OriginalValues.SetValues(entry.GetDatabaseValues()!);
context.SaveChanges();   // our value wins: 500
```

Fits when the user knowingly overwrites the data.

## Merge with a retry

For numbers and accumulating values — apply your difference to the current database value:

```csharp
decimal original = (decimal)entry.OriginalValues["Balance"]!;   // 100
decimal current  = (decimal)entry.GetDatabaseValues()!["Balance"]!;   // 110
decimal mine     = (decimal)entry.CurrentValues["Balance"]!;   // 120
entry.OriginalValues.SetValues(entry.GetDatabaseValues()!);
entry.CurrentValues["Balance"] = current + (mine - original);   // 130
```

Result: `130`, it took 2 attempts. Always limit the number of retries (3 in the example): otherwise with constant conflicts the loop never ends.

## Retry from scratch

Another approach is to repeat the whole operation in a new context: read, apply the business rule, write. It is simpler when the rule depends on several fields (in exercise 2: withdrawal with a retry, result `(95, 2)`).

## Atomic changes instead of conflicts

If arithmetic matters (a counter, a stock), let the database compute:

```csharp
context.Accounts.Where(a => a.Owner == "Ada")
    .ExecuteUpdate(s => s.SetProperty(a => a.Balance, a => a.Balance + 10));
```

Two consecutive calls gave `120`: read-modify-write happens in one command, there is no conflict. But validation rules (the balance must not go negative) have to be expressed in `Where` or a database constraint.

## Best practices

- A token on everything users edit in parallel.
- For accumulating numbers — an atomic `ExecuteUpdate`.
- Limit retries and log conflicts.
- In an API return `409 Conflict` or `412` with a version, not 500.

## Common mistakes

- ❌ An endless retry loop → ✅ limit attempts.
- ❌ Overwriting data without the user knowing → ✅ show the differences and ask.
- ❌ Using `Reload` inside `catch` without telling anyone → ✅ refresh the UI.

## Related materials

- [Overview](overview.en.md), [basics](basics.en.md), [expert](expert.en.md)
- [C# · EF Core, advanced](../../../csharp/modules/15-ef-core/advanced.en.md)
- [C# · Concurrency (threads and synchronization)](../../../csharp/modules/18-concurrency/overview.en.md)

## Sources

- [Handling Concurrency Conflicts](https://learn.microsoft.com/en-us/ef/core/saving/concurrency)
- [ExecuteUpdate and ExecuteDelete](https://learn.microsoft.com/en-us/ef/core/saving/execute-insert-update-delete)
- [Concurrency Tokens](https://learn.microsoft.com/en-us/ef/core/modeling/concurrency)
