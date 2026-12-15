---
title: "ORM and DbContext: basics"
lang: en
track: entity-framework-core
kind: module
doc: basics
slug: 01-orm-and-dbcontext
part: 1
tags: [ef-core, orm, dbcontext, dbset, sqlite]
versions: "EF Core 11.0, .NET 11"
status: draft
updated: 2026-12-15
---

# ORM and DbContext: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [C#](../../../csharp/overview.en.md), [LINQ](../../../csharp/modules/07-linq/overview.en.md), [SQL](../../../sql/overview.en.md) basics · **Time:** ~1.5 h

## Why it matters

A relational database stores rows in tables, a C# program stores objects that reference each other. Translating between them by hand (writing `SELECT`, reading a `DbDataReader`, spreading values over properties, gluing together `INSERT`) is slow and error-prone. This is called the **object-relational impedance mismatch**. An ORM takes the translation over.

What EF Core gives you:

- **typed queries:** LINQ is checked by the compiler, a typo in a column name does not live until run time;
- **a single model:** classes describe the schema, and migrations ([module 06](../../overview.en.md#part-1-fundamentals)) bring the database in line with it;
- **change tracking:** you change objects, and `SaveChanges` decides which `INSERT`, `UPDATE` and `DELETE` are needed;
- **portability:** the code barely changes when moving from SQLite to PostgreSQL or SQL Server.

The price is that you must understand what gets generated. An ORM does not remove the need to know SQL: see [SQL](../../../sql/overview.en.md).

## The first DbContext

Three things are needed: an entity class, a context class and connection settings.

```csharp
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
```

- An **entity** is an ordinary class. EF treats the `Id` property as the primary key by convention; `required` and `string?` decide whether the column is `NOT NULL`.
- **`DbContext`** is the base class; you add a `DbSet<T>` for each entity.
- **`DbContextOptions<ShopContext>`** holds the provider and the connection string. It is passed to the constructor, so the context does not know which database it works with.

The settings are assembled by `DbContextOptionsBuilder`, and the provider is plugged in with `UseSqlite` (the `Microsoft.EntityFrameworkCore.Sqlite` package):

```csharp
public static ShopContext Create(SqliteConnection connection)
{
    DbContextOptions<ShopContext> options = new DbContextOptionsBuilder<ShopContext>()
        .UseSqlite(connection)
        .Options;
    return new ShopContext(options);
}
```

Code: [Ex01_FirstContext.cs](code/Examples/Ex01_FirstContext.cs).

## Creating the database and writing data

`EnsureCreated()` creates the schema if the database does not exist yet — handy for examples and tests. Real applications keep the schema with migrations, which come later in the track.

```csharp
using (ShopContext context = Create(connection))
{
    context.Database.EnsureCreated();
    context.Customers.Add(new Customer { Name = "Ada", Email = "ada@example.com" });
    context.Customers.Add(new Customer { Name = "Linus" });
    context.SaveChanges();
}
```

- `Add` only marks the object as "new" in the memory of the context. Nothing goes to the database.
- `SaveChanges()` sends the accumulated changes in one transaction and returns the number of affected rows.

Let us read the data with a new context to make sure it is in the database, not in memory:

```csharp
using ShopContext reader = Create(connection);
List<string> names = reader.Customers.OrderBy(c => c.Name).Select(c => c.Name).ToList();
```

Result: `["Ada", "Linus"]`.

## Which SQL goes to the database

The `ToQueryString()` method shows the SQL of a query without running it:

```csharp
string sql = context.Customers.Where(c => c.Name == name).ToQueryString();
```

For `name = "Ada"` it gives:

```text
.param set @name 'Ada'

SELECT "c"."Id", "c"."Email", "c"."Name"
FROM "Customers" AS "c"
WHERE "c"."Name" = @name
```

The value became a **parameter** `@name`, not a part of the text: this protects against SQL injection. The table name `Customers` matches the name of the `DbSet` property.

And `GenerateCreateScript()` shows the schema that `EnsureCreated` will create:

```text
CREATE TABLE "Customers" (
    "Id" INTEGER NOT NULL CONSTRAINT "PK_Customers" PRIMARY KEY AUTOINCREMENT,
    "Name" TEXT NOT NULL,
    "Email" TEXT NULL
);
```

You can see how the conventions worked: `Id` became an auto-increment key, `required` gave `NOT NULL`, and `string?` gave `NULL`. Code: [Ex02_Options.cs](code/Examples/Ex02_Options.cs).

## A context is short-lived

`DbContext` is a light object; it is created for one unit of work (a web request, an operation) and released at once with `using`. Do not keep a context in a field of a long-lived object and do not make one context for the whole application: tracked objects pile up, data gets stale, and the class itself is **not thread-safe**. Details are in the [advanced theory](advanced.en.md).

## Beginner mistakes

- ❌ Forgetting `SaveChanges()` → ✅ `Add` and property changes stay in memory until `SaveChanges` is called.
- ❌ Using `DataSource=:memory:` in the connection string for SQLite → ✅ each connection gets its own empty database; open one `SqliteConnection` and pass it to `UseSqlite`, as in the example. Otherwise: `SQLite Error 1: 'no such table: Clients'`.
- ❌ Expecting the table to be named like the class → ✅ the name comes from the `DbSet` property: `DbSet<Item> Clients` gives the table `Clients`.
- ❌ One static context for the whole application → ✅ a context per unit of work.
- ❌ Using `EnsureCreated` together with migrations → ✅ choose one of the two.

## Related materials

- Module overview: [ORM and DbContext](overview.en.md)
- [C# · EF Core](../../../csharp/modules/15-ef-core/basics.en.md) — the same in one module
- [C# · LINQ](../../../csharp/modules/07-linq/overview.en.md) — the query language
- [SQL: basics](../../../sql/overview.en.md)

## Sources

- [Getting Started with EF Core](https://learn.microsoft.com/en-us/ef/core/get-started/overview/first-app)
- [DbContext Lifetime, Configuration, and Initialization](https://learn.microsoft.com/en-us/ef/core/dbcontext-configuration/)
- [Logging, Events, and Diagnostics](https://learn.microsoft.com/en-us/ef/core/logging-events-diagnostics/)
