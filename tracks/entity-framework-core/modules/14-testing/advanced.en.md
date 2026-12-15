---
title: "Testing EF Core code: advanced"
lang: en
track: entity-framework-core
kind: module
doc: advanced
slug: 14-testing
part: 3
tags: [ef-core, testing, sqlite-in-memory, inmemory-provider, testcontainers, test-isolation, timeprovider]
versions: "EF Core 11.0, .NET 11"
status: draft
updated: 2026-12-15
---

# Testing EF Core code: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Code: [Ex03_TestPatterns.cs](code/Examples/Ex03_TestPatterns.cs).

## The service under test

```csharp
public class BlogService(BlogContext context, TimeProvider clock)
{
    public bool Register(string email) { /* false if the e-mail is taken */ }
    public Post Publish(string email, string title) { /* CreatedAt = clock.GetUtcNow() */ }
}
```

The context and the clock come from outside, so the test supplies its own. More on uniqueness is in [Ex03_TestPatterns.cs](code/Examples/Ex03_TestPatterns.cs): `Register` twice with one address returns `(true, false)` and leaves one row.

## Time as a dependency

`DateTime.UtcNow` in a service makes a test nondeterministic. Accept a `TimeProvider` and supply your own in the test:

```csharp
public sealed class FixedClock(DateTimeOffset now) : TimeProvider
{
    public override DateTimeOffset GetUtcNow() => now;
}
```

A test with `new DateTimeOffset(2026, 12, 15, 10, 0, 0, TimeSpan.Zero)` gets the same date from `Publish(...).CreatedAt` (checked). In production pass `TimeProvider.System`. For dates written to the database this is the main way to avoid flaky tests.

## Rolling back the transaction after a test

A fast way to isolate is to open a transaction and not commit it:

```csharp
using var transaction = context.Database.BeginTransaction();
new BlogService(context, TimeProvider.System).Register("ada@x");
int inside = context.Users.Count();   // 1
transaction.Rollback();
// a new context sees 0 rows
```

The result: `(1, 0)`. It works while the code under test does not commit a transaction itself or open its own (see [transactions](../10-transactions/basics.en.md)).

## A command-count guard test

A query per user (N+1) works correctly and passes ordinary tests, but is slow in production. A test can count commands through `LogTo` (as in [Mem.cs](code/Examples/Mem.cs)):

```csharp
// 3 users: the slow version and the fixed one
(4, 1)    // PostCountsSlow() sends 1 + 3 commands, PostCounts() sends 1
```

The test `Assert.Equal(1, commands)` fails if someone brings back a loop with queries. This is a cheap protection against a performance regression (see [performance](../13-performance/basics.en.md)).

## What to check in tests

| What | How |
|---|---|
| Rules and constraints | a real database, not InMemory |
| The query result | prepare data, check values, not the SQL text |
| The number of commands | a counter through `LogTo` |
| Time | `TimeProvider` |
| Concurrency | two contexts on one database |

## Related materials

- [Basic level](basics.en.md), [expert level](expert.en.md).
- [Concurrency](../09-concurrency/basics.en.md), [transactions](../10-transactions/basics.en.md).

## Sources

See the list below.

## Related materials

- [Overview](overview.en.md), [basics](basics.en.md), [expert](expert.en.md)
- [C# · EF Core, advanced](../../../csharp/modules/15-ef-core/advanced.en.md)
- [Testing](../../../testing/overview.en.md)

## Sources

- [Testing EF Core Applications](https://learn.microsoft.com/en-us/ef/core/testing/)
- [TimeProvider](https://learn.microsoft.com/en-us/dotnet/api/system.timeprovider)
