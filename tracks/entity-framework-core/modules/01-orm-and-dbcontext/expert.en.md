---
title: "ORM and DbContext: expert"
lang: en
track: entity-framework-core
kind: module
doc: expert
slug: 01-orm-and-dbcontext
part: 1
tags: [ef-core, dbcontext, internals, model-cache, connection-pooling, interview]
versions: "EF Core 11.0, .NET 11"
status: draft
updated: 2026-12-15
---

# ORM and DbContext: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

### What is inside `DbContext`

```mermaid
flowchart TD
    C["DbContext"] --> O["DbContextOptions<br/>(provider, string, extensions)"]
    C --> S["Internal IServiceProvider<br/>(EF Core services)"]
    S --> M["Model<br/>(cached per context type)"]
    S --> T["ChangeTracker / StateManager"]
    S --> Q["Query pipeline"]
    S --> D["Database facade<br/>(connection, transactions)"]
```

- **Options** (`DbContextOptions`) are a set of "extensions", one per provider and feature (`UseSqlite` adds its own extension).
- **The internal service provider.** EF Core has its own dependency container, separate from yours. The services — `StateManager`, the query compiler, the SQL generator — come from it. This container is cached by option configuration.
- **The model (`IModel`)** is built once for a context type and options: `OnModelCreating` is called once, not for every instance. Checked: three contexts in a row called `OnModelCreating` once.
- **`Database`** is a facade over the connection and transactions; **`ChangeTracker`** is a facade over change tracking.

### Opening the connection

The connection opens lazily: on the first command, and it closes right after it unless you opened it yourself. In the examples we open a `SqliteConnection` in advance and pass it to `UseSqlite`: while it is open, the `:memory:` database is alive. For real databases the connection is taken from the pool of the ADO.NET provider.

### How pooling works

`AddDbContextPool` creates `DbContextPool<T>`: on `Dispose` the instance is reset (`ResetState`) rather than released, and returned to the pool if it is not full. The reset clears the tracker and internal flags, but **not** your fields. The pool is limited by `poolSize` (1024 by default); beyond it instances are created as usual and thrown away.

## Reference

### Main members of `DbContext`

| Member | Purpose |
|---|---|
| `Set<T>()` | get a `DbSet<T>` by type |
| `Add`, `Update`, `Remove`, `Attach` (and `AddRange`…) | mark objects, the type is determined automatically |
| `SaveChanges()` / `SaveChangesAsync()` | write changes in one transaction |
| `Entry(obj)` | access to the state and properties of an entity |
| `ChangeTracker` | the list of tracked entities, tracking settings |
| `Database` | connection, transactions, `EnsureCreated`, `Migrate`, `ExecuteSql` |
| `Model` | the model description (metadata) |
| `ContextId` | the identifier of the instance and its "lease" in the pool |
| `Dispose()` / `DisposeAsync()` | release the context |

### Configuration tools of `DbContextOptionsBuilder`

| Method | Purpose |
|---|---|
| `UseSqlite` / `UseNpgsql` / `UseSqlServer` | the provider and the connection string |
| `LogTo` | simple logging |
| `UseLoggerFactory` | plug in an `ILoggerFactory` |
| `EnableSensitiveDataLogging` | parameter values in logs |
| `EnableDetailedErrors` | detailed read errors |
| `UseQueryTrackingBehavior` | default tracking (`TrackAll`, `NoTracking`, …) |
| `AddInterceptors` | interceptors for commands, connections, `SaveChanges` |
| `ConfigureWarnings` | the warning policy |
| `UseModel` | a ready compiled model |

### Registration in DI

| Method | Lifetime | When |
|---|---|---|
| `AddDbContext<T>` | scoped | an ordinary application |
| `AddDbContextPool<T>` | scoped, with a pool | a high request rate |
| `AddDbContextFactory<T>` | a singleton factory, the caller creates the context | background services, Blazor Server |
| `AddPooledDbContextFactory<T>` | a factory with a pool | a combination of the previous two |

## Gotchas

### Gotcha 1. The `:memory:` database in a connection string disappears

```csharp
var options = new DbContextOptionsBuilder<Ctx>().UseSqlite("DataSource=:memory:").Options;
using var context = new Ctx(options);
context.Database.EnsureCreated();
context.Clients.Add(new Item { Name = "a" });
context.SaveChanges(); // DbUpdateException
```

Result (from a run): `DbUpdateException`, the inner exception is `SQLite Error 1: 'no such table: Clients'`. `EnsureCreated` opened a connection, created the table and closed the connection: the database disappeared with it. `SaveChanges` opened a new, empty one. The solution is one shared open `SqliteConnection`.

### Gotcha 2. The table name comes from the `DbSet`, not from the class

```csharp
public class Ctx(DbContextOptions<Ctx> o) : DbContext(o)
{
    public DbSet<Item> Clients => Set<Item>();
}
// context.Model.FindEntityType(typeof(Item))!.GetTableName() == "Clients"
```

If a type has a `DbSet`, the convention takes the table name from the property. Without a `DbSet` it comes from the class name.

### Gotcha 3. A scoped context in a singleton

```csharp
services.AddDbContext<Ctx>(o => o.UseSqlite("DataSource=:memory:"));
services.AddSingleton<Holder>();           // Holder(Ctx c)
// provider built with ValidateScopes = true:
```

Result: `InvalidOperationException: Cannot consume scoped service 'Microsoft.EntityFrameworkCore.DbContextOptions`1[Ctx]' from singleton 'Holder'.` Scope validation is on by default in the Development environment; without it the context would "stick" in the singleton and live forever — with an accumulated tracker and no thread safety.

### Gotcha 4. The pool does not reset your fields

If the context class has a field that depends on a request (for example, `TenantId`), it survives the return to the pool. In the example [Ex03_Lifetime.cs](code/Examples/Ex03_Lifetime.cs) after reuse the tracker is empty (`0`), but the object is the same — any own state would have stayed.

### Gotcha 5. `OnModelCreating` is not called per instance

Do not put code with side effects or dependence on instance state into it: for one options configuration it runs once. If the model must depend on a value (for example, a schema per tenant), you need `IModelCacheKeyFactory` — the topic of [module 16](../../overview.en.md#part-3-expert-topics).

## Code review checklist

- [ ] A `DbContext` is created per unit of work and disposed (`using` or DI), not kept in a static field.
- [ ] The connection string and provider come from configuration, not hard-coded.
- [ ] No synchronous calls in asynchronous code (`ToList()` instead of `ToListAsync()` inside `async`).
- [ ] Queries are not materialized too early (`ToList()` before `Where`).
- [ ] SQL logging and detailed errors are on only where allowed (sensitive data).

## Trade-offs and alternatives

| Solution | Choose when | Alternative |
|---|---|---|
| EF Core | a rich model, transactions, migrations | Dapper, ADO.NET |
| `AddDbContext` | a typical web request | a factory for long-lived services |
| Pooling | a great many short requests | plain `AddDbContext` |
| `OnConfiguring` | examples and utilities | `DbContextOptions` through DI |

## Interview questions

**1. What is `DbContext` and what is it responsible for?**

<details><summary>Answer</summary>

A session with the database and a unit of work: it holds the options, knows the model, runs queries, tracks loaded entities (`ChangeTracker`) and writes changes in one transaction through `SaveChanges`.

</details>

**2. What is the default lifetime of `DbContext` in ASP.NET Core and why?**

<details><summary>Answer</summary>

Scoped — one per request. A context is not thread-safe and accumulates tracked objects, so it is created per unit of work and released.

</details>

**3. Can one `DbContext` be used from several threads?**

<details><summary>Answer</summary>

No. Parallel operations on one instance cause `InvalidOperationException` (the concurrent-use detector). For parallel work take a separate context from `IDbContextFactory<T>` for each task.

</details>

**4. How does `AddDbContextPool` differ from `AddDbContext`?**

<details><summary>Answer</summary>

The pool reuses instances: after `Dispose` EF Core resets the state (the tracker) and returns the object to the pool (1024 by default). This lowers the creation cost, but the context's own state is not reset — it will "leak".

</details>

**5. How many times is `OnModelCreating` called if three context instances are created?**

<details><summary>Answer</summary>

Once: the model is cached per context type and options configuration (checked by running: three contexts — one call).

</details>

**6. (Trick) Why does `UseSqlite("DataSource=:memory:")` break the example with `EnsureCreated` and `SaveChanges`?**

<details><summary>Answer</summary>

Each open connection to `:memory:` is a separate empty database. `EnsureCreated` opens and closes the connection, and the table disappears. You must open a `SqliteConnection` by hand and pass it to `UseSqlite`.

</details>

**7. Where does the table name of an entity come from?**

<details><summary>Answer</summary>

From the name of the `DbSet<T>` property in the context, and if there is no `DbSet`, from the class name. It is overridden with `ToTable("...")` or the `[Table]` attribute.

</details>

**8. When is `IDbContextFactory<T>` needed?**

<details><summary>Answer</summary>

When a scoped context does not fit: singleton services, background tasks, parallel work, Blazor Server. The factory is a singleton, and the context is created and released by the caller.

</details>

**9. How does `ToQueryString()` differ from logging with `LogTo`?**

<details><summary>Answer</summary>

`ToQueryString()` returns the SQL of one query **without running it**. `LogTo` writes all executed commands and events while the application runs. For debugging one query use the first, for watching the application the second.

</details>

**10. Why must `EnableSensitiveDataLogging` not be turned on in production?**

<details><summary>Answer</summary>

It adds parameter and data values to the logs — personal data and secrets can end up in the journals.

</details>

**11. (Trick) What happens if a scoped `DbContext` is injected into a singleton service?**

<details><summary>Answer</summary>

With scope validation on (`ValidateScopes`, the default in Development) — `InvalidOperationException: Cannot consume scoped service ... from singleton`. Without the check the context "sticks" for the whole lifetime of the application: an accumulated tracker, stale data, races between threads.

</details>

**12. How does `EnsureCreated` differ from migrations?**

<details><summary>Answer</summary>

`EnsureCreated` creates the schema from scratch if there is no database and keeps no history; it cannot be combined with migrations. Migrations version the schema and are applied incrementally (module 06).

</details>

## Cheat sheet

```text
DbContext          unit of work; scoped; not thread-safe
DbSet<T>           the entry point for queries; default table name = property name
AddDbContext       scoped, one per request
AddDbContextPool   a pool of instances (1024), resets the tracker, not your fields
AddDbContextFactory / IDbContextFactory<T>   for singletons, background tasks, parallelism
ToQueryString()    SQL without running
LogTo(...)         a log of commands
:memory: + string the database vanishes when the connection closes → a shared SqliteConnection
```

## Related materials

- [Module overview](overview.en.md), [basics](basics.en.md), [advanced](advanced.en.md)
- [C# · EF Core, expert level](../../../csharp/modules/15-ef-core/expert.en.md)
- [C# · Concurrency](../../../csharp/modules/18-concurrency/overview.en.md)
- [ASP.NET Core · Configuration and DI](../../../aspnet-core/modules/07-configuration-and-di/overview.en.md)

## Sources

- [DbContext Lifetime, Configuration, and Initialization](https://learn.microsoft.com/en-us/ef/core/dbcontext-configuration/)
- [Advanced Performance Topics](https://learn.microsoft.com/en-us/ef/core/performance/advanced-performance-topics)
- [Model caching and `IModelCacheKeyFactory`](https://learn.microsoft.com/en-us/ef/core/modeling/dynamic-model)
- [Disposal of context in the DI container](https://learn.microsoft.com/en-us/ef/core/dbcontext-configuration/#dbcontext-in-dependency-injection-for-aspnet-core)
