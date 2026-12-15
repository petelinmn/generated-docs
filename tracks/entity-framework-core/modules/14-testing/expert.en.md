---
title: "Testing EF Core code: expert"
lang: en
track: entity-framework-core
kind: module
doc: expert
slug: 14-testing
part: 3
tags: [ef-core, testing, sqlite-in-memory, inmemory-provider, testcontainers, test-isolation, timeprovider]
versions: "EF Core 11.0, .NET 11"
status: draft
updated: 2026-12-15
---

# Testing EF Core code: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Code: [Ex04_Isolation.cs](code/Examples/Ex04_Isolation.cs).

## Under the hood

**InMemory** is a separate non-relational provider: data is kept in in-memory structures, database constraints are not applied, no SQL is generated. So `ExecuteSqlRaw` and `BeginTransaction` are unavailable (checked: `InvalidOperationException`).

**SQLite in-memory** is a real relational provider: EF Core generates SQL, SQLite runs it and applies constraints. An in-memory database belongs to the connection: each new connection has its own empty one, so tests hold one open connection.

**A container.** Testcontainers starts a Docker container with the needed database, waits for readiness and gives back a connection string. The test gets the same database as production, at the price of startup time.

> ⚠️ Проверить: the Testcontainers example (`new PostgreSqlBuilder().Build()`, `StartAsync`, `GetConnectionString`) is described from the documentation and was not run in this module. By the track rules tests with a server database must be skipped without Docker.

## Three isolation strategies

Checked by a run ([Ex04_Isolation.cs](code/Examples/Ex04_Isolation.cs)):

| Strategy | Result | Condition |
|---|---|---|
| A new database per test | `0` leaked rows | costlier in time |
| A shared database + transaction rollback | the second test sees `0` | the code does not commit its own transaction |
| A shared database + cleanup | `0` with cleanup, `1` without | deletion order: child tables first |

Cleanup is done with `ExecuteDelete`: `context.Posts.ExecuteDelete()`, then `context.Users.ExecuteDelete()`. Real projects use a cleanup library (Respawn) for this: it builds the order from foreign keys itself.

## Reference

| Tool | What for |
|---|---|
| `UseInMemoryDatabase(name)` | only unit tests of pure LINQ |
| `UseSqlite(connection)` | fast integration tests |
| `EnsureCreated()` | create the schema from the model without migrations |
| `Database.Migrate()` | test the migrations themselves |
| `IDbContextFactory<T>` | a fresh context per operation in a test and in a service |
| `ChangeTracker.Clear()` | reset the tracker between "arrange" and "act" |
| `TimeProvider` | controlled time |
| Testcontainers | the production database in a container |

## Gotchas

### Gotcha 1. A green test on InMemory, a red production

A duplicate unique value and an orphan without a parent are saved (checked: `2` and `1` row). Constraints are checked only by a relational provider.

### Gotcha 2. The same context sees old data

If arrange and assert run in one context, the second query returns the tracked instance, not a fresh row. After an `ExecuteUpdate` from another context: `("old@x", "new@x")` — the tracked instance kept the old value, `AsNoTracking` saw the new one. Use a separate context for the check or `ChangeTracker.Clear()`.

### Gotcha 3. The SQLite dialect is not the production dialect

SQLite stores `decimal` as text and lacks some types and functions. A query with `DateTimeOffset` arithmetic or `ILike` may work differently on SQLite than on PostgreSQL. Check everything that depends on the dialect on the production database (see [raw SQL](../12-raw-sql/expert.en.md)).

### Gotcha 4. `EnsureCreated` does not check migrations

A test on `EnsureCreated` will not catch a broken migration. For that you need a separate test with `Migrate()` on an empty database (see [migrations](../06-migrations/expert.en.md)).

### Gotcha 5. A shared database and parallel tests

Tests that share one database and run in parallel interfere with each other. Give each test class its own database or turn off parallelism.

## Code review checklist

- [ ] Tests of queries and constraints run on a relational provider, not on InMemory.
- [ ] `DbSet<T>` is not mocked; you may mock the service boundary.
- [ ] Time comes through `TimeProvider`, not `DateTime.UtcNow`.
- [ ] Every test is isolated: its own database, a transaction rollback or a cleanup in the right order.
- [ ] Arrange and assert use different contexts or `ChangeTracker.Clear()` between them.
- [ ] There is a command-count test for critical queries.
- [ ] Everything dialect-dependent is checked on the production database (a container), and migrations by a test with `Migrate()`.

## Trade-offs and alternatives

| Approach | Pro | Con |
|---|---|---|
| InMemory | speed | does not check constraints |
| SQLite in-memory | fast and real | the SQLite dialect |
| A container | exact database behavior | Docker, startup time |
| A shared database + rollback | fast | cannot commit transactions |
| A database per test | full isolation | slower |
| A repository mock | fast unit tests | does not check queries |

## Interview questions

**1. Why should you not test on InMemory?**

<details><summary>Answer</summary>

It does not check unique indexes and foreign keys (a duplicate and an orphan are saved), does not support transactions or raw SQL. The test is green and production fails.

</details>

**2. How is SQLite in-memory better?**

<details><summary>Answer</summary>

It is a relational provider: constraints, transactions and SQL work for real, and without Docker and very fast.

</details>

**3. (Trick) Why does an SQLite in-memory database "disappear" between contexts?**

<details><summary>Answer</summary>

The database belongs to the connection. Each new connection is a new empty database. Open one connection and pass it to all contexts.

</details>

**4. Why not mock `DbSet<T>`?**

<details><summary>Answer</summary>

LINQ over a list runs differently from SQL: case, `null`, order, translation. A mock hides queries that do not translate.

</details>

**5. How do you make time in a test deterministic?**

<details><summary>Answer</summary>

Accept a `TimeProvider` and pass your own in the test (`FixedClock`); in production — `TimeProvider.System`.

</details>

**6. Name the test isolation strategies.**

<details><summary>Answer</summary>

A database per test; a shared database with a transaction rollback; a shared database with a cleanup between tests. Rollback does not fit if the code commits transactions itself.

</details>

**7. (Trick) Why did the check after `ExecuteUpdate` return the old value?**

<details><summary>Answer</summary>

The same context returned an already tracked instance. Check in a new context, through `AsNoTracking` or after `ChangeTracker.Clear()`.

</details>

**8. How do you protect a query from the return of N+1?**

<details><summary>Answer</summary>

A guard test that counts commands through `LogTo`: `(4, 1)` for the loop version and the fixed one.

</details>

**9. When is Testcontainers needed?**

<details><summary>Answer</summary>

When behavior depends on a specific database: types, functions, locks, `rowversion`, JSON, the SQL dialect.

</details>

**10. How do you test migrations?**

<details><summary>Answer</summary>

Apply `Database.Migrate()` to an empty database and check the schema; `EnsureCreated` does not use migrations.

</details>

**11. Why does the table cleanup order matter?**

<details><summary>Answer</summary>

Foreign keys: child rows (`Posts`) are deleted first, then parent ones (`Users`), otherwise the database rejects the deletion.

</details>

## Cheat sheet

```text
InMemory               no constraints, transactions, SQL — not for checking the database
UseSqlite(connection)  one open SqliteConnection per database
Mem<TContext>          helper: a database per test
TimeProvider           FixedClock in a test, System in production
BeginTransaction+Rollback   isolation without cleanup
LogTo + a counter      a guard test for N+1
ChangeTracker.Clear()  between arrange and assert
Testcontainers         the production database
```

## Related materials

- [Advanced level](advanced.en.md), [Transactions](../10-transactions/expert.en.md), [Migrations](../06-migrations/expert.en.md).
- [Testing](../../../testing/overview.en.md).

## Sources

See the list below.

## Related materials

- [Overview](overview.en.md), [basics](basics.en.md), [advanced](advanced.en.md)
- [C# · EF Core, expert](../../../csharp/modules/15-ef-core/expert.en.md)
- [Testing](../../../testing/overview.en.md)

## Sources

- [Testing EF Core Applications](https://learn.microsoft.com/en-us/ef/core/testing/)
- [Testing against your production database system](https://learn.microsoft.com/en-us/ef/core/testing/testing-without-the-database)
- [Testcontainers for .NET](https://dotnet.testcontainers.org/)
