---
title: "ORM and DbContext"
lang: en
track: entity-framework-core
kind: module
doc: overview
slug: 01-orm-and-dbcontext
part: 1
levels: [1, 2, 3, 4, 5, 6]
tags: [ef-core, orm, dbcontext, dbset, dependency-injection, connection-pooling]
versions: "EF Core 11.0, .NET 11"
status: draft
updated: 2026-12-15
---

# ORM and DbContext

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

An ORM (object-relational mapper) connects the objects of a program with the rows of tables: you work with C# classes, and the library builds SQL and assembles objects from the result. In Entity Framework Core (EF Core) everything revolves around the `DbContext` class: it holds the connection settings, knows the data model, runs queries, tracks changes to objects and writes them to the database. This module is the entry point of the track: the first working context, how to see the SQL, how to manage the lifetime of a context correctly.

## Key ideas

- **An ORM removes routine work but not SQL:** it translates LINQ queries to SQL and builds objects back, so you need to understand which SQL goes to the database.
- **`DbContext` is a session with the database and a unit of work:** queries, change tracking and `SaveChanges` live in it.
- **`DbSet<T>` is the entry point for queries on one entity type** and at the same time a table in the model; the default table name comes from the name of the `DbSet` property, not of the class.
- **A provider connects a specific database:** `UseSqlite`, `UseNpgsql`, `UseSqlServer`; the rest of the code hardly depends on the database.
- **A context is short-lived and not thread-safe:** one instance per request or unit of work, and in DI it is scoped by default.
- **The model is built once per context type** and cached: `OnModelCreating` is not called for every instance.
- **You can see the SQL:** `ToQueryString()` for a query, `LogTo` for all commands, `GenerateCreateScript()` for the schema.

## Minimal example

```csharp
// An in-memory SQLite database lives only as long as its connection stays open.
using SqliteConnection connection = FirstContext.OpenInMemory();

using (ShopContext context = FirstContext.Create(connection))
{
    context.Database.EnsureCreated();
    context.Customers.Add(new Customer { Name = "Ada", Email = "ada@example.com" });
    context.Customers.Add(new Customer { Name = "Linus" });
    context.SaveChanges();
}

using ShopContext reader = FirstContext.Create(connection);
List<string> names = reader.Customers.OrderBy(c => c.Name).Select(c => c.Name).ToList();
```

Result: `["Ada", "Linus"]`. Two `Add` calls and one `SaveChanges` sent an `INSERT` for each customer to the database, and the second context read the data from the database, not from the memory of the first one.

## When to use and when not

- ✅ Applications with a rich domain model: CRUD, an object graph, transactions.
- ✅ When the schema evolves with the code (migrations) and compile-time type checking is wanted.
- ❌ Bulk loading of millions of rows, heavy analytics: native database tools or [Dapper](../../../csharp/libraries/dapper/overview.en.md) are better.
- ❌ When you need full control over SQL and plans: an ORM only gets in the way.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | why an ORM; the first `DbContext`; `DbSet`; `EnsureCreated`; how to see the SQL |
| [2. Advanced](advanced.en.md) | context lifetime in DI; `AddDbContext`, a factory, pooling; logging; ORM and micro-ORM |
| [3. Expert](expert.en.md) | what is inside `DbContext`; the internal service provider and the model cache; pooling; reference; gotchas; interview questions |
| [4. Self-check](quiz.en.md) | a quiz and [exercises](exercises.en.md) |
| [5. Runnable examples](code/) | `code/Examples/` and `code/Solutions/` — in-memory SQLite |
| [6. Tests](code/) | `code/Tests/` — `dotnet test` in the `code/` folder |

## Related materials

- Next: [02 · Modelling basics](../02-modeling-basics/overview.en.md)
- Prerequisites: [C#](../../../csharp/overview.en.md), [LINQ](../../../csharp/modules/07-linq/overview.en.md), [SQL](../../../sql/overview.en.md)
- A short overview of EF Core in one module: [C# · EF Core](../../../csharp/modules/15-ef-core/overview.en.md)
- Dependency injection: [C# · DI, configuration, logging](../../../csharp/modules/13-di-config-logging/overview.en.md), [ASP.NET Core · Configuration and DI](../../../aspnet-core/modules/07-configuration-and-di/overview.en.md)
- The alternative without an ORM: [Dapper](../../../csharp/libraries/dapper/overview.en.md)
- Databases: [PostgreSQL](../../../postgresql/overview.en.md), [Microsoft SQL Server](../../../mssql/overview.en.md)
- The same in other tracks: [Python · Databases](../../../python/modules/20-databases/overview.en.md) (SQLAlchemy), [Go · Databases](../../../golang/modules/13-databases/overview.en.md)
