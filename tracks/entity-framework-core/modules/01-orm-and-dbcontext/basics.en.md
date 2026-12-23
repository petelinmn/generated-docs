---
title: "ORM and DbContext: basics"
lang: en
track: entity-framework-core
kind: module
doc: basics
slug: 01-orm-and-dbcontext
part: 1
tags: [ef-core, orm, dbcontext, dbset, sqlite]
versions: "EF Core 11.0, .NET 11 (code verified on EF Core 10.0 and the .NET 10 SDK)"
status: draft
updated: 2026-12-23
---

# ORM and DbContext: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [C#](../../../csharp/overview.en.md), [LINQ](../../../csharp/modules/07-linq/overview.en.md), basics of [SQL](../../../sql/overview.en.md) · **Time:** ~2 h

## What this module is about

A C# application needs to store data, and a relational database stores rows in tables, not objects. Translating between them by hand (writing `SELECT`, reading the result row by row, spreading values over properties, assembling `INSERT`) is long and error-prone. This problem is called the **object-relational impedance mismatch**: objects have references, inheritance and collections, while tables have rows, columns and foreign keys. An **ORM** (object-relational mapper) does the translation. The standard ORM from Microsoft for .NET is **Entity Framework Core** (EF Core).

The reader is expected to know C# and LINQ ([LINQ](../../../csharp/modules/07-linq/overview.en.md)) and the very basics of SQL. The module answers these questions:

1. **What an ORM does** and what parts EF Core consists of.
2. **How to describe an entity and a context** and connect a database.
3. **How to write and read data** and why the write does not happen where `Add` is called.
4. **What SQL goes to the database** and how to see it.
5. **How long a context lives.**

After the module you can create a project with EF Core, write and read objects through SQLite, and look at the generated SQL and schema. The running example of the whole track is a shop (`ShopContext`): customers in this module, orders and relationships later. The next step is [modeling basics](../02-modeling-basics/basics.en.md): how to control what the classes turn into.

## Preparation

A .NET SDK is required (the track material targets EF Core 11 and .NET 11; the examples were verified on EF Core 10 and .NET 10). Create a console project and add the SQLite provider, whose database lives in memory and needs no server installation:

```bash
dotnet new console -o shop
cd shop
dotnet add package Microsoft.EntityFrameworkCore.Sqlite
```

Put the files `Ex01_FirstContext.cs` and `Ex02_Options.cs` from the sections below next to `Program.cs`; ready-made versions are in [code/Examples/](code/Examples/), tests are in [code/Tests/](code/Tests/) (`dotnet test` in the `code/` folder). `Program.cs` is assembled in parts.

## What an ORM does

An analogy: an interpreter between two languages. The program speaks the language of objects ("get the customers named Ada"), the database speaks SQL. The interpreter turns questions into `SELECT` and result rows into objects, in both directions. EF Core consists of several layers:

```mermaid
flowchart LR
    A["C# code<br/>LINQ, objects"] --> C["DbContext<br/>model, queries,<br/>change tracking"]
    C --> P["Provider<br/>SQLite / PostgreSQL /<br/>SQL Server"]
    P --> D[("Database")]
```

- An **entity** is an ordinary C# class that represents a table row: `Customer` represents a row of the customers table.
- **`DbContext`** is the main class: the entry point for queries and writes. It holds the **model** (which entities exist and how they map to tables), tracks changes of objects and sends them to the database.
- **`DbSet<T>`** is a context property for one entity type: a set of objects that is read with LINQ queries and to which new ones are added.
- A **provider** is a pluggable part that knows the dialect of a particular database. Application code barely changes when moving from SQLite to PostgreSQL or SQL Server.
- **Change tracking**: the context remembers loaded objects and works out which `INSERT`, `UPDATE` and `DELETE` are needed ([module 08](../08-change-tracking/basics.en.md)).

What this gives: typed queries (LINQ is checked by the compiler, a typo in a property name does not survive until run time), a single model (classes describe the schema and [migrations](../06-migrations/basics.en.md) bring the database in line with it) and portability between databases. The price is that you need to understand which SQL is generated: an ORM does not remove the need to know SQL ([SQL](../../../sql/overview.en.md)).

## The first DbContext

Three things are needed: an entity class, a context class and connection settings. The file `Ex01_FirstContext.cs` has all of them and a method that performs the full "write, then read" cycle:

```csharp
// Example: the smallest working EF Core program — an entity, a DbContext and a round trip through SQLite.
// Module: entity-framework-core/01-orm-and-dbcontext (basics)
// Tests: dotnet test --filter "FullyQualifiedName~Ex01"
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace Examples;

public class Customer
{
    public int Id { get; set; }

    public required string Name { get; set; }

    public string? Email { get; set; }
}

public class ShopContext(DbContextOptions<ShopContext> options) : DbContext(options)
{
    // Each DbSet<T> is an entry point for queries and a table in the model.
    public DbSet<Customer> Customers => Set<Customer>();
}

public static class FirstContext
{
    // An in-memory SQLite database lives only as long as its connection stays open.
    public static SqliteConnection OpenInMemory()
    {
        var connection = new SqliteConnection("DataSource=:memory:");
        connection.Open();
        return connection;
    }

    public static ShopContext Create(SqliteConnection connection)
    {
        DbContextOptions<ShopContext> options = new DbContextOptionsBuilder<ShopContext>()
            .UseSqlite(connection)
            .Options;
        return new ShopContext(options);
    }

    public static List<string> RoundTrip()
    {
        using SqliteConnection connection = OpenInMemory();

        using (ShopContext context = Create(connection))
        {
            context.Database.EnsureCreated();
            context.Customers.Add(new Customer { Name = "Ada", Email = "ada@example.com" });
            context.Customers.Add(new Customer { Name = "Linus" });
            context.SaveChanges();
        }

        // A new context instance: nothing is cached, the data really comes from the database.
        using ShopContext reader = Create(connection);
        return reader.Customers.OrderBy(c => c.Name).Select(c => c.Name).ToList();
    }
}
```

- In `Customer` EF Core treats the `Id` property as the primary key **by convention**: the key is a property named `Id` or `<Class>Id`. The `required` modifier on `Name` and the type `string?` on `Email` decide whether a column is mandatory (`NOT NULL`) or allows `NULL`.
- `ShopContext` inherits `DbContext` and declares `DbSet<Customer>`. The context receives its settings (provider, connection string) in the constructor via `DbContextOptions<ShopContext>`, so it does not know which database it works with.
- `OpenInMemory` opens a connection to an in-memory SQLite database. Such a database lives while the connection is open, so the connection is kept open and passed to `UseSqlite`.
- `Create` builds the settings through `DbContextOptionsBuilder` and calls `UseSqlite`.

`RoundTrip` calls `EnsureCreated()`, which creates the schema if there is no database yet: handy for examples and tests, while real applications keep the schema with migrations ([module 06](../06-migrations/basics.en.md)). The next code prints the entity's state at each step. The beginning of `Program.cs`:

```csharp
using Examples;
using Microsoft.EntityFrameworkCore;

// 1. Add only marks the object in memory; SaveChanges writes it.
using var connection = FirstContext.OpenInMemory();
using (ShopContext context = FirstContext.Create(connection))
{
    context.Database.EnsureCreated();

    var ada = new Customer { Name = "Ada", Email = "ada@example.com" };
    Console.WriteLine($"before Add: {context.Entry(ada).State}");
    context.Customers.Add(ada);
    Console.WriteLine($"after Add: {context.Entry(ada).State}, Id = {ada.Id}");
    context.Customers.Add(new Customer { Name = "Linus" });
    int rows = context.SaveChanges();
    Console.WriteLine($"SaveChanges wrote {rows} rows, Id = {ada.Id}, state {context.Entry(ada).State}");
}

// 2. A new context reads from the database, not from memory.
using (ShopContext reader = FirstContext.Create(connection))
{
    List<string> names = reader.Customers.OrderBy(c => c.Name).Select(c => c.Name).ToList();
    Console.WriteLine($"names: {string.Join(", ", names)}");
}
```

```text
before Add: Detached
after Add: Added, Id = 0
SaveChanges wrote 2 rows, Id = 1, state Unchanged
names: Ada, Linus
```

Walk-through. A new object is unknown to the context: the state is `Detached` ("not tracked"). `Add` only marks it as `Added` ("new") in the context's memory, nothing goes to the database, and `Id` stays zero. `SaveChanges()` sends the accumulated changes **in one transaction**, returns the number of affected rows (2) and writes the key generated by the database into the object (`Id = 1`); the state becomes `Unchanged` (it matches the database). The second context is created anew and reads from the database: the names `Ada` and `Linus` are really saved.

## What SQL goes to the database

No LINQ query runs in C#: EF Core translates it into SQL. There are three ways to see that SQL; the file `Ex02_Options.cs` shows them all:

```csharp
// Example: looking at what EF Core sends to the database — ToQueryString, LogTo and the generated schema.
// Module: entity-framework-core/01-orm-and-dbcontext (basics, advanced)
// Tests: dotnet test --filter "FullyQualifiedName~Ex02"
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace Examples;

public static class Diagnostics
{
    // ToQueryString shows the SQL without running the query.
    public static string QuerySql(ShopContext context, string name) =>
        context.Customers.Where(c => c.Name == name).ToQueryString();

    // LogTo receives every log message; the filter keeps only executed commands.
    public static ShopContext CreateLogged(SqliteConnection connection, List<string> log)
    {
        DbContextOptions<ShopContext> options = new DbContextOptionsBuilder<ShopContext>()
            .UseSqlite(connection)
            .LogTo(log.Add, [RelationalEventId.CommandExecuted])
            .Options;
        return new ShopContext(options);
    }

    public static List<string> CapturedCommands()
    {
        using SqliteConnection connection = FirstContext.OpenInMemory();
        var log = new List<string>();
        using ShopContext context = CreateLogged(connection, log);

        context.Database.EnsureCreated();
        log.Clear(); // drop the CREATE TABLE commands, keep the demo short

        context.Customers.Add(new Customer { Name = "Ada" });
        context.SaveChanges();
        _ = context.Customers.Count();

        // A message is "info: <time> <event> ...", then the SQL on the following lines: keep only the SQL.
        return log.Select(m => string.Join(' ', m.Split('\n').Skip(1).Select(l => l.Trim()))).ToList();
    }

    // The script EF Core would run for the current model.
    public static string CreateScript()
    {
        using SqliteConnection connection = FirstContext.OpenInMemory();
        using ShopContext context = FirstContext.Create(connection);
        return context.Database.GenerateCreateScript();
    }
}
```

- `ToQueryString()` shows a query's SQL without running it;
- `GenerateCreateScript()` shows the schema that `EnsureCreated` will create;
- `LogTo` in the settings sends every log event to a method, and the filter `RelationalEventId.CommandExecuted` keeps only executed commands.

The continuation of `Program.cs`:

```csharp
// 3. The SQL behind a query, without running it.
using (ShopContext context = FirstContext.Create(connection))
{
    Console.WriteLine(Diagnostics.QuerySql(context, "Ada"));
}

// 4. The schema EF Core creates for the model.
Console.WriteLine(Diagnostics.CreateScript());

// 5. The commands EF Core really executes.
foreach (string sql in Diagnostics.CapturedCommands()) Console.WriteLine($"executed: {sql}");
```

```text
.param set @name 'Ada'

SELECT "c"."Id", "c"."Email", "c"."Name"
FROM "Customers" AS "c"
WHERE "c"."Name" = @name
CREATE TABLE "Customers" (
    "Id" INTEGER NOT NULL CONSTRAINT "PK_Customers" PRIMARY KEY AUTOINCREMENT,
    "Name" TEXT NOT NULL,
    "Email" TEXT NULL
);

executed: Executed DbCommand (0ms) [Parameters=[@p0='?', @p1='?' (Size = 3)], CommandType='Text', CommandTimeout='30'] INSERT INTO "Customers" ("Email", "Name") VALUES (@p0, @p1) RETURNING "Id";
executed: Executed DbCommand (0ms) [Parameters=[], CommandType='Text', CommandTimeout='30'] SELECT COUNT(*) FROM "Customers" AS "c"
```

Walk-through. The value `"Ada"` is not inserted into the query text but passed as the **parameter** `@name`: this protects against SQL injection and lets the database cache plans. The table name `Customers` is taken from the name of the `DbSet` property, not from the class name. The schema shows how the conventions worked: `Id` became an auto-increment key, `required` gave `NOT NULL`, and `string?` gave `NULL`. The log shows that `SaveChanges` sent one `INSERT` and got back the generated key (`RETURNING "Id"`), and that `Count()` turned into `SELECT COUNT(*)`, so the counting runs in the database, not in memory (parameters are masked as `'?'` in the log: values are not logged by default so as not to expose data).

## A context lives briefly

`DbContext` is a lightweight object: it is created for **one unit of work** (a web request, one operation) and released at once with `using`. It holds tracked objects and therefore must not live long: objects accumulate, data goes stale, and the class itself is **not thread-safe**. Do not keep a context in a field of a long-lived object and do not make one context for the whole application. In a web application the context is registered in the dependency injection container (`AddDbContext`) with a per-request lifetime. Factories and context pools are covered in the [advanced theory](advanced.en.md).

## When to use

| Situation | What fits |
|---|---|
| A typical application: create, read, update and delete entities | EF Core |
| The data model changes often and the schema is kept in code | EF Core with migrations |
| You must support different databases | EF Core: only the provider changes |
| A complex report or heavy query where performance is critical | raw SQL ([module 12](../12-raw-sql/basics.en.md)) or Dapper beside EF Core |
| Full control over SQL and simple result mapping are needed | Dapper, ADO.NET |
| Bulk loading of millions of rows | database-specific tools (`COPY`, `SqlBulkCopy`) |

| Criterion | ADO.NET | Dapper | EF Core |
|---|---|---|---|
| Control over SQL | full | full | limited, raw SQL possible |
| Code for typical CRUD | a lot | medium | little |
| Change tracking | no | no | yes |
| Typed queries | no | no (SQL strings) | LINQ |
| Schema migrations | no | no | yes |
| Overhead | minimal | small | larger |
| Portability between databases | no | partial | through providers |

More on the neighboring tool: [Dapper](../../../csharp/libraries/dapper/overview.en.md); EF Core overview within the language: [C# · EF Core](../../../csharp/modules/15-ef-core/basics.en.md); SQL itself: the [SQL](../../../sql/overview.en.md) track.

## Try it yourself

<details>
<summary>1. What do the first two lines print if the call <code>context.Customers.Add(ada)</code> is removed but <code>SaveChanges</code> stays?</summary>

`before Add: Detached` stays and the second line prints `Detached`: the object was never given to the context. `SaveChanges` writes only the second customer (1 row), and Ada does not reach the database. The context knows only what it was given or what it loaded.

</details>

<details>
<summary>2. What happens if <code>connection.Open()</code> is not called in <code>OpenInMemory</code> and <code>DataSource=:memory:</code> is used?</summary>

EF Core opens the closed connection itself and closes it after each operation, and the in-memory database disappears with it. Already `SaveChanges` after `EnsureCreated` fails with `SQLite Error 1: 'no such table: Customers'`: the table was created in a database that no longer exists. That is why an open connection is held until the work is done.

</details>

<details>
<summary>3. How does the schema change if the <code>Email</code> property is made a plain <code>string</code> without a question mark?</summary>

The column becomes `"Email" TEXT NOT NULL`: with nullable context enabled, `string` without `?` means a mandatory value. Saving `Linus` without an email then violates the constraint and `SaveChanges` fails.

</details>

## Common beginner mistakes

- ❌ Forgetting `SaveChanges()` → ✅ `Add` and property changes stay in memory until `SaveChanges` is called.
- ❌ `DataSource=:memory:` with no open connection → ✅ open one `SqliteConnection` and pass it to `UseSqlite`; otherwise `SQLite Error 1: 'no such table'`.
- ❌ Expecting the table to be named after the class → ✅ the name comes from the `DbSet` property: `DbSet<Item> Clients` gives the table `Clients`.
- ❌ One static context for the whole application → ✅ a context per unit of work.
- ❌ Using `EnsureCreated` together with migrations → ✅ choose one of the two.
- ❌ Never looking at the SQL → ✅ check `ToQueryString()` and the log: an ORM hides SQL but does not remove it.

## Summary

- An ORM translates between C# objects and table rows; in EF Core these are `DbContext` with the model and change tracking, `DbSet<T>` for entities and a provider for a particular database.
- An entity is an ordinary class; the key, nullability and table and column names follow conventions.
- `Add` changes the state of an object in memory, while `SaveChanges` performs the write in one transaction.
- LINQ turns into parameterized SQL that can be seen through `ToQueryString`, `GenerateCreateScript` and the log.
- `DbContext` lives for one unit of work and is not thread-safe.

**Next:** the context relies on conventions, but they are often not enough. [Modeling basics](../02-modeling-basics/basics.en.md) shows how to configure keys, properties and columns with attributes and the Fluent API.

## Related materials

- Module overview: [ORM and DbContext](overview.en.md)
- Next level: [advanced theory](advanced.en.md): configuration, lifetime, factories and pools
- Next module: [02 · Modeling basics](../02-modeling-basics/basics.en.md)
- [C# · EF Core](../../../csharp/modules/15-ef-core/basics.en.md): the same in one module
- [C# · LINQ](../../../csharp/modules/07-linq/overview.en.md): the query language
- [SQL: basics](../../../sql/overview.en.md)

## Sources

- [Getting Started with EF Core](https://learn.microsoft.com/en-us/ef/core/get-started/overview/first-app)
- [DbContext Lifetime, Configuration, and Initialization](https://learn.microsoft.com/en-us/ef/core/dbcontext-configuration/)
- [Logging, Events, and Diagnostics](https://learn.microsoft.com/en-us/ef/core/logging-events-diagnostics/)
