---
title: "ORM and DbContext: advanced"
lang: en
track: entity-framework-core
kind: module
doc: advanced
slug: 01-orm-and-dbcontext
part: 1
tags: [ef-core, dbcontext, dependency-injection, connection-pooling, logging]
versions: "EF Core 11.0, .NET 11"
status: draft
updated: 2026-12-15
---

# ORM and DbContext: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md): the model, `DbContext`, `DbSet`, `SaveChanges`.

## Context lifetime

The rule: **one context — one unit of work**. In a web application that is one HTTP request. The reasons:

- a context tracks all loaded objects, so a long-lived instance accumulates memory and stale data;
- it is **not thread-safe**: two parallel calls on one instance lead to `InvalidOperationException`;
- a database connection is taken from the pool only for the duration of an operation, but the state of the context lives as long as the context itself.

`AddDbContext` registers the context as **scoped**: one instance per scope, in ASP.NET Core per request.

```csharp
var services = new ServiceCollection();
services.AddDbContext<ShopContext>(o => o.UseSqlite(connection));
using ServiceProvider provider = services.BuildServiceProvider();

using IServiceScope scope = provider.CreateScope();
var a1 = scope.ServiceProvider.GetRequiredService<ShopContext>();
var a2 = scope.ServiceProvider.GetRequiredService<ShopContext>();
// a1 and a2 are the same object inside one scope, a different object in another scope.
```

The check in [Ex03_Lifetime.cs](code/Examples/Ex03_Lifetime.cs): inside one scope the instance is the same, in different scopes it differs (`(True, True)`).

## Context factory

When a scoped context does not fit — in a singleton service, a background task, a Blazor Server app where a "request" lasts the whole session — register a factory:

```csharp
services.AddDbContextFactory<ShopContext>(o => o.UseSqlite(connection));

var factory = provider.GetRequiredService<IDbContextFactory<ShopContext>>();
using ShopContext context = factory.CreateDbContext();
```

The factory is a singleton, it creates the context itself, and the caller releases it. Each context has its own `ChangeTracker`: loading in one is not visible in another (in the example the second context tracks `0` entities).

## Context pooling

`AddDbContextPool` keeps a set of ready instances. After `Dispose` the context returns to the pool, and EF Core **resets its state** and hands it out again.

```csharp
services.AddDbContextPool<ShopContext>(o => o.UseSqlite(connection));
```

In the example the second scope got **the same object** (`sameObjectReused = true`), but with an empty tracker (`trackedAfterReuse = 0`). This saves the time of creating a context and its internal services; the default pool size is 1024.

Pooling limitations:

- a context must not hold its own mutable state (fields that depend on a request): it is not reset;
- scoped services cannot be injected into the constructor of a pooled context: the pool lives as a singleton;
- the gain is noticeable only when contexts are created very often — measure before turning it on.

## Seeing the SQL and diagnostics

| Tool | What for |
|---|---|
| `ToQueryString()` | the SQL of one query without running it |
| `LogTo(log.Add, ...)` | all commands and events to the sink you need |
| `EnableSensitiveDataLogging()` | parameter values in logs (development only!) |
| `EnableDetailedErrors()` | details of data-reading errors |
| `context.Database.GenerateCreateScript()` | the schema script for the current model |

`LogTo` with a filter on `RelationalEventId.CommandExecuted` keeps only executed commands:

```csharp
DbContextOptions<ShopContext> options = new DbContextOptionsBuilder<ShopContext>()
    .UseSqlite(connection)
    .LogTo(log.Add, [RelationalEventId.CommandExecuted])
    .Options;
```

After `Add` + `SaveChanges` + `Count()` the log has two messages (the SQL is taken from a real run):

```text
Executed DbCommand (0ms) [Parameters=[@p0='?', @p1='?' (Size = 3)], CommandType='Text', CommandTimeout='30'] INSERT INTO "Customers" ("Email", "Name") VALUES (@p0, @p1) RETURNING "Id";
Executed DbCommand (0ms) [Parameters=[], CommandType='Text', CommandTimeout='30'] SELECT COUNT(*) FROM "Customers" AS "c"
```

Parameter values are hidden (`'?'`) until `EnableSensitiveDataLogging` is on. In production use `Microsoft.Extensions.Logging` and the category `Microsoft.EntityFrameworkCore.Database.Command`. Code: [Ex02_Options.cs](code/Examples/Ex02_Options.cs).

## Configuration: `OnConfiguring` or `DbContextOptions`

| Way | Pros | Cons |
|---|---|---|
| `DbContextOptions` via the constructor and DI | tests swap the provider, the connection string lives in configuration | a constructor with a parameter is needed |
| `OnConfiguring` inside the context | works out of the box, convenient for examples | tightly couples the context to a database and gets in the way of tests |

In applications choose the first way. If `OnConfiguring` still contains logic, check `optionsBuilder.IsConfigured` so as not to overwrite settings coming from DI.

## ORM, micro-ORM and ADO.NET

| Approach | Control over SQL | Development speed | Overhead |
|---|---|---|---|
| ADO.NET (`DbCommand`) | full | low | minimal |
| Micro-ORM ([Dapper](../../../csharp/libraries/dapper/overview.en.md)) | full, you write the SQL | medium | small |
| EF Core | through LINQ, SQL when needed | high | tracking, query translation |

These are not mutually exclusive: a common practice is EF Core for writes and ordinary queries, Dapper or `FromSql` for heavy reports.

## Best practices

- Create a context per unit of work, release it with `using`/DI.
- Register with `AddDbContext`; a factory for singletons and background tasks.
- Turn SQL logging on in development and look at it regularly.
- Do not pass a context between threads and do not run parallel queries on it.
- Do not turn pooling on "just in case": measure first.

## Common mistakes

- ❌ Injecting a scoped `DbContext` into a singleton → ✅ use `IDbContextFactory<T>` and create the context inside the method; with scope validation on (the default in the Development environment) DI throws an exception itself.
- ❌ Running `Task.WhenAll` on one context → ✅ one context per parallel task from the factory.
- ❌ Leaving `EnableSensitiveDataLogging` in production → ✅ parameter values get into logs; turn it on only locally.
- ❌ Keeping request state in a pooled context → ✅ the state is not reset and will "leak" to the next request.

## Comparison with other tracks

- Python: a SQLAlchemy session plays the same "unit of work" role, see [Python · Databases](../../../python/modules/20-databases/overview.en.md).
- Go: the standard `database/sql` is closer to ADO.NET, see [Go · Databases](../../../golang/modules/13-databases/overview.en.md).

## Related materials

- [Module overview](overview.en.md), [basics](basics.en.md), [expert theory](expert.en.md)
- [C# · DI, configuration, logging](../../../csharp/modules/13-di-config-logging/overview.en.md)
- [ASP.NET Core · Configuration and DI](../../../aspnet-core/modules/07-configuration-and-di/overview.en.md)
- [C# · Concurrency](../../../csharp/modules/18-concurrency/overview.en.md)

## Sources

- [DbContext Lifetime, Configuration, and Initialization](https://learn.microsoft.com/en-us/ef/core/dbcontext-configuration/)
- [Advanced Performance Topics: DbContext pooling](https://learn.microsoft.com/en-us/ef/core/performance/advanced-performance-topics)
- [Simple Logging](https://learn.microsoft.com/en-us/ef/core/logging-events-diagnostics/simple-logging)
