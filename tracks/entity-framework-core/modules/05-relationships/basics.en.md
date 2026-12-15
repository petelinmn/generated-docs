---
title: "Relationships: basics"
lang: en
track: entity-framework-core
kind: module
doc: basics
slug: 05-relationships
part: 1
tags: [ef-core, relationships, foreign-key, navigation, fixup]
versions: "EF Core 11.0, .NET 11"
status: draft
updated: 2026-12-15
---

# Relationships: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on [modeling](../02-modeling-basics/basics.en.md) and [saving data](../04-saving-data/basics.en.md). Code: [Ex02_Conventions.cs](code/Examples/Ex02_Conventions.cs), [Ex03_Fixup.cs](code/Examples/Ex03_Fixup.cs), models — [Shop.cs](code/Examples/Shop.cs) and [Library.cs](code/Examples/Library.cs).

## What a relationship consists of

```mermaid
erDiagram
    CUSTOMER ||--o{ ORDER : "CustomerId"
    ORDER ||--o{ ORDERLINE : "OrderId"
```

- **Principal side** — the one whose key is referenced (`Customer`).
- **Dependent side** — the one holding the foreign key (`Order.CustomerId`).
- **Navigations**: `Order.Customer` (a reference) and `Customer.Orders` (a collection).

## What conventions decide

If there are navigations and a property `<Navigation>Id` (or `<Type>Id`), EF Core builds the relationship itself. For `Order → Customer` the result is the foreign key `CustomerId`, required, with cascade delete: `("CustomerId", true, Cascade)`.

```csharp
var fk = context.Model.FindEntityType(typeof(Order))!
    .GetForeignKeys().Single(k => k.PrincipalEntityType.ClrType == typeof(Customer));
// fk.Properties.Single().Name == "CustomerId", fk.IsRequired == true, fk.DeleteBehavior == Cascade
```

Optionality comes from the type: `int CustomerId` — a required relationship, `int? ManagerId` — an optional one.

## Three ways to connect objects

```csharp
var byNavigation = new Book { Title = "A", Author = julie };
var byKey        = new Book { Title = "B", AuthorId = julie.Id };
var byCollection = new Book { Title = "C" };
julie.Books.Add(byCollection);
```

After `SaveChanges` all three have the same `AuthorId` (checked). Choose what is convenient: the key when the parent object is not in memory, the navigation when it is.

## Fix-up

For objects that are already tracked, EF Core synchronizes the ends of a relationship itself:

```csharp
var book = new Book { Title = "New", AuthorId = jon.Id };
context.Books.Add(book);
// jon.Books.Contains(book) == true, book.Author == jon — no query was made
```

Result: `(True, True)`. Fix-up works only with what is tracked: an object not loaded into the context will not appear in the collection.

## The whole graph

`Add` of a parent with new children inserts everything and sets the keys: the two books of the new author have `AuthorId` equal to `author.Id` (checked).

## Common mistakes

- ❌ Expecting `customer.Orders` to fill itself → ✅ you need `Include` ([loading related data](../../overview.en.md#part-2-advanced-topics)).
- ❌ Declaring the foreign key as `int?` "to avoid trouble" → ✅ the relationship becomes optional and orphans can appear in the database.
- ❌ Naming the key unconventionally without `HasForeignKey` → ✅ EF Core creates a second, shadow key.

## Related materials

- [Overview](overview.en.md), [advanced](advanced.en.md), [expert](expert.en.md)
- [C# · EF Core](../../../csharp/modules/15-ef-core/basics.en.md)

## Sources

- [Relationships](https://learn.microsoft.com/en-us/ef/core/modeling/relationships)
- [Foreign and principal keys](https://learn.microsoft.com/en-us/ef/core/modeling/relationships/foreign-and-principal-keys)
- [Relationship conventions](https://learn.microsoft.com/en-us/ef/core/modeling/relationships/conventions)
