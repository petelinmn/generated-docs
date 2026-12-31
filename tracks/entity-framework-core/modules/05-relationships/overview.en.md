---
title: "Relationships"
lang: en
track: entity-framework-core
kind: module
doc: overview
slug: 05-relationships
part: 1
levels: [1, 2, 3, 4, 5, 6]
tags: [ef-core, relationships, foreign-key, navigation, many-to-many, cascade-delete]
versions: "EF Core 11.0, .NET 11"
status: draft
updated: 2026-12-15
---

# Relationships

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

A relationship in EF Core is a foreign key in the database plus navigation properties in the classes. Usually it is enough to declare a navigation and a key property: EF Core works out the principal and dependent sides, optionality and delete behavior itself. One-to-many, one-to-one and many-to-many (with an implicit join table) are supported.

## Key ideas

- **The foreign key belongs to the dependent side:** `Order.CustomerId` points to `Customer.Id`; the navigations `Order.Customer` and `Customer.Orders` are two ends of one relationship.
- **The key type sets optionality:** `int` — required, `int?` — optional.
- **Delete behavior:** for a required relationship the default is `Cascade`, for an optional one `ClientSetNull`; change it with `OnDelete`.
- **One-to-one:** a unique index is placed on the foreign key.
- **Many-to-many:** two collection "skip navigations"; the join table is created automatically.
- **Fix-up:** EF Core fills in the opposite navigation for tracked objects by itself, without queries.
- **Navigations are not loaded on their own:** you need `Include` (details in the "Loading related data" module).

## Minimal example

```csharp
var author = new Author { Name = "Eric", Books = [new Book { Title = "X" }, new Book { Title = "Y" }] };
context.Authors.Add(author);
context.SaveChanges();   // book.AuthorId == author.Id for both books
```

## When to use and when not

- ✅ Navigations — for queries and saving graphs.
- ✅ An explicit `OnDelete(Restrict)` where cascade is dangerous.
- ❌ Do not add navigations "just in case": two-way references complicate serialization and graphs.
- ❌ A join table with its own data (a date, a quantity) needs an explicit entity, not an implicit relationship.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | navigations, foreign keys, conventions, fix-up, one-to-many |
| [2. Advanced](advanced.en.md) | delete behavior, one-to-one, many-to-many, self-references |
| [3. Expert](expert.en.md) | how a relationship is built, reference, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | a quiz and [exercises](exercises.en.md) |
| [5. Runnable examples](code/) | `code/Examples/` and `code/Solutions/` |
| [6. Tests](code/) | `code/Tests/` — `dotnet test` in the `code/` folder |

## Related materials

- Next: [06 · Migrations](../06-migrations/overview.en.md)
- Previous module: [Saving data](../04-saving-data/overview.en.md)
- [C# · EF Core](../../../csharp/modules/15-ef-core/overview.en.md) — the short version of the topic
- [SQL](../../../sql/overview.en.md) — foreign keys at the database level
- [Track glossary](../../glossary.en.md)
- [05 · Relationships (SQLAlchemy)](../../../sqlalchemy/modules/05-relationships/overview.en.md)
