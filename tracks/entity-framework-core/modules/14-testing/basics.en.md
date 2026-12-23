---
title: "Testing: basics"
lang: en
track: entity-framework-core
kind: module
doc: basics
slug: 14-testing
part: 2
tags: [ef-core, testing, sqlite-in-memory, inmemory-provider, unit-tests]
versions: "EF Core 11.0, .NET 11 (code verified on EF Core 10.0 and the .NET 10 SDK)"
status: draft
updated: 2026-12-23
---

# Testing: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [01 · ORM and DbContext](../01-orm-and-dbcontext/basics.en.md), [10 · Transactions](../10-transactions/basics.en.md) · **Time:** ~2 h

## What this module is about

Code that works with a database breaks not in places the compiler can see: a violated unique index, a foreign key to a nonexistent row, a query that does not translate to SQL. Such errors are found only by tests that run the code on a real database. But starting a production DBMS for every test is slow and inconvenient. This module shows what to write EF Core tests on so that they are fast and still check what matters.

The module answers these questions:

1. **Which database to test on**: InMemory, SQLite or a real DBMS.
2. **What the InMemory provider does not check** and why tests should not be built on it.
3. **How to get a clean database for every test** for free (SQLite in-memory).
4. **Why not to mock `DbSet`.**

After the module you can write a fast, isolated and honest test of EF Core code. The next step is [internals](../15-internals/basics.en.md): how a lambda in a query becomes SQL.

## Preparation

The project from [module 01](../01-orm-and-dbcontext/basics.en.md#preparation) is needed. For tests, a separate project with the xUnit v3 framework (the standard for .NET in this repository) and two EF Core providers:

```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <OutputType>Exe</OutputType>
    <TargetFramework>net11.0</TargetFramework>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
  </PropertyGroup>
  <ItemGroup>
    <PackageReference Include="Microsoft.EntityFrameworkCore.Sqlite" Version="11.0.0" />
    <PackageReference Include="Microsoft.EntityFrameworkCore.InMemory" Version="11.0.0" />
    <PackageReference Include="xunit.v3" Version="4.0.3" />
    <Using Include="Xunit" />
  </ItemGroup>
</Project>
```

Put the files `Mem.cs` and `Ex02_InMemoryVsSqlite.cs` from [code/Examples/](code/Examples/) into it; the repository's tests are in [code/Tests/](code/Tests/) (`dotnet test` in the `code/` folder). The helper class `Mem<TContext>` creates an in-memory SQLite database and hands out contexts over it:

```csharp
// Helper: a context over a private in-memory SQLite database that lives as long as the helper.
// Module: entity-framework-core/11-advanced-modeling
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace Examples;

public sealed class Mem<TContext> : IDisposable where TContext : DbContext
{
    readonly SqliteConnection _connection = new("DataSource=:memory:");
    readonly Func<DbContextOptions<TContext>, TContext> _factory;

    public Mem(Func<DbContextOptions<TContext>, TContext> factory)
    {
        _factory = factory;
        _connection.Open();
        using TContext context = Create();
        context.Database.EnsureCreated();
    }

    public TContext Create(Action<string>? log = null)
    {
        var builder = new DbContextOptionsBuilder<TContext>().UseSqlite(_connection);
        if (log is not null)
        {
            builder.LogTo(log, [Microsoft.EntityFrameworkCore.Diagnostics.RelationalEventId.CommandExecuted]);
        }

        return _factory(builder.Options);
    }

    // The columns of a table, in order.
    public string[] Columns(string table)
    {
        using TContext context = Create();
        return context.Database.SqlQueryRaw<string>($"SELECT name AS \"Value\" FROM pragma_table_info('{table}') ORDER BY cid").ToArray();
    }

    public string[] Tables()
    {
        using TContext context = Create();
        return context.Database.SqlQueryRaw<string>("SELECT name AS \"Value\" FROM sqlite_master WHERE type = 'table' AND name NOT LIKE 'sqlite_%' ORDER BY name").ToArray();
    }

    public void Dispose() => _connection.Dispose();
}
```

## What to test and on what

An analogy: a theatre rehearsal. A rehearsal with cardboard scenery is quick and cheap, but if the scenery turns out to be real on opening night, trouble follows. A test on a "fake" database checks fake behaviour. Code that uses EF Core depends on the database: constraints, types, ordering, transactions. The options from simple to accurate:

```mermaid
flowchart LR
    A["InMemory provider<br/>maximum speed,<br/>minimum fidelity"] --> B["SQLite in-memory<br/>fast, real SQL<br/>and constraints"] --> C["Container with a production DBMS<br/>slower, your dialect"]
```

| Option | Speed | What it checks |
|---|---|---|
| InMemory provider | maximum | only LINQ over a collection, nothing relational |
| SQLite in-memory | high | real constraints, SQL, transactions, but the SQLite dialect |
| A container with a production DBMS (PostgreSQL, SQL Server) | lower | the behaviour of your very database |

A practical choice: most tests on SQLite in-memory, and a small set of critical ones (specific functions, locks, type subtleties) on a container with your DBMS.

## The InMemory provider does not check constraints

The file `Ex02_InMemoryVsSqlite.cs` holds a simple blog model (`User` with a unique `Email`, `Post` with a foreign key to the user) and three checks:

```csharp
// Example: what the InMemory provider does not check, and SQLite does.
// Module: entity-framework-core/14-testing (basics)
// Tests: dotnet test --filter "FullyQualifiedName~Ex02"
using Microsoft.EntityFrameworkCore;

namespace Examples;

public class User
{
    public int Id { get; set; }

    public string Email { get; set; } = "";

    public List<Post> Posts { get; set; } = [];
}

public class Post
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public User? User { get; set; }

    public string Title { get; set; } = "";

    public DateTimeOffset CreatedAt { get; set; }
}

public class BlogContext(DbContextOptions<BlogContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();

    public DbSet<Post> Posts => Set<Post>();

    protected override void OnModelCreating(ModelBuilder modelBuilder) =>
        modelBuilder.Entity<User>().HasIndex(u => u.Email).IsUnique();
}

public static class Providers
{
    public static BlogContext InMemory() =>
        new(new DbContextOptionsBuilder<BlogContext>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options);

    // Each caller owns the returned database and must dispose it.
    public static Mem<BlogContext> Sqlite() => new(o => new BlogContext(o));

    // A unique index: InMemory accepts a duplicate, SQLite rejects it.
    public static (int inMemoryRows, bool sqliteThrows) UniqueIndex()
    {
        using BlogContext memory = InMemory();
        memory.Users.AddRange(new User { Email = "a@x" }, new User { Email = "a@x" });
        memory.SaveChanges();

        using Mem<BlogContext> db = Sqlite();
        using BlogContext sqlite = db.Create();
        sqlite.Users.AddRange(new User { Email = "a@x" }, new User { Email = "a@x" });
        bool throws = Throws<DbUpdateException>(() => sqlite.SaveChanges());
        return (memory.Users.Count(), throws);
    }

    // A foreign key to a missing parent: InMemory accepts it, SQLite rejects it.
    public static (int inMemoryRows, bool sqliteThrows) ForeignKey()
    {
        using BlogContext memory = InMemory();
        memory.Posts.Add(new Post { UserId = 999, Title = "orphan" });
        memory.SaveChanges();

        using Mem<BlogContext> db = Sqlite();
        using BlogContext sqlite = db.Create();
        sqlite.Posts.Add(new Post { UserId = 999, Title = "orphan" });
        bool throws = Throws<DbUpdateException>(() => sqlite.SaveChanges());
        return (memory.Posts.Count(), throws);
    }

    // Relational features do not exist in InMemory: raw SQL and transactions throw.
    public static (bool rawSqlThrows, bool transactionThrows) RelationalFeatures()
    {
        using BlogContext memory = InMemory();
        bool raw = Throws<InvalidOperationException>(() => memory.Database.ExecuteSqlRaw("SELECT 1"));
        bool tx = Throws<InvalidOperationException>(() => memory.Database.BeginTransaction());
        return (raw, tx);
    }

    static bool Throws<TException>(Action action) where TException : Exception
    {
        try
        {
            action();
            return false;
        }
        catch (TException)
        {
            return true;
        }
    }
}
```

A part of `Program.cs`:

```csharp
using Examples;

Console.WriteLine(Providers.UniqueIndex());
Console.WriteLine(Providers.ForeignKey());
Console.WriteLine(Providers.RelationalFeatures());
```

```text
(2, True)
(1, True)
(True, True)
```

Walk-through:

- `(2, True)`: on InMemory both users with the same `Email` were **saved** (`2`) although the index is declared unique. SQLite threw `DbUpdateException` (`True`). The InMemory provider is a collection in memory: it knows nothing of indexes and constraints.
- `(1, True)`: a post referring to the nonexistent user `999` was accepted by InMemory (`1` row), while SQLite rejected the foreign key.
- `(True, True)`: on InMemory `ExecuteSqlRaw` and `BeginTransaction` do not work: both throw `InvalidOperationException`. Raw SQL and transactions cannot be tested this way.

| Check | InMemory | SQLite |
|---|---|---|
| Unique index, a duplicate | 2 rows saved | `DbUpdateException` |
| Foreign key to a nonexistent row | 1 row saved | `DbUpdateException` |
| `Database.ExecuteSqlRaw("SELECT 1")` | `InvalidOperationException` | works |
| `Database.BeginTransaction()` | `InvalidOperationException` | works |

The conclusion: a test on InMemory is green and production fails. The EF Core documentation explicitly does not recommend InMemory for tests where database behaviour matters.

## SQLite in-memory

An in-memory SQLite database lives as long as the connection is open. Open one `SqliteConnection` and pass it to `UseSqlite(connection)`: every new context over it sees the same data.

```csharp
var connection = new SqliteConnection("DataSource=:memory:");
connection.Open();
var options = new DbContextOptionsBuilder<BlogContext>().UseSqlite(connection).Options;
using (var context = new BlogContext(options)) context.Database.EnsureCreated();
```

`Mem<TContext>` does this work. Close the connection and the database is gone, so every test gets a clean database for free: tests do not affect one another and can run in parallel. Real tests (xUnit) look like this:

```csharp
using Examples;
using Microsoft.EntityFrameworkCore;

namespace Demo;

public class BlogTests
{
    // Each test gets its own database: no state leaks between tests.
    [Fact]
    public void DuplicateEmailIsRejected()
    {
        using Mem<BlogContext> db = Providers.Sqlite();
        using BlogContext context = db.Create();
        context.Users.AddRange(new User { Email = "a@x" }, new User { Email = "a@x" });

        Assert.Throws<DbUpdateException>(() => context.SaveChanges());
    }

    [Fact]
    public void PostIsSavedForExistingUser()
    {
        using Mem<BlogContext> db = Providers.Sqlite();
        using BlogContext context = db.Create();
        var user = new User { Email = "a@x" };
        context.Users.Add(user);
        context.SaveChanges();
        context.Posts.Add(new Post { UserId = user.Id, Title = "Hello" });
        context.SaveChanges();

        using BlogContext fresh = db.Create();
        Assert.Equal("Hello", fresh.Posts.Single().Title);
    }
}
```

Run: `dotnet test` (or `dotnet run` in a project with `OutputType=Exe`); the result: `Total: 2, Errors: 0, Failed: 0`. Note the second test: the check goes through a **new** context `fresh`, to make sure the data is really written to the database and not taken from the tracker ([module 08](../08-change-tracking/basics.en.md)).

## Tests on a real DBMS

SQLite is a compromise: it has its own types (for example, `decimal` is stored as text) and lacks many features of server databases. So a small set of tests runs on the DBMS used in production: in a container (Docker) with PostgreSQL or SQL Server. Such tests are slower, so they are marked separately and skipped when no container is available, and the database is cleaned or recreated between tests. The structure of a test stays the same: only the way to get `DbContextOptions` changes. This makes it possible to check what SQLite does not reproduce: locks, `rowversion`, database functions, the peculiarities of types and collations.

## Do not mock DbSet

The temptation: replace `DbSet<T>` with a mock object backed by an in-memory list. This is a bad idea. LINQ over a list runs differently from SQL: string case, `null`, ordering, translation. A query that does not translate to SQL passes on a mock and fails in production. A mock knows nothing of constraints, default values or `SaveChanges`. A repository wrapper can be replaced at the service level (a test of business logic), but the query itself should be checked on a database.

## What exactly to check

EF Core itself need not be tested: that `Add` adds and `SaveChanges` saves was checked by its authors. Check what you wrote. First, **queries**: whether they return what is expected on data with edge cases (an empty collection, `null`, duplicates). Second, **the model**: unique indexes, lengths, required properties and relationships really reject bad data. Third, **write code**: whether the right set of rows is saved and no extra ones are touched. Fourth, **the number of commands** in critical places, so that an accidental N+1 does not pass unnoticed ([module 13](../13-performance/basics.en.md)). Data is prepared through the same context, and the result is read through a new one.

## When to use

| Scenario | What to take |
|---|---|
| Check a query, a constraint, `SaveChanges` | SQLite in-memory |
| Pure service logic, no database needed | replace the repository by an interface (not `DbSet`) |
| Functions of a specific DBMS, locks, types | a container with your DBMS |
| A quick check that "the query translates at all" | SQLite in-memory |
| InMemory | almost never: only when a collection is enough and constraints do not matter |

| Criterion | InMemory | SQLite in-memory | A DBMS container | A `DbSet` mock |
|---|---|---|---|---|
| Speed | maximum | high | lower | maximum |
| Constraints and keys | not checked | checked | checked | not checked |
| Raw SQL and transactions | do not work | work | work | do not work |
| The dialect of your DBMS | no | no (SQLite) | yes | no |
| Fidelity | low | medium | high | very low |

General testing principles are in the [testing](../../../testing/overview.en.md) track.

## Try it yourself

<details>
<summary>1. What happens to the test <code>DuplicateEmailIsRejected</code> if SQLite is replaced by InMemory?</summary>

It fails: there is no exception, both users are saved (`UniqueIndex` shows `2` for InMemory). So constraints are checked only on a relational database.

</details>

<details>
<summary>2. Why is the result read through a new context <code>fresh</code> in the second test?</summary>

The old context keeps objects in the tracker, and a query through it may return what lies in memory, not what is written to the database ([module 08](../08-change-tracking/basics.en.md)). A new context reads straight from the database.

</details>

<details>
<summary>3. What happens if the connection in <code>Mem</code> is closed between two calls of <code>Create()</code>?</summary>

The in-memory SQLite database disappears with the connection: the next context sees an empty database without tables. So the connection is kept open for the whole life of the test.

</details>

## Common beginner mistakes

- ❌ Tests on InMemory that stay green with broken constraints → ✅ SQLite in-memory or a container.
- ❌ A `DbSet<T>` mock instead of a database → ✅ check queries on a real database.
- ❌ One shared database for all tests → ✅ a clean database per test (or a rollback).
- ❌ Check the result through the same context that wrote it → ✅ a new context for reading.
- ❌ Close the in-memory SQLite connection before the test ends → ✅ keep it open while the data is needed.
- ❌ All tests only on SQLite although production uses another DBMS → ✅ check the critical parts on a container.

## Summary

- Tests of EF Core code must run on a relational database: constraints, SQL and transactions matter.
- InMemory does not check constraints and does not support raw SQL and transactions; do not build tests on it.
- SQLite in-memory gives a clean database per test in milliseconds; the specifics of your DBMS are checked on a container.
- `DbSet` is not mocked: queries must be checked on a database.
- What was written is verified through a new context.

**Next:** tests and code work, but how a lambda in a query becomes an SQL command (expression trees, `Expression` instead of `Func`) is shown in [internals](../15-internals/basics.en.md).

## Related materials

- [Module overview](overview.en.md)
- Next level: [advanced](advanced.en.md): time, transaction rollback, a guard test
- Before: [13 · Performance](../13-performance/basics.en.md)
- Next module: [15 · Internals](../15-internals/basics.en.md)
- [C# · EF Core, basics](../../../csharp/modules/15-ef-core/basics.en.md)
- [Testing](../../../testing/overview.en.md)

## Sources

- [Testing EF Core Applications](https://learn.microsoft.com/en-us/ef/core/testing/)
- [Choosing a testing strategy](https://learn.microsoft.com/en-us/ef/core/testing/choosing-a-testing-strategy)
