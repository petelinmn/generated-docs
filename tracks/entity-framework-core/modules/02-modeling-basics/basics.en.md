---
title: "Modelling basics: basics"
lang: en
track: entity-framework-core
kind: module
doc: basics
slug: 02-modeling-basics
part: 1
tags: [ef-core, model, conventions, fluent-api, data-annotations]
versions: "EF Core 11.0, .NET 11"
status: draft
updated: 2026-12-15
---

# Modelling basics: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [01 · ORM and DbContext](../01-orm-and-dbcontext/overview.en.md) · **Time:** ~1.5 h

## Why it matters

The model defines which tables, columns, keys and relationships EF Core creates and how it reads data. If the model is described imprecisely, errors surface late: a column is `NULL` instead of `NOT NULL`, a string gets an unlimited length, and a needed index is missing. So it helps to see the result: the `GenerateCreateScript()` method prints the schema for the model.

## Conventions: a model without configuration

```csharp
public class Product
{
    public int Id { get; set; }                  // primary key by convention: "Id" or "<Type>Id"

    public required string Name { get; set; }    // non-nullable reference type -> NOT NULL

    public string? Description { get; set; }     // nullable reference type -> NULL

    public decimal Price { get; set; }           // value type -> NOT NULL

    public int? StockLevel { get; set; }         // nullable value type -> NULL

    public Category Category { get; set; } = null!;   // navigation, not a column

    public int CategoryId { get; set; }               // foreign key by convention: "<Navigation>Id"
}
```

From this class without a single setting EF Core creates (an excerpt of the generated script for SQLite):

```text
CREATE TABLE "Products" (
    "Id" INTEGER NOT NULL CONSTRAINT "PK_Products" PRIMARY KEY AUTOINCREMENT,
    "Name" TEXT NOT NULL,
    "Description" TEXT NULL,
    "Price" TEXT NOT NULL,
    "StockLevel" INTEGER NULL,
    ...
    "CategoryId" INTEGER NOT NULL,
    CONSTRAINT "FK_Products_Category_CategoryId" FOREIGN KEY ("CategoryId") REFERENCES "Category" ("CategoryId") ON DELETE CASCADE
);
```

What worked here:

- **The key:** the `Id` property (or `<Type>Id`, like `CategoryId` in `Category`) becomes the primary key; an `int` gets auto-increment.
- **Required or not** comes from the type: `string` without `?` and value types are `NOT NULL`, `string?` and `int?` are `NULL`. This needs `<Nullable>enable</Nullable>` in the project.
- **A navigation + `CategoryId`** is a foreign key. A required relationship deletes dependent rows in cascade by default (`ON DELETE CASCADE`).
- **Discovered entities:** `Category` has no `DbSet` of its own, but it is reachable from `Product`, so it entered the model. The tables are `Category` (the class name) and `Products` (the `DbSet` property name).

Code: [Ex01_Conventions.cs](code/Examples/Ex01_Conventions.cs).

## Attributes (data annotations)

When conventions do not fit, the configuration can be written right on the class:

```csharp
[Table("books")]
public class Book
{
    [Key]
    public int BookNumber { get; set; }

    [Required, MaxLength(200)]
    public string Title { get; set; } = "";

    [Column("isbn13", TypeName = "TEXT"), StringLength(13, MinimumLength = 13)]
    public string? Isbn { get; set; }

    [NotMapped]
    public string Label => $"{Title} ({Isbn})";
}
```

The main ones: `[Key]`, `[Required]`, `[MaxLength]`, `[Table]`, `[Column]`, `[NotMapped]`. The downside of attributes is that the domain depends on the `System.ComponentModel.DataAnnotations` namespaces. Code: [Ex03_DataAnnotations.cs](code/Examples/Ex03_DataAnnotations.cs).

## Fluent API

The Fluent API is calls on `ModelBuilder` in the `OnModelCreating` method. It can do everything attributes can and more:

```csharp
protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    modelBuilder.Entity<Book>(book =>
    {
        book.ToTable("books");
        book.HasKey(b => b.BookNumber);
        book.Property(b => b.Title).HasMaxLength(200).IsRequired();
        book.HasIndex(b => b.Isbn).IsUnique();
    });
}
```

For a large number of entities the configuration is moved to configuration classes — see the [advanced theory](advanced.en.md#configuration-classes).

## What to choose

| Way | When |
|---|---|
| Conventions | everything they do correctly |
| Attributes | simple cases where the domain's dependency on the namespace does not matter |
| Fluent API | indexes, composite keys, precision, default values, everything non-standard |

## Beginner mistakes

- ❌ Forgetting a key on an entity → ✅ `InvalidOperationException: The entity type 'A' requires a primary key to be defined...`; add an `Id` property or `HasKey`, and for an entity without a key use `HasNoKey` (a separate topic).
- ❌ Not enabling the nullable context → ✅ without `<Nullable>enable</Nullable>` all reference types are treated as nullable, and `string` gives a `NULL` column.
- ❌ Configuring what a convention does → ✅ look at `GenerateCreateScript()` before adding a setting.
- ❌ Expecting `[MaxLength]` to validate input → ✅ it affects the schema and does not validate values at `SaveChanges`; validating user input is a separate layer.

## Related materials

- [Module overview](overview.en.md)
- [C# · EF Core, basics](../../../csharp/modules/15-ef-core/basics.en.md)
- [C# · Types and variables](../../../csharp/modules/02-types-and-variables/overview.en.md)
- [SQL: schema and constraints](../../../sql/overview.en.md)

## Sources

- [Creating and Configuring a Model](https://learn.microsoft.com/en-us/ef/core/modeling/)
- [Entity Properties](https://learn.microsoft.com/en-us/ef/core/modeling/entity-properties)
- [Keys](https://learn.microsoft.com/en-us/ef/core/modeling/keys)
