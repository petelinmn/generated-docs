---
title: "Testing EF Core code: basics"
lang: en
track: entity-framework-core
kind: module
doc: basics
slug: 14-testing
part: 3
tags: [ef-core, testing, sqlite-in-memory, inmemory-provider, testcontainers, test-isolation, timeprovider]
versions: "EF Core 11.0, .NET 11"
status: draft
updated: 2026-12-15
---

# Testing EF Core code: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Code: [Ex02_InMemoryVsSqlite.cs](code/Examples/Ex02_InMemoryVsSqlite.cs). The model is a blog of two entities: `User` with a unique `Email` and `Post` linked to it by a foreign key.

## What to test and on what

Code that uses EF Core depends on the database: constraints, types, order, transactions. A test on a "fake" database checks fake behavior. Three options, from simple to accurate:

| Option | Speed | What it checks |
|---|---|---|
| The InMemory provider | the highest | only LINQ over a collection, nothing relational |
| SQLite in-memory | high | real constraints, SQL, transactions — but the SQLite dialect |
| A container with the production database | lower | the behavior of exactly your database |

## The InMemory provider does not check constraints

Checked on the blog model (`UniqueIndex`, `ForeignKey`, `RelationalFeatures`):

```csharp
// InMemory: both users with the same e-mail are saved
memory.Users.AddRange(new User { Email = "a@x" }, new User { Email = "a@x" });
memory.SaveChanges();            // no exception, memory.Users.Count() == 2

// SQLite: the unique index rejects the duplicate
sqlite.Users.AddRange(new User { Email = "a@x" }, new User { Email = "a@x" });
sqlite.SaveChanges();            // DbUpdateException
```

Run results:

| Check | InMemory | SQLite |
|---|---|---|
| Unique index, a duplicate | 2 rows saved | `DbUpdateException` |
| A foreign key to a missing row | 1 row saved | `DbUpdateException` |
| `Database.ExecuteSqlRaw("SELECT 1")` | `InvalidOperationException` | works |
| `Database.BeginTransaction()` | `InvalidOperationException` | works |

The conclusion: a test on InMemory is green while production has an error. The EF Core documentation explicitly does not recommend InMemory for tests where database behavior matters.

## SQLite in-memory

An in-memory database lives while the connection is open. Open one `SqliteConnection` and pass it to `UseSqlite(connection)` — then every new context sees the same data:

```csharp
var connection = new SqliteConnection("DataSource=:memory:");
connection.Open();
var options = new DbContextOptionsBuilder<BlogContext>().UseSqlite(connection).Options;
using (var context = new BlogContext(options)) context.Database.EnsureCreated();
```

In the example code this is the class `Mem<TContext>` ([Mem.cs](code/Examples/Mem.cs)). Close the connection and the database is gone, so each test gets a clean database for free.

## Do not mock DbSet

A mock of `DbSet<T>` cannot be checked for correctness: LINQ over an in-memory list runs differently from SQL (string case, `null`, order, translation). A query that does not translate to SQL passes on the mock and fails in production. You can mock a repository wrapper at the service level, but check the query itself on a database.

## Related materials

- [Advanced level](advanced.en.md): time, a transaction rollback, a guard test.
- [Transactions](../10-transactions/basics.en.md), [raw SQL](../12-raw-sql/basics.en.md).
- [Testing](../../../testing/overview.en.md).

## Sources

See the list below.

## Related materials

- [Overview](overview.en.md), [advanced](advanced.en.md), [expert](expert.en.md)
- [C# · EF Core, basics](../../../csharp/modules/15-ef-core/basics.en.md)
- [Testing](../../../testing/overview.en.md)

## Sources

- [Testing EF Core Applications](https://learn.microsoft.com/en-us/ef/core/testing/)
- [Choosing a testing strategy](https://learn.microsoft.com/en-us/ef/core/testing/choosing-a-testing-strategy)
