---
title: "Advanced modeling: basics"
lang: en
track: entity-framework-core
kind: module
doc: basics
slug: 11-advanced-modeling
part: 2
tags: [ef-core, owned-types, value-converters, shadow-properties, value-object]
versions: "EF Core 11.0, .NET 11 (code verified on EF Core 10.0 and the .NET 10 SDK)"
status: draft
updated: 2026-12-23
---

# Advanced modeling: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [02 · Modeling basics](../02-modeling-basics/basics.en.md), [05 · Relationships](../05-relationships/basics.en.md) · **Time:** ~2 h

## What this module is about

In [module 02](../02-modeling-basics/basics.en.md) the model was simple: a class is a table, a property is a column. Real models are richer. An address made of a street and a city should be stored as one object, but not in a separate table. An e-mail should be a type `Email` in code and a plain string in the database. The time of the last login must be stored in the table but should not clutter the class. This module shows three tools for such cases: owned types, value converters and shadow properties.

The module answers these questions:

1. **How to store a value object** (an address) in the owner's table.
2. **How to convert a type on write and read** (a value converter).
3. **How to store a column that has no property** in the class (a shadow property).
4. **How to filter** by such data in queries.

After the module you can describe composite values, your own wrapper types and service fields in a model. The next step is [raw SQL](../12-raw-sql/basics.en.md).

## Preparation

The project from [module 01](../01-orm-and-dbcontext/basics.en.md#preparation) with the package `Microsoft.EntityFrameworkCore.Sqlite` is needed. Put the files `Mem.cs` and `Ex02_Owned.cs` ([code/Examples/](code/Examples/)) next to `Program.cs`; tests are in [code/Tests/](code/Tests/) (`dotnet test` in the `code/` folder). The helper `Mem` creates a context over an in-memory SQLite database and can show the columns of a table (`Columns`), so that the results of modeling are visible in the schema:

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

## Owned types

An analogy: a business card inside a questionnaire. An address does not live on its own: it has no number of its own and exists only as a part of a client. In a model such an object is called a **value object**: two addresses with the same street and city are the same thing. In EF Core it is described as an **owned type**: it has no key and by default is stored in the columns of the owner's table.

```mermaid
flowchart LR
    subgraph Client["Class Client"]
        N["Name"]
        H["Home: Address<br/>(Street, City)"]
    end
    subgraph T["Table Clients"]
        C1["Name"]
        C2["Home_Street"]
        C3["Home_City"]
    end
    N --> C1
    H --> C2
    H --> C3
```

The file `Ex02_Owned.cs` holds the model and all examples of the module:

```csharp
// Example: owned types, value conversions and shadow properties.
// Module: entity-framework-core/11-advanced-modeling (basics)
// Tests: dotnet test --filter "FullyQualifiedName~Ex02"
using Microsoft.EntityFrameworkCore;

namespace Examples;

public record Address(string Street, string City);

public record Email(string Value);

public enum Tier { Basic, Gold }

public class Client
{
    public int Id { get; set; }

    public required string Name { get; set; }

    public Address? Home { get; set; }

    public Email? Contact { get; set; }

    public Tier Tier { get; set; }
}

public class ClientContext(DbContextOptions<ClientContext> options) : DbContext(options)
{
    public DbSet<Client> Clients => Set<Client>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Client>(b =>
        {
            b.OwnsOne(c => c.Home);
            b.Property(c => c.Contact).HasConversion(e => e!.Value, s => new Email(s));
            b.Property(c => c.Tier).HasConversion<string>();
            b.Property<DateTime>("LastSeen");
        });
    }
}

public static class OwnedExamples
{
    public static Mem<ClientContext> Db() => new(o => new ClientContext(o));

    // The owned type shares the table of its owner; columns are prefixed with the navigation name.
    public static string[] OwnedColumns()
    {
        using var db = Db();
        return db.Columns("Clients");
    }

    // The value object is stored as plain text and the enum as its name.
    public static (string contact, string tier) ConvertedValues()
    {
        using var db = Db();
        using ClientContext context = db.Create();
        context.Clients.Add(new Client { Name = "Ada", Contact = new Email("ada@example.com"), Tier = Tier.Gold, Home = new Address("1 Main", "London") });
        context.SaveChanges();
        string contact = context.Database.SqlQueryRaw<string>("SELECT Contact AS \"Value\" FROM Clients").Single();
        string tier = context.Database.SqlQueryRaw<string>("SELECT Tier AS \"Value\" FROM Clients").Single();
        return (contact, tier);
    }

    // An owned type is loaded together with its owner; no Include is needed.
    public static string? OwnedIsAlwaysLoaded()
    {
        using var db = Db();
        using (ClientContext seed = db.Create())
        {
            seed.Clients.Add(new Client { Name = "Ada", Home = new Address("1 Main", "London") });
            seed.SaveChanges();
        }

        using ClientContext context = db.Create();
        return context.Clients.Single().Home?.City;
    }

    // Queries can filter on owned properties and converted values.
    public static string[] FilterOnOwnedAndConverted()
    {
        using var db = Db();
        using ClientContext context = db.Create();
        context.Clients.AddRange(
            new Client { Name = "Ada", Tier = Tier.Gold, Home = new Address("1 Main", "London") },
            new Client { Name = "Linus", Tier = Tier.Basic, Home = new Address("2 Side", "Helsinki") });
        context.SaveChanges();
        return context.Clients.Where(c => c.Home!.City == "London" && c.Tier == Tier.Gold).Select(c => c.Name).ToArray();
    }

    // A shadow property has a column but no CLR property; it is read and written through EF.Property/Entry.
    public static (DateTime stored, string[] clrProperties) ShadowProperty()
    {
        using var db = Db();
        using ClientContext context = db.Create();
        var client = new Client { Name = "Ada" };
        context.Clients.Add(client);
        var stamp = new DateTime(2026, 5, 1, 0, 0, 0, DateTimeKind.Utc);
        context.Entry(client).Property("LastSeen").CurrentValue = stamp;
        context.SaveChanges();
        DateTime stored = context.Clients.Select(c => EF.Property<DateTime>(c, "LastSeen")).Single();
        string[] clr = typeof(Client).GetProperties().Select(p => p.Name).Order().ToArray();
        return (stored, clr);
    }
}
```

A part of `Program.cs`:

```csharp
using Examples;

Console.WriteLine(string.Join(", ", OwnedExamples.OwnedColumns()));
Console.WriteLine(OwnedExamples.OwnedIsAlwaysLoaded());
Console.WriteLine(string.Join(", ", OwnedExamples.FilterOnOwnedAndConverted()));
```

```text
Id, Name, Home_Street, Home_City, Contact, Tier, LastSeen
London
Ada
```

Walk-through:

- The columns of the table `Clients`: `Id`, `Name`, and the address properties `Street` and `City` got the names `Home_Street` and `Home_City`: a prefix from the navigation name `Home`. There is no separate table. The other columns (`Contact`, `Tier`, `LastSeen`) are explained below.
- `London`: an owned object is always loaded together with its owner, no `Include` is needed: it is part of the row.
- `Ada`: the properties of an owned type are available in a query as ordinary ones, `Where(c => c.Home!.City == "London")` becomes a condition on the column `Home_City`. The `!` is needed because `Home` can be `null` (no address given), and the compiler must be told that this is acceptable in the query.

The declaration `public record Address(...)` describes an immutable value object: a `record` is compared by content, which suits such a type. An owned type must belong to exactly one owner: the same `Address` object cannot be assigned to two clients. When an owned type nevertheless needs its own table (for example, a collection of addresses), this variant and storage in a JSON column are covered in [expert](expert.en.md).

## Value converters

Types in code and in the database do not always match. In code an e-mail is `Email` (a wrapper type so that the string is not confused with other strings), in the database it is `TEXT`. The enum `Tier` is stored as a number in code, but a name is easier to read in the database. A **value converter** is a pair of functions "to the database" and "from the database" that EF Core applies on write, on read and in queries.

```csharp
b.Property(c => c.Contact).HasConversion(e => e!.Value, s => new Email(s));
b.Property(c => c.Tier).HasConversion<string>();
```

The first line sets the functions explicitly: `Email → string` and back. The second uses the built-in converter `enum → string`. What is written to the database is checked with raw SQL (more in [module 12](../12-raw-sql/basics.en.md)):

```csharp
Console.WriteLine(OwnedExamples.ConvertedValues());
```

```text
(ada@example.com, Gold)
```

The column `Contact` holds the string `ada@example.com`, `Tier` holds the word `Gold`, not the number `1`. Filtering works on the original type: `c.Tier == Tier.Gold` is translated by EF Core into a comparison with a string: the query from `FilterOnOwnedAndConverted` becomes

```text
SELECT "c"."Id", "c"."Contact", "c"."LastSeen", "c"."Name", "c"."Tier", "c"."Home_City", "c"."Home_Street"
FROM "Clients" AS "c"
WHERE "c"."Home_City" = 'London' AND "c"."Tier" = 'Gold'
```

Built-in converters cover typical cases: `enum` ↔ string, `bool` ↔ number, `Guid` ↔ string, `DateTime` ↔ number. Custom converters are written for wrapper types (an identifier, an e-mail, money). If the database value is `null` and the wrapper type does not allow it, the converter must account for `null`; here `e!.Value` is acceptable because EF Core does not pass `null` into a converter.

## Shadow properties

Sometimes a table needs a column while the class must not have the property: the time of the last change, the user, a row version. Such a column is described as a **shadow property**: it is known to EF Core but not declared in the class.

```csharp
b.Property<DateTime>("LastSeen");
```

Reading and writing go through the tracker, and in queries through `EF.Property`:

```csharp
var (stored, clrProperties) = OwnedExamples.ShadowProperty();
Console.WriteLine($"{stored:O} [{string.Join(", ", clrProperties)}]");
```

```text
2026-05-01T00:00:00.0000000 [Contact, Home, Id, Name, Tier]
```

The value of `LastSeen` was written and read although the class `Client` has no such property (the list in brackets: `Contact`, `Home`, `Id`, `Name`, `Tier`). The column `LastSeen` is also visible in the schema (the first output). The code assigns the value through `context.Entry(client).Property("LastSeen").CurrentValue` and selects it through `EF.Property<DateTime>(c, "LastSeen")`: this keeps the query a query to the database, not to the class. Foreign keys are often made shadow when the class must not expose them (see [module 05](../05-relationships/basics.en.md)), as well as audit service fields ([module 16](../16-interceptors-and-auditing/basics.en.md)).

## When to use

| Scenario | What to take |
|---|---|
| An address, a period, money (amount and currency) | an owned type |
| A strongly typed identifier or e-mail | a value converter |
| An enum must be readable in the database | `HasConversion<string>()` |
| A service field (who and when changed) the code does not need | a shadow property |
| An object with its own lifecycle that others refer to | an ordinary entity with a relationship |
| Data of arbitrary shape | a JSON column (see [expert](expert.en.md)) |

| Criterion | Owned type | Ordinary entity | Converter |
|---|---|---|---|
| Own key | no | yes | not needed |
| Own table | no (by default) | yes | no |
| May be shared by several owners | no | yes | yes (a value) |
| Query by properties | yes | yes | yes, by the original type |
| Suits | a value object | a domain entity | replacing a column's type |

In other technologies the analogues of owned types are embedded documents in MongoDB and composite types in PostgreSQL; value converters are the same as `TypeHandler` in Dapper and `AttributeConverter` in JPA.

## Try it yourself

<details>
<summary>1. What happens to the table <code>Clients</code> if <code>b.OwnsOne(c =&gt; c.Home)</code> is removed?</summary>

The model does not build: on the first use of the context EF Core throws `InvalidOperationException` ("The entity type 'Address' requires a primary key to be defined"). It treats the property `Home` of a complex type as a relationship with an entity, and an entity must have a key. Solutions: bring back `OwnsOne`, make `Address` a real entity with a key, or mark the property `[NotMapped]`, and then it is not in the schema.

</details>

<details>
<summary>2. What is written to the column <code>Tier</code> if <code>HasConversion&lt;string&gt;()</code> is removed?</summary>

A number: `Tier.Gold` has the value `1`, and `1` goes to `Tier` (the column type is an integer). Reading old data after changing the converter breaks: the string `'Gold'` does not turn into a number, so changing how an enum is stored needs a data migration.

</details>

<details>
<summary>3. How to read a shadow property of an already loaded object?</summary>

Through the tracker: `context.Entry(client).Property("LastSeen").CurrentValue`. In a query: `EF.Property<DateTime>(c, "LastSeen")`. The ordinary access `client.LastSeen` does not compile: the class has no such member.

</details>

## Common beginner mistakes

- ❌ Make a separate entity and table for an address "just in case" → ✅ if the object has no identity of its own, it is an owned type.
- ❌ Assign the same instance of an owned type to two owners → ✅ create an instance per owner.
- ❌ A converter that ignores `null` → ✅ check whether the property allows `null`.
- ❌ Filter by a shadow property as by a class member → ✅ `EF.Property<T>(entity, "Name")`.
- ❌ Change how a value is stored (number → string) without a data migration → ✅ prepare a migration that converts the values already written.
- ❌ Convert what can be stored as is → ✅ a converter complicates queries; take it when the type really differs.

## Summary

- An owned type stores a value object in the columns of the owner's table and is loaded with it.
- A value converter converts a type on write and read; queries by the original type work.
- A shadow property is a column without a property in the class; access is through `Entry(...).Property(...)` and `EF.Property`.
- Choosing between an owned type and an entity is a question of identity: whether the object needs its own key and lifecycle.

**Next:** so far EF Core has built all queries. When its capabilities are not enough or ready SQL is needed, [raw SQL](../12-raw-sql/basics.en.md) helps.

## Related materials

- [Module overview](overview.en.md)
- Next level: [advanced](advanced.en.md): inheritance (TPH, TPT, TPC); [expert](expert.en.md): query filters, JSON columns
- Before: [10 · Transactions](../10-transactions/basics.en.md)
- Next module: [12 · Raw SQL](../12-raw-sql/basics.en.md)
- [C# · EF Core, basics](../../../csharp/modules/15-ef-core/basics.en.md)
- [Modeling basics](../02-modeling-basics/basics.en.md)

## Sources

- [Owned Entity Types](https://learn.microsoft.com/en-us/ef/core/modeling/owned-entities)
- [Value Conversions](https://learn.microsoft.com/en-us/ef/core/modeling/value-conversions)
- [Shadow and Indexer Properties](https://learn.microsoft.com/en-us/ef/core/modeling/shadow-properties)
