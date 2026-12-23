---
title: "Modeling basics: basics"
lang: en
track: entity-framework-core
kind: module
doc: basics
slug: 02-modeling-basics
part: 1
tags: [ef-core, modeling, conventions, fluent-api, data-annotations, keys]
versions: "EF Core 11.0, .NET 11 (code verified on EF Core 10.0 and the .NET 10 SDK)"
status: draft
updated: 2026-12-23
---

# Modeling basics: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [01 · ORM and DbContext](../01-orm-and-dbcontext/basics.en.md) · **Time:** ~2 h

## What this module is about

In [module 01](../01-orm-and-dbcontext/basics.en.md) EF Core created the `Customers` table from the `Customer` class, and the columns, key and nullability appeared on their own. This is the work of the **model**: the description of which tables, columns, keys and relationships correspond to the classes. If the model is described inaccurately, mistakes show up late: a column turns out `NULL` instead of `NOT NULL`, a string gets unlimited length, a needed index is missing, and fixing it takes a migration on a live database.

The module answers these questions:

1. **What EF Core infers on its own** from a plain class (conventions).
2. **How to change the behavior** with attributes on the class or with Fluent API methods.
3. **Which one wins** if the settings contradict each other.
4. **How to check the result** without opening the database.

After the module you can describe an entity so that the schema matches the intent and verify it from the generated script. The next step is [LINQ queries](../03-querying-with-linq/basics.en.md): how to read data from these tables.

## Preparation

The project from [module 01](../01-orm-and-dbcontext/basics.en.md#preparation) is needed (`dotnet new console` and the `Microsoft.EntityFrameworkCore.Sqlite` package). Put the files `Ex01_Conventions.cs`, `Ex03_DataAnnotations.cs` and `Ex02_FluentApi.cs` from the sections below next to `Program.cs`; ready-made versions are in [code/Examples/](code/Examples/), tests are in [code/Tests/](code/Tests/) (`dotnet test` in the `code/` folder). The helper `ModelingHelpers.Open()` (opens an in-memory SQLite database) is defined at the end of `Ex01_Conventions.cs`. `Program.cs` is assembled in parts. All examples require `<Nullable>enable</Nullable>` in the project (the default in the console project template).

## Conventions: a model without configuration

An analogy: an application form whose fields are already filled with defaults. You fill in only what differs from the usual. When building the model EF Core applies **conventions**: a set of rules such as "a property named `Id` is the key". Conventions read the class and infer the schema, and the three configuration methods below override them in turn:

```mermaid
flowchart LR
    A["C# class"] --> B["1. Conventions<br/>(defaults)"]
    B --> C["2. Attributes<br/>(on the class)"]
    C --> D["3. Fluent API<br/>(OnModelCreating)"]
    D --> E["Model → schema"]
```

The file `Ex01_Conventions.cs` has two entities without any configuration and a context:

```csharp
// Example: what EF Core infers from a plain class without any configuration (conventions).
// Module: entity-framework-core/02-modeling-basics (basics)
// Tests: dotnet test --filter "FullyQualifiedName~Ex01"
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace Examples;

public class Product
{
    public int Id { get; set; }                  // primary key by convention: "Id" or "<Type>Id"

    public required string Name { get; set; }    // non-nullable reference type -> NOT NULL

    public string? Description { get; set; }     // nullable reference type -> NULL

    public decimal Price { get; set; }           // value type -> NOT NULL

    public int? StockLevel { get; set; }         // nullable value type -> NULL

    public DateTime CreatedUtc { get; set; }

    public bool IsActive { get; set; }

    public Category Category { get; set; } = null!;   // navigation, not a column

    public int CategoryId { get; set; }               // foreign key by convention: "<Navigation>Id"
}

public class Category
{
    public int CategoryId { get; set; }          // "<Type>Id" is also recognised as the key

    public required string Title { get; set; }

    public List<Product> Products { get; set; } = [];
}

public class ConventionsContext(DbContextOptions<ConventionsContext> options) : DbContext(options)
{
    public DbSet<Product> Products => Set<Product>();

    // Category has no DbSet, but it is reachable from Product, so EF Core adds it to the model.
}

public static class Conventions
{
    public static string Script()
    {
        using SqliteConnection connection = ModelingHelpers.Open();
        using ConventionsContext context = new(new DbContextOptionsBuilder<ConventionsContext>().UseSqlite(connection).Options);
        return context.Database.GenerateCreateScript();
    }

    // Tables in the model: Category was discovered through the navigation, its table is named after the class.
    public static List<string> TableNames()
    {
        using SqliteConnection connection = ModelingHelpers.Open();
        using ConventionsContext context = new(new DbContextOptionsBuilder<ConventionsContext>().UseSqlite(connection).Options);
        return context.Model.GetEntityTypes().Select(e => e.GetTableName()!).Order().ToList();
    }
}

public static class ModelingHelpers
{
    public static SqliteConnection Open()
    {
        var connection = new SqliteConnection("DataSource=:memory:");
        connection.Open();
        return connection;
    }
}
```

`Script()` prints the schema for the model (the `GenerateCreateScript()` method from [module 01](../01-orm-and-dbcontext/basics.en.md#what-sql-goes-to-the-database)), `TableNames()` the table names in the model. The beginning of `Program.cs`:

```csharp
using Examples;

// 1. A class without any configuration.
Console.WriteLine(Conventions.Script());
Console.WriteLine("tables: " + string.Join(", ", Conventions.TableNames()));
```

```text
CREATE TABLE "Category" (
    "CategoryId" INTEGER NOT NULL CONSTRAINT "PK_Category" PRIMARY KEY AUTOINCREMENT,
    "Title" TEXT NOT NULL
);

CREATE TABLE "Products" (
    "Id" INTEGER NOT NULL CONSTRAINT "PK_Products" PRIMARY KEY AUTOINCREMENT,
    "Name" TEXT NOT NULL,
    "Description" TEXT NULL,
    "Price" TEXT NOT NULL,
    "StockLevel" INTEGER NULL,
    "CreatedUtc" TEXT NOT NULL,
    "IsActive" INTEGER NOT NULL,
    "CategoryId" INTEGER NOT NULL,
    CONSTRAINT "FK_Products_Category_CategoryId" FOREIGN KEY ("CategoryId") REFERENCES "Category" ("CategoryId") ON DELETE CASCADE
);

CREATE INDEX "IX_Products_CategoryId" ON "Products" ("CategoryId");

tables: Category, Products
```

Walk-through:

- **Key.** A property `Id` (or `<Type>Id`, like `CategoryId` in `Category`) becomes the primary key; for `int` it is auto-increment (`PRIMARY KEY AUTOINCREMENT`).
- **Nullability** comes from the type: `string` without `?` and value types (`decimal`, `bool`, `DateTime`) give `NOT NULL`, while `string?` and `int?` give `NULL` (`Description`, `StockLevel`). This needs `<Nullable>enable</Nullable>` in the project; without it all reference types are considered nullable.
- **Navigation + foreign key.** The `Category` property (a "navigation", a reference to a related object) together with `CategoryId` forms the foreign key `FK_Products_Category_CategoryId`. A required relationship deletes dependent rows together with the principal one by default (`ON DELETE CASCADE`): see [module 05](../05-relationships/basics.en.md). EF Core also added the foreign-key index `IX_Products_CategoryId` itself.
- **Discovered entities.** `Category` has no `DbSet` of its own, but it is reachable from `Product`, so it entered the model. The tables are named `Category` (after the class, since there is no `DbSet`) and `Products` (after the `DbSet` property), as the last line showed.
- **SQLite types.** `decimal` and `DateTime` are stored as `TEXT`: this is how SQLite stores them, while server databases get `decimal(18,2)` and `datetime2`. The column type depends on the provider.

## Attributes (data annotations)

When conventions do not fit, configuration can be written right on the class with **attributes** from the namespaces `System.ComponentModel.DataAnnotations` and `...Schema`. The file `Ex03_DataAnnotations.cs`:

```csharp
// Example: the same kind of configuration with data annotations, and what wins when both are used.
// Module: entity-framework-core/02-modeling-basics (basics, advanced)
// Tests: dotnet test --filter "FullyQualifiedName~Ex03"
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace Examples;

[Table("books")]
public class Book
{
    [Key]
    public int BookNumber { get; set; }

    [Required, MaxLength(200)]
    public string Title { get; set; } = "";

    [Column("isbn13", TypeName = "TEXT"), StringLength(13, MinimumLength = 13)]
    public string? Isbn { get; set; }

    [Precision(10, 2)]
    public decimal Price { get; set; }

    [NotMapped]
    public string Label => $"{Title} ({Isbn})";
}

public class AnnotationsContext(DbContextOptions<AnnotationsContext> options) : DbContext(options)
{
    public DbSet<Book> Books => Set<Book>();
}

// The Fluent API overrides annotations: here the annotation says 200, the fluent call says 50.
public class OverrideContext(DbContextOptions<OverrideContext> options) : DbContext(options)
{
    public DbSet<Book> Books => Set<Book>();

    protected override void OnModelCreating(ModelBuilder modelBuilder) =>
        modelBuilder.Entity<Book>().Property(b => b.Title).HasMaxLength(50);
}

public static class Annotations
{
    public static string Script()
    {
        using SqliteConnection connection = ModelingHelpers.Open();
        using var context = new AnnotationsContext(new DbContextOptionsBuilder<AnnotationsContext>().UseSqlite(connection).Options);
        return context.Database.GenerateCreateScript();
    }

    public static (int? fromAnnotation, int? afterFluent) TitleMaxLength()
    {
        using SqliteConnection connection = ModelingHelpers.Open();
        using var plain = new AnnotationsContext(new DbContextOptionsBuilder<AnnotationsContext>().UseSqlite(connection).Options);
        using var overridden = new OverrideContext(new DbContextOptionsBuilder<OverrideContext>().UseSqlite(connection).Options);
        int? Length(DbContext c) => c.Model.FindEntityType(typeof(Book))!.FindProperty(nameof(Book.Title))!.GetMaxLength();
        return (Length(plain), Length(overridden));
    }
}
```

The main attributes: `[Key]` (key), `[Required]` (mandatory), `[MaxLength]` and `[StringLength]` (length), `[Table]` and `[Column]` (table and column names), `[Precision]` (decimal precision), `[NotMapped]` (the property is not stored). The continuation of `Program.cs`:

```csharp
// 2. Data annotations.
Console.WriteLine(Annotations.Script());
```

```text
CREATE TABLE "books" (
    "BookNumber" INTEGER NOT NULL CONSTRAINT "PK_books" PRIMARY KEY AUTOINCREMENT,
    "Title" TEXT NOT NULL,
    "isbn13" TEXT NULL,
    "Price" TEXT NOT NULL
);
```

Walk-through. The table is named `books`, as `[Table]` says; `BookNumber` became the key although the name is not `Id`, thanks to `[Key]`; the `isbn13` column got its name from `[Column]`; the `Label` property is marked `[NotMapped]` and has no column. The length (`MaxLength(200)`, `StringLength(13...)`) is not visible in the SQLite schema: the `TEXT` type has no length, but the value is kept in the model and on server databases ends up in the column type (`nvarchar(200)`, `varchar(200)`). The downside of attributes is that domain classes depend on the `System.ComponentModel.DataAnnotations` namespaces; attributes also cannot do everything (composite keys, indexes and default values are configured differently).

## Fluent API

The **Fluent API** is a set of `ModelBuilder` calls in the `OnModelCreating` method. It can do everything attributes can and more: composite keys, indexes, default values, precision, complex relationships. To keep the method from growing, each entity's configuration is moved into a separate class implementing `IEntityTypeConfiguration<T>`. The file `Ex02_FluentApi.cs`:

```csharp
// Example: configuring the model with the Fluent API and IEntityTypeConfiguration<T>.
// Module: entity-framework-core/02-modeling-basics (basics, advanced)
// Tests: dotnet test --filter "FullyQualifiedName~Ex02"
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Examples;

public class Customer
{
    public int Id { get; set; }

    public required string FullName { get; set; }

    public required string Email { get; set; }

    public string? InternalNote { get; set; }

    public decimal CreditLimit { get; set; }

    public DateTime RegisteredUtc { get; set; }

    // Computed from other data: no column is needed.
    public string Display => $"{FullName} <{Email}>";
}

// One class per entity keeps OnModelCreating short and the configuration discoverable.
public class CustomerConfiguration : IEntityTypeConfiguration<Customer>
{
    public void Configure(EntityTypeBuilder<Customer> builder)
    {
        builder.ToTable("customers");
        builder.HasKey(c => c.Id);

        builder.Property(c => c.FullName).HasMaxLength(100).IsRequired();
        builder.Property(c => c.Email).HasMaxLength(254).HasColumnName("email_address");
        builder.HasIndex(c => c.Email).IsUnique();

        builder.Property(c => c.CreditLimit).HasPrecision(18, 2).HasDefaultValue(100m);
        builder.Property(c => c.RegisteredUtc).HasDefaultValueSql("CURRENT_TIMESTAMP");

        builder.Ignore(c => c.InternalNote);
        builder.Ignore(c => c.Display);
    }
}

public class FluentContext(DbContextOptions<FluentContext> options) : DbContext(options)
{
    public DbSet<Customer> Customers => Set<Customer>();

    protected override void OnModelCreating(ModelBuilder modelBuilder) =>
        // Finds every IEntityTypeConfiguration<T> in the assembly; one call replaces N lines.
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(FluentContext).Assembly, c => c.Namespace == typeof(CustomerConfiguration).Namespace && c.Name == nameof(CustomerConfiguration));
}

public static class Fluent
{
    public static FluentContext Create(SqliteConnection connection) =>
        new(new DbContextOptionsBuilder<FluentContext>().UseSqlite(connection).Options);

    public static string Script()
    {
        using SqliteConnection connection = ModelingHelpers.Open();
        using FluentContext context = Create(connection);
        return context.Database.GenerateCreateScript();
    }

    // A database default is applied only if the property still holds the CLR default (0 for decimal);
    // after SaveChanges EF Core reads the generated value back into the object.
    public static (decimal beforeSave, decimal afterSave, decimal afterReload) DefaultValueBehaviour()
    {
        using SqliteConnection connection = ModelingHelpers.Open();
        using FluentContext context = Create(connection);
        context.Database.EnsureCreated();
        var customer = new Customer { FullName = "Ada Lovelace", Email = "ada@example.com" };
        decimal before = customer.CreditLimit;
        context.Customers.Add(customer);
        context.SaveChanges();

        using FluentContext other = Create(connection);
        return (before, customer.CreditLimit, other.Customers.Single().CreditLimit);
    }
}
```

`CustomerConfiguration.Configure` lists the settings: the table `customers`, lengths, the column name `email_address`, a unique index, precision and default values (`HasDefaultValue(100m)`, `HasDefaultValueSql("CURRENT_TIMESTAMP")`), and two properties excluded from the model (`Ignore`). The `ApplyConfigurationsFromAssembly` call in the context finds all such classes in the assembly, so there is no need to list them in `OnModelCreating`. The continuation of `Program.cs`:

```csharp
// 3. Fluent API in a configuration class.
Console.WriteLine(Fluent.Script());
var (before, afterSave, afterReload) = Fluent.DefaultValueBehaviour();
Console.WriteLine($"CreditLimit: before {before}, after SaveChanges {afterSave}, reloaded {afterReload}");
```

```text
CREATE TABLE "customers" (
    "Id" INTEGER NOT NULL CONSTRAINT "PK_customers" PRIMARY KEY AUTOINCREMENT,
    "FullName" TEXT NOT NULL,
    "email_address" TEXT NOT NULL,
    "CreditLimit" TEXT NOT NULL DEFAULT '100.0',
    "RegisteredUtc" TEXT NOT NULL DEFAULT (CURRENT_TIMESTAMP)
);

CREATE UNIQUE INDEX "IX_customers_email_address" ON "customers" ("email_address");

CreditLimit: before 0, after SaveChanges 100.0, reloaded 100.0
```

Walk-through. The schema has everything set in the configuration: the table name, the renamed column, the default values, the unique index. `InternalNote` and `Display` have no columns. The last line shows a subtlety of default values: while the object is not saved, `CreditLimit` is `0`, the language default for `decimal`. It is by this "zero" that EF Core understands the value was not set and does not send it in the `INSERT`, letting the database substitute its own; after `SaveChanges` the value `100.0` read back is written into the object. A side effect: you cannot explicitly assign `0` to such a property, it is replaced by the default.

## Which one wins

If the same property is configured in several ways, the "later" one wins: the Fluent API overrides attributes, and attributes override conventions. The continuation of `Program.cs`:

```csharp
// 4. Fluent API wins over annotations.
var (fromAnnotation, afterFluent) = Annotations.TitleMaxLength();
Console.WriteLine($"Title max length: annotation {fromAnnotation}, with fluent call {afterFluent}");
```

```text
Title max length: annotation 200, with fluent call 50
```

Walk-through. The `Book` class has `[MaxLength(200)]`, and the second context additionally calls `HasMaxLength(50)`: the resulting length is 50. That is why the methods can be combined: simple things are set by attributes or conventions, while the non-standard ones and the ones that must be overridden are set by the Fluent API.

## When to use

| Method | When it fits |
|---|---|
| Conventions | everything they do correctly: key `Id`, nullability by type, relationships by names |
| Attributes | simple cases where the domain's dependency on a namespace is not a problem; convenient because the setting is next to the property |
| Fluent API | indexes, composite keys, precision, default values, everything non-standard; the domain stays "clean" |
| `IEntityTypeConfiguration<T>` classes | there are many entities: one configuration class per entity |

| Criterion | Conventions | Attributes | Fluent API |
|---|---|---|---|
| Amount of code | none | small | more |
| Capabilities | basic | partial | all |
| Domain depends on EF/attributes | no | yes | no |
| Where the setting is visible | in the class itself | next to the property | in a separate place |
| Overrides others | no | conventions | conventions and attributes |

Example of a choice: an application with a few dozen entities usually uses conventions and `IEntityTypeConfiguration<T>`; a small service or prototype uses attributes. Relationships and cascades are in [module 05](../05-relationships/basics.en.md), complex modeling (inheritance, owned types) in [module 11](../11-advanced-modeling/basics.en.md). Data types and constraints in the database itself are in the [SQL](../../../sql/overview.en.md) track.

## Try it yourself

<details>
<summary>1. What changes in the <code>Products</code> schema if <code>?</code> is removed from <code>Description</code> (<code>string Description</code>)?</summary>

The column becomes `"Description" TEXT NOT NULL`: a type without `?` with nullable context enabled means a mandatory value. The rule matches what was covered in [module 01](../01-orm-and-dbcontext/basics.en.md): nullability is inferred from the type.

</details>

<details>
<summary>2. What happens when saving a customer with an explicit <code>CreditLimit = 0</code>?</summary>

The database ends up with `100.0`: the value `0` equals the default of the `decimal` type, EF Core treats it as "not set", does not send it in the `INSERT`, and the database substitutes its own. To allow an explicit zero the property is made `decimal?` or the default is changed.

</details>

<details>
<summary>3. How to define a composite key with attributes?</summary>

With the attribute `[PrimaryKey(nameof(OrderId), nameof(LineNumber))]` on the class (since EF Core 7) or through the Fluent API: `HasKey(l => new { l.OrderId, l.LineNumber })`. When the key is composite, `[Key]` on the properties is not used. Kinds of keys are in the [advanced theory](advanced.en.md#kinds-of-keys).

</details>

## Common beginner mistakes

- ❌ Forgetting the key of an entity → ✅ `InvalidOperationException: The entity type 'A' requires a primary key to be defined...`: add an `Id` property or `HasKey`; for a keyless entity there is `HasNoKey` (a separate topic).
- ❌ Not enabling the nullable context → ✅ without `<Nullable>enable</Nullable>` all reference types are nullable and `string` gives a `NULL` column.
- ❌ Configuring what a convention already does → ✅ look at `GenerateCreateScript()` before adding a setting.
- ❌ Expecting `[MaxLength]` to validate input → ✅ it affects the schema while `SaveChanges` does not validate values; input validation is a separate layer.
- ❌ Assigning an explicit zero to a property with a database default → ✅ use a nullable type or remove the default.
- ❌ Scattering one entity's settings across different places → ✅ one `IEntityTypeConfiguration<T>` class per entity.

## Summary

- The model defines the schema: EF Core builds it from the classes by conventions, and attributes and the Fluent API refine it.
- Conventions give the key by the name `Id`/`<Type>Id`, nullability by type (with nullable enabled) and foreign keys by navigations.
- Attributes are handy for simple things but bind the domain to namespaces; the Fluent API can do everything and overrides the other methods.
- Entity configuration is moved into `IEntityTypeConfiguration<T>` classes, and `ApplyConfigurationsFromAssembly` finds them.
- The result can always be checked with `GenerateCreateScript()` without a database.

**Next:** the table schema is ready, and now data must be read from it. [LINQ queries](../03-querying-with-linq/basics.en.md) shows how filters, projections and sorting turn into SQL.

## Related materials

- [Module overview](overview.en.md)
- Next level: [advanced theory](advanced.en.md): configuration classes, precedence, default values, kinds of keys
- Before: [01 · ORM and DbContext](../01-orm-and-dbcontext/basics.en.md)
- Next module: [03 · LINQ queries](../03-querying-with-linq/basics.en.md)
- [C# · EF Core, basics](../../../csharp/modules/15-ef-core/basics.en.md)
- [C# · Types and variables](../../../csharp/modules/02-types-and-variables/overview.en.md)
- [SQL: schema and constraints](../../../sql/overview.en.md)

## Sources

- [Creating and Configuring a Model](https://learn.microsoft.com/en-us/ef/core/modeling/)
- [Entity Properties](https://learn.microsoft.com/en-us/ef/core/modeling/entity-properties)
- [Keys](https://learn.microsoft.com/en-us/ef/core/modeling/keys)
