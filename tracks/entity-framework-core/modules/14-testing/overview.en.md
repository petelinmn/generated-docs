---
title: "Testing EF Core code"
lang: en
track: entity-framework-core
kind: module
doc: overview
slug: 14-testing
part: 3
levels: [1, 2, 3, 4, 5, 6]
tags: [ef-core, testing, sqlite-in-memory, inmemory-provider, testcontainers, test-isolation, timeprovider]
versions: "EF Core 11.0, .NET 11"
status: draft
updated: 2026-12-15
---

# Testing EF Core code

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Code that works with EF Core must be tested on a database that behaves like a real one. The InMemory provider does not: it does not check unique indexes, foreign keys or transactions. SQLite in-memory is closer to reality and works without Docker; to check the behavior of a specific database you take a container. The rest is test isolation, controlled time and checking the number of commands.

## Key ideas

- **InMemory is not a database:** unique indexes, foreign keys, transactions and raw SQL do not work in it.
- **SQLite in-memory** is a fast compromise: a real relational provider, one open `SqliteConnection`.
- **A container with the same database** (Testcontainers) checks what SQLite cannot.
- **Isolation:** a new database per test, a transaction rollback or a cleanup between tests.
- **Time is a dependency:** `TimeProvider` instead of `DateTime.UtcNow`.
- **A command-count guard test** catches the return of N+1.
- **Do not mock `DbSet`:** LINQ queries cannot be verified on a mock.

## Minimal example

```csharp
using var connection = new SqliteConnection("DataSource=:memory:");
connection.Open();                       // the database lives while the connection is open
var options = new DbContextOptionsBuilder<BlogContext>().UseSqlite(connection).Options;
using var context = new BlogContext(options);
context.Database.EnsureCreated();
```

## When to use and when not

- ✅ Tests of services and queries on SQLite in-memory: fast and with no infrastructure.
- ✅ A container with the production database for anything that depends on its dialect.
- ❌ InMemory as a "test database": it lets through violations that a real one catches.
- ❌ A mock of `DbSet<T>`: it checks your idea of the query, not the query.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | InMemory versus SQLite, what InMemory does not check |
| [2. Advanced](advanced.en.md) | `TimeProvider`, a transaction rollback, a command-count guard test |
| [3. Expert](expert.en.md) | isolation strategies, containers, gotchas, interview questions, a code review checklist |
| [4. Self-check](quiz.en.md) | a quiz and [exercises](exercises.en.md) |
| [5. Runnable examples](code/) | `code/Examples/` and `code/Solutions/` |
| [6. Tests](code/) | `code/Tests/` — `dotnet test` in the `code/` folder |

## Related materials

- Next: [15 · Internals](../15-internals/overview.en.md)
- Previous module: [Performance](../13-performance/overview.en.md)
- [Testing](../../../testing/overview.en.md)
- [Track glossary](../../glossary.en.md)
- [10 · Testing (SQLAlchemy)](../../../sqlalchemy/modules/10-testing/overview.en.md)
