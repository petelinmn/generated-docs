---
title: "Relationships: basics"
lang: en
track: entity-framework-core
kind: module
doc: basics
slug: 05-relationships
part: 1
tags: [ef-core, relationships, foreign-key, navigation, fixup, one-to-many]
versions: "EF Core 11.0, .NET 11 (code verified on EF Core 10.0 and the .NET 10 SDK)"
status: draft
updated: 2026-12-23
---

# Relationships: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [02 · Modeling basics](../02-modeling-basics/basics.en.md), [04 · Saving data](../04-saving-data/basics.en.md) · **Time:** ~2 h

## What this module is about

Data in a relational database almost never lives in one table: an order has a customer, a book has an author, a line has a product. These links are called **relationships**. In module 04 an order was saved together with its lines, and EF Core filled in the foreign key itself. This module explains how it understands this and how to control the result.

The module answers these questions:

1. **What a relationship consists of** (principal and dependent sides, foreign key, navigations).
2. **What EF Core determines on its own** by conventions and what must be configured.
3. **How to connect objects** (by navigation, by key, through a collection).
4. **What fix-up is** and why a collection is sometimes filled "by itself".

After the module you can describe a one-to-many relationship (the most common one), understand which constraints EF Core creates and connect objects in code safely. One-to-one, many-to-many, delete behavior and self-references are covered in the [advanced theory](advanced.en.md). The next step is [migrations](../06-migrations/basics.en.md).

## Preparation

The project from [module 01](../01-orm-and-dbcontext/basics.en.md#preparation) is needed. The examples use two small models. The shop (customers, orders, lines) is the same `Shop.cs` as in [module 03](../03-querying-with-linq/basics.en.md#preparation). The library (authors, books, tags, employees) is the file `Library.cs`, shown in full below:

```csharp
// Second model: a small library (one-to-one, many-to-many, self-reference, explicit delete behaviors).
// Module: entity-framework-core/05-relationships
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace Examples;

public class Author
{
    public int Id { get; set; }

    public required string Name { get; set; }

    // One-to-one: the dependent (AuthorProfile) holds the foreign key.
    public AuthorProfile? Profile { get; set; }

    public List<Book> Books { get; set; } = [];
}

public class AuthorProfile
{
    public int Id { get; set; }

    public string? Bio { get; set; }

    public int AuthorId { get; set; }

    public Author? Author { get; set; }
}

public class Book
{
    public int Id { get; set; }

    public required string Title { get; set; }

    public int AuthorId { get; set; }

    public Author? Author { get; set; }

    // Many-to-many through a skip navigation: EF Core creates the join table itself.
    public List<Tag> Tags { get; set; } = [];
}

public class Tag
{
    public int Id { get; set; }

    public required string Name { get; set; }

    public List<Book> Books { get; set; } = [];
}

public class Employee
{
    public int Id { get; set; }

    public required string Name { get; set; }

    // Optional self-reference: the boss has no manager.
    public int? ManagerId { get; set; }

    public Employee? Manager { get; set; }

    public List<Employee> Reports { get; set; } = [];
}

public class LibraryContext(DbContextOptions<LibraryContext> options) : DbContext(options)
{
    public DbSet<Author> Authors => Set<Author>();

    public DbSet<AuthorProfile> Profiles => Set<AuthorProfile>();

    public DbSet<Book> Books => Set<Book>();

    public DbSet<Tag> Tags => Set<Tag>();

    public DbSet<Employee> Employees => Set<Employee>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Deleting an author with books must fail instead of cascading.
        modelBuilder.Entity<Book>()
            .HasOne(b => b.Author)
            .WithMany(a => a.Books)
            .HasForeignKey(b => b.AuthorId)
            .OnDelete(DeleteBehavior.Restrict);

        // Deleting a manager keeps the reports and clears their ManagerId.
        modelBuilder.Entity<Employee>()
            .HasOne(e => e.Manager)
            .WithMany(m => m.Reports)
            .HasForeignKey(e => e.ManagerId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}

public sealed class LibraryDatabase : IDisposable
{
    readonly SqliteConnection _connection = new("DataSource=:memory:");

    public LibraryDatabase()
    {
        _connection.Open();
        using LibraryContext context = CreateContext();
        context.Database.EnsureCreated();
        Seed(context);
    }

    public LibraryContext CreateContext(Action<string>? log = null)
    {
        DbContextOptionsBuilder<LibraryContext> builder = new DbContextOptionsBuilder<LibraryContext>().UseSqlite(_connection);
        if (log is not null)
        {
            builder.LogTo(log, [Microsoft.EntityFrameworkCore.Diagnostics.RelationalEventId.CommandExecuted]);
        }

        return new LibraryContext(builder.Options);
    }

    static void Seed(LibraryContext context)
    {
        var dotnet = new Tag { Name = "dotnet" };
        var data = new Tag { Name = "data" };
        var intro = new Tag { Name = "intro" };

        var jon = new Author { Name = "Jon", Profile = new AuthorProfile { Bio = "Writes about C#" } };
        var julie = new Author { Name = "Julie" };

        context.Authors.AddRange(jon, julie);
        context.Books.AddRange(
            new Book { Title = "C# in Depth", Author = jon, Tags = [dotnet, intro] },
            new Book { Title = "EF Core in Action", Author = jon, Tags = [dotnet, data] },
            new Book { Title = "Programming EF", Author = julie, Tags = [data] });

        var boss = new Employee { Name = "Boss" };
        context.Employees.AddRange(
            boss,
            new Employee { Name = "Ann", Manager = boss },
            new Employee { Name = "Bob", Manager = boss });
        context.SaveChanges();
    }

    public void Dispose() => _connection.Dispose();
}
```

Put the files `Shop.cs`, `Library.cs`, `Ex02_Conventions.cs` and `Ex03_Fixup.cs` next to `Program.cs`; ready-made versions are in [code/Examples/](code/Examples/), tests are in [code/Tests/](code/Tests/) (`dotnet test` in the `code/` folder). `Program.cs` is assembled in parts.

## What a relationship consists of

An analogy: a reference in a notebook. The order records a "customer number": it leads to the customer's card. The order itself does not copy the customer's data but points to them. In the database this is a **foreign key**: a column whose values must match the key of a row in another table.

```mermaid
erDiagram
    CUSTOMER ||--o{ ORDER : "CustomerId"
    ORDER ||--o{ ORDERLINE : "OrderId"
```

- The **principal** side is the one whose key is referenced (`Customer`).
- The **dependent** side is the one that holds the foreign key (`Order.CustomerId`).
- A **foreign key** is a property or column of the dependent side that points to the key of the principal (`CustomerId`).
- A **navigation** is a property through which one gets from an object to the related one: `Order.Customer` (a reference to one object) and `Customer.Orders` (a collection).

A one-to-many relationship means: one customer has many orders, an order has one customer. In classes this is a pair of navigations and a foreign key property; in the database there is only the foreign key, tables have no navigations.

## What conventions determine

If a class has a navigation and a foreign key property `<Navigation>Id` (or `<PrincipalType>Id`), EF Core builds the relationship itself. The file `Ex02_Conventions.cs` asks the model what it inferred:

```csharp
// Example: what EF Core infers about relationships from navigations and foreign key properties.
// Module: entity-framework-core/05-relationships (basics)
// Tests: dotnet test --filter "FullyQualifiedName~Ex02"
using Microsoft.EntityFrameworkCore;

namespace Examples;

public static class Conventions
{
    // The foreign key of Order -> Customer that was found by convention.
    public static (string property, bool required, DeleteBehavior onDelete) OrderToCustomer(ShopDatabase db)
    {
        using ShopContext context = db.CreateContext();
        var fk = context.Model.FindEntityType(typeof(Order))!
            .GetForeignKeys()
            .Single(k => k.PrincipalEntityType.ClrType == typeof(Customer));
        return (fk.Properties.Single().Name, fk.IsRequired, fk.DeleteBehavior);
    }

    // An optional relationship comes from a nullable foreign key property.
    public static (bool required, DeleteBehavior onDelete) EmployeeToManager(LibraryDatabase db)
    {
        using LibraryContext context = db.CreateContext();
        var fk = context.Model.FindEntityType(typeof(Employee))!.GetForeignKeys().Single();
        return (fk.IsRequired, fk.DeleteBehavior);
    }

    // One-to-one: the foreign key gets a unique index, so a second profile for an author is impossible.
    public static bool ProfileKeyIsUnique(LibraryDatabase db)
    {
        using LibraryContext context = db.CreateContext();
        var fk = context.Model.FindEntityType(typeof(AuthorProfile))!.GetForeignKeys().Single();
        return fk.IsUnique;
    }

    // Many-to-many: the join entity is created by convention and named after both sides.
    public static (string table, string[] columns) JoinTable(LibraryDatabase db)
    {
        using LibraryContext context = db.CreateContext();
        var join = context.Model.GetEntityTypes().Single(t => t.ClrType == typeof(Dictionary<string, object>) && t.Name.Contains("Book") && t.Name.Contains("Tag"));
        return (join.GetTableName()!, join.GetProperties().Select(p => p.Name).Order().ToArray());
    }
}
```

The beginning of `Program.cs`:

```csharp
using Examples;
using Microsoft.EntityFrameworkCore;

// 1. What EF Core infers for Order -> Customer in the shop model.
using (var shop = new ShopDatabase())
{
    var (property, required, onDelete) = Conventions.OrderToCustomer(shop);
    Console.WriteLine($"Order -> Customer: foreign key {property}, required {required}, on delete {onDelete}");
}
```

```text
Order -> Customer: foreign key CustomerId, required True, on delete Cascade
```

Walk-through. The relationship `Order → Customer` was found by conventions: the foreign key `CustomerId`, **required** (an order without a customer is impossible) and with cascade delete: when a customer is deleted the database deletes their orders too. Nullability is determined by the property type: `int CustomerId` is a required relationship, `int? ManagerId` an optional one. The delete behavior (`DeleteBehavior`) of a required relationship is cascade by default and is not for an optional one; it is configured explicitly and covered in detail in the [advanced theory](advanced.en.md#delete-behavior).

The keys that `Library.cs` configures explicitly are visible in the schema. The continuation of `Program.cs`:

```csharp
using var library = new LibraryDatabase();

// 2. Foreign keys in the library schema.
using (LibraryContext context = library.CreateContext())
{
    foreach (string line in context.Database.GenerateCreateScript().Split('\n').Where(l => l.Contains("FOREIGN KEY")))
        Console.WriteLine(line.Trim());
}
var (empRequired, empOnDelete) = Conventions.EmployeeToManager(library);
Console.WriteLine($"Employee -> Manager: required {empRequired}, on delete {empOnDelete}");
```

```text
CONSTRAINT "FK_Employees_Employees_ManagerId" FOREIGN KEY ("ManagerId") REFERENCES "Employees" ("Id") ON DELETE SET NULL
CONSTRAINT "FK_Books_Authors_AuthorId" FOREIGN KEY ("AuthorId") REFERENCES "Authors" ("Id") ON DELETE RESTRICT
CONSTRAINT "FK_Profiles_Authors_AuthorId" FOREIGN KEY ("AuthorId") REFERENCES "Authors" ("Id") ON DELETE CASCADE
CONSTRAINT "FK_BookTag_Books_BooksId" FOREIGN KEY ("BooksId") REFERENCES "Books" ("Id") ON DELETE CASCADE,
CONSTRAINT "FK_BookTag_Tags_TagsId" FOREIGN KEY ("TagsId") REFERENCES "Tags" ("Id") ON DELETE CASCADE
Employee -> Manager: required False, on delete SetNull
```

Walk-through. The schema has four tables with relationships. An employee's `ManagerId` is `int?`: the relationship is optional (the director has no manager), and `OnModelCreating` sets `SetNull`. A book references its author with `RESTRICT`: an author with books cannot be deleted. The author's profile (one-to-one) and the `BookTag` table (many-to-many, created by EF Core itself from the navigations `Book.Tags` and `Tag.Books`) are shown for familiarity; the [advanced theory](advanced.en.md) covers them in detail.

## Three ways to connect objects

A book can be connected to an author in three ways: by navigation, by key and by adding to a collection. The file `Ex03_Fixup.cs`:

```csharp
// Example: navigation fix-up and the three ways to connect objects.
// Module: entity-framework-core/05-relationships (basics)
// Tests: dotnet test --filter "FullyQualifiedName~Ex03"
using Microsoft.EntityFrameworkCore;

namespace Examples;

public static class Fixup
{
    // Connect by navigation, by foreign key, or by adding to the collection: all end in the same row.
    public static int[] ThreeWaysToConnect(LibraryDatabase db)
    {
        using LibraryContext context = db.CreateContext();
        Author julie = context.Authors.Single(a => a.Name == "Julie");

        var byNavigation = new Book { Title = "A", Author = julie };
        var byKey = new Book { Title = "B", AuthorId = julie.Id };
        var byCollection = new Book { Title = "C" };
        julie.Books.Add(byCollection);

        context.Books.AddRange(byNavigation, byKey);
        context.SaveChanges();
        return [byNavigation.AuthorId, byKey.AuthorId, byCollection.AuthorId];
    }

    // Fix-up: after DetectChanges the navigation on the other side is filled in, without any query.
    public static (bool inCollection, bool referenceSet) FixupWorksWithoutQuery(LibraryDatabase db)
    {
        using LibraryContext context = db.CreateContext();
        Author jon = context.Authors.Single(a => a.Name == "Jon");

        var book = new Book { Title = "New" , AuthorId = jon.Id };
        context.Books.Add(book);
        return (jon.Books.Contains(book), ReferenceEquals(book.Author, jon));
    }

    // A new parent with new children: one SaveChanges inserts the parent first and fills the keys.
    public static (int authorId, int[] bookAuthorIds) NewGraph(LibraryDatabase db)
    {
        using LibraryContext context = db.CreateContext();
        var author = new Author { Name = "Eric", Books = [new Book { Title = "X" }, new Book { Title = "Y" }] };
        context.Authors.Add(author);
        context.SaveChanges();
        return (author.Id, author.Books.Select(b => b.AuthorId).ToArray());
    }
}

public static class OneToOneFixup
{
    // Gotcha: in ONE context a second dependent replaces the tracked one, so no unique-index error appears.
    public static (int saved, int profiles, string bio) SecondProfileReplacesFirst(LibraryDatabase db)
    {
        using LibraryContext context = db.CreateContext();
        Author jon = context.Authors.Include(a => a.Profile).Single(a => a.Name == "Jon");
        context.Profiles.Add(new AuthorProfile { AuthorId = jon.Id, Bio = "replacement" });
        int saved = context.SaveChanges();
        return (saved, context.Profiles.Count(), context.Profiles.Single().Bio!);
    }
}
```

The continuation of `Program.cs`:

```csharp
// 3. Three ways to connect a book to an author.
Console.WriteLine("author ids: " + string.Join(", ", Fixup.ThreeWaysToConnect(library)));
```

```text
author ids: 2, 2, 2
```

Walk-through. In `ThreeWaysToConnect` book A is connected via the navigation `Author = julie`, book B via the key `AuthorId = julie.Id`, book C by adding to `julie.Books`. After `SaveChanges` all three have `2` in `AuthorId`, Julie's key. The choice of method depends on what is at hand: a key is convenient when the parent object is not in memory (for example only an identifier arrived), a navigation when the object is already loaded.

## Fix-up

For objects the context already tracks, EF Core synchronizes the two ends of a relationship itself: this is called **fix-up**. The continuation of `Program.cs`:

```csharp
// 4. Fix-up keeps both ends in sync without a query.
var (inCollection, referenceSet) = Fixup.FixupWorksWithoutQuery(library);
Console.WriteLine($"fix-up: in collection {inCollection}, reference set {referenceSet}");
```

```text
fix-up: in collection True, reference set True
```

Walk-through. The book was created with only the key `AuthorId = jon.Id` and added to the context. There was no database query, but in the tracked Jon's `Books` collection the book appeared, and `book.Author` now holds a reference to him. Fix-up works only with what is tracked: an object not loaded into the context does not appear in a collection. That is why the collection `customer.Orders` stays empty without loading: to fill it with data from the database an explicit `Include` is needed ([module 07](../07-loading-related-data/basics.en.md)).

## The whole graph

Adding a parent with new children inserts everyone and fills in the keys. The end of `Program.cs`:

```csharp
// 5. A new parent with new children.
var (authorId, bookAuthorIds) = Fixup.NewGraph(library);
Console.WriteLine($"graph: author id {authorId}, books point to {string.Join(", ", bookAuthorIds)}");
```

```text
graph: author id 3, books point to 3, 3
```

Walk-through. One `SaveChanges` inserted the author and two books. The parent is inserted first, the database issues it `Id = 3`, and EF Core writes this value into `AuthorId` of both books ([module 04](../04-saving-data/basics.en.md#an-object-graph)).

## When to use

| Situation | What to take |
|---|---|
| One entity belongs to several others (a customer's orders) | one-to-many, the foreign key on the "many" side |
| The parent's identifier is needed but the object is not loaded | assign the foreign key (`AuthorId`) without loading the object |
| Creating a parent and children together | a graph: `Add` the parent, keys fill in themselves |
| The relationship is optional by meaning | `int?` in the key and `?` on the navigation |
| One-to-one or many-to-many must be described | [advanced theory](advanced.en.md#one-to-one) |
| Keep references without a database-level relationship | just a column without a foreign key (no integrity guarantees) |

| Criterion | Foreign key + navigations (EF Core) | Foreign key only | Embedded document (JSON) |
|---|---|---|---|
| Integrity in the database | yes | yes | no |
| Convenience in code | high (`order.Customer`) | requires queries | high |
| Queries over related data | JOIN | manual JOIN | depends on the database |
| Suits | main relationships | simple cases | data that is read as a whole |

More on foreign keys and constraints in the database itself is in the [SQL](../../../sql/overview.en.md) track, and on document stores in [MongoDB](../../../mongodb/overview.en.md).

## Try it yourself

<details>
<summary>1. What changes in the schema if <code>public int? CustomerId</code> is declared in <code>Order</code>?</summary>

The relationship becomes optional: the `CustomerId` column allows `NULL`, and there is no cascade delete by default. Orders without a customer ("orphans") can appear in the database: this is done only if an order without a customer is acceptable by meaning.

</details>

<details>
<summary>2. What happens if the key is named non-standardly, for example <code>OwnerRef</code>, and <code>HasForeignKey</code> is not specified?</summary>

EF Core does not recognize `OwnerRef` as a foreign key and creates a second, **shadow** key `CustomerId` (it exists only in the model and database, not in the class), named after the navigation; it allows `NULL`, which means the relationship becomes optional. `OwnerRef` stays an ordinary column, and the data ends up in two different columns. A non-standard key name is always given through `HasForeignKey`.

</details>

<details>
<summary>3. Why is <code>customer.Orders.Count</code> 0 for a freshly loaded customer although the database has orders?</summary>

The context loads only what was requested. Fix-up connects only objects that are already tracked, and the orders were not loaded. An `Include(c => c.Orders)` or a separate query is needed ([module 07](../07-loading-related-data/basics.en.md)).

</details>

## Common beginner mistakes

- ❌ Expecting `customer.Orders` to fill itself → ✅ an `Include` or explicit loading is needed ([module 07](../07-loading-related-data/basics.en.md)).
- ❌ Declaring the foreign key as `int?` "to avoid trouble" → ✅ the relationship becomes optional and "orphans" appear in the database.
- ❌ Naming the key non-standardly without `HasForeignKey` → ✅ EF Core creates a second, shadow key.
- ❌ Assigning both the key and the navigation with different values → ✅ choose one way of connecting.
- ❌ Assuming cascade delete is enabled everywhere → ✅ check `DeleteBehavior`; it differs for optional relationships.
- ❌ Choosing one-to-one by habit when it is really one-to-many → ✅ determine the cardinality from the meaning of the domain.

## Summary

- A relationship consists of principal and dependent sides, a foreign key on the dependent side and navigations.
- By conventions EF Core finds a relationship from a navigation and a `<Navigation>Id` property; nullability is determined by the key type (`int` or `int?`).
- Objects can be connected by navigation, by key or by adding to a collection: the result is the same.
- Fix-up synchronizes navigations only for tracked objects; related data does not load itself.
- On `Add` of a parent with new children the keys are filled in automatically and the insert runs in one transaction.

**Next:** the relationships are described in code, but the database schema must be created and changed. [Migrations](../06-migrations/basics.en.md) show how EF Core keeps the history of schema changes.

## Related materials

- [Module overview](overview.en.md)
- Next level: [advanced theory](advanced.en.md): deletion, one-to-one, many-to-many, self-reference
- Before: [04 · Saving data](../04-saving-data/basics.en.md)
- Next module: [06 · Migrations](../06-migrations/basics.en.md)
- [C# · EF Core](../../../csharp/modules/15-ef-core/basics.en.md)
- [SQL: foreign keys](../../../sql/overview.en.md)

## Sources

- [Relationships](https://learn.microsoft.com/en-us/ef/core/modeling/relationships)
- [Foreign and principal keys](https://learn.microsoft.com/en-us/ef/core/modeling/relationships/foreign-and-principal-keys)
- [Relationship conventions](https://learn.microsoft.com/en-us/ef/core/modeling/relationships/conventions)
