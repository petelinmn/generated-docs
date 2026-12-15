---
title: "Modelling basics"
lang: en
track: entity-framework-core
kind: module
doc: overview
slug: 02-modeling-basics
part: 1
levels: [1, 2, 3, 4, 5, 6]
tags: [ef-core, model, conventions, fluent-api, data-annotations, primary-key]
versions: "EF Core 11.0, .NET 11"
status: draft
updated: 2026-12-15
---

# Modelling basics

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

The model in EF Core is a description of how C# classes map to tables and columns. Most of the model is inferred from code by **conventions**: the key, the names, whether a column is required. The rest is configured with attributes (data annotations) or the **Fluent API** in `OnModelCreating`. The module teaches how to read and write a model and to see what it produces in the database.

## Key ideas

- **Conventions do most of the work:** a property `Id` or `<Type>Id` is the key, `string?` is `NULL`, `string` and value types are `NOT NULL`, navigations are foreign keys.
- **Entities are discovered automatically:** a type enters the model if it has a `DbSet` or is referenced from another entity; a type without a `DbSet` gets a table named after the class.
- **Three ways to configure:** conventions → attributes → Fluent API; each next one overrides the previous.
- **`IEntityTypeConfiguration<T>`** moves the configuration of an entity into a separate class, and `ApplyConfigurationsFromAssembly` plugs them all in.
- **There are different keys:** a surrogate `int`, composite, natural (assigned by the application), `Guid` (created by EF Core on `Add`), alternate.
- **Default values are set by the database:** `HasDefaultValue`, `HasDefaultValueSql`; EF Core reads the generated value back after `SaveChanges`.
- **The model can be read:** `context.Model` and `ToDebugString()` show what EF Core really inferred.

## Minimal example

```csharp
public class Product
{
    public int Id { get; set; }                  // primary key by convention: "Id" or "<Type>Id"

    public required string Name { get; set; }    // non-nullable reference type -> NOT NULL

    public string? Description { get; set; }     // nullable reference type -> NULL

    public decimal Price { get; set; }           // value type -> NOT NULL
}
```

With not a single line of configuration EF Core creates the table `Products` with an auto-increment key `Id`, `Name TEXT NOT NULL`, `Description TEXT NULL` and `Price TEXT NOT NULL` (for SQLite).

## When to use and when not

- ✅ Conventions — for typical cases: less code and fewer discrepancies.
- ✅ Fluent API — when you need indexes, composite keys, precision, default values, renaming.
- ✅ Configuration classes — when there are more than a few entities.
- ❌ Attributes on domain classes — if you do not want to depend on EF Core and `System.ComponentModel.DataAnnotations`: the Fluent API keeps configuration out of the domain model.
- ❌ Configuring what a convention already gives: it only adds noise.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | conventions; keys and required columns; table names; attributes and the Fluent API; the "no key" error |
| [2. Advanced](advanced.en.md) | `IEntityTypeConfiguration`; configuration precedence; default values; kinds of keys; reading the model |
| [3. Expert](expert.en.md) | how the model is built; a reference of conventions, attributes and the Fluent API; gotchas; interview questions |
| [4. Self-check](quiz.en.md) | a quiz and [exercises](exercises.en.md) |
| [5. Runnable examples](code/) | `code/Examples/` and `code/Solutions/` |
| [6. Tests](code/) | `code/Tests/` — `dotnet test` in the `code/` folder |

## Related materials

- Next: [03 · Querying with LINQ](../03-querying-with-linq/overview.en.md)
- Prerequisites: [01 · ORM and DbContext](../01-orm-and-dbcontext/overview.en.md)
- The same in one module: [C# · EF Core](../../../csharp/modules/15-ef-core/overview.en.md)
- C# types, nullable: [C# · Types and variables](../../../csharp/modules/02-types-and-variables/overview.en.md)
- The schema on the database side: [SQL](../../../sql/overview.en.md), [PostgreSQL](../../../postgresql/overview.en.md)
- The same in other tracks: [Python · Databases](../../../python/modules/20-databases/overview.en.md) (SQLAlchemy declarative models)
