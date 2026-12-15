---
title: "Relationships: advanced"
lang: en
track: entity-framework-core
kind: module
doc: advanced
slug: 05-relationships
part: 1
tags: [ef-core, relationships, cascade-delete, one-to-one, many-to-many, self-reference]
versions: "EF Core 11.0, .NET 11"
status: draft
updated: 2026-12-15
---

# Relationships: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Code: [Ex04_DeleteBehavior.cs](code/Examples/Ex04_DeleteBehavior.cs), [Ex05_ManyToMany.cs](code/Examples/Ex05_ManyToMany.cs), [Ex06_Loading.cs](code/Examples/Ex06_Loading.cs).

## Delete behavior

`OnDelete` decides what happens to dependents when the principal is deleted.

| Value | What happens |
|---|---|
| `Cascade` | dependents are deleted (the default for a required relationship) |
| `Restrict` | deleting the principal is blocked if dependents exist |
| `SetNull` | the dependents' foreign key becomes `NULL` (needs `int?`) |
| `ClientSetNull` | the default for an optional relationship: nulls only tracked dependents, the database constraint has no cascade |
| `NoAction`, `ClientCascade`, `ClientNoAction` | rare variants where part of the work is left to the client |

Examples from the code (checked):

- Deleting customer Ada in the shop — cascade: `(2 customers, 3 orders, 4 lines)` remain; the orders and their lines are gone.
- `Restrict` on `Book → Author`: deleting an author with books gives `DbUpdateException`, the database still has 2 authors.
- `SetNull` on `Employee → Manager`: deleting the boss leaves two employees without a manager: `(2, 2)`.
- Cascade works at the database level: even if the orders were not loaded into the context, after deleting customer Linus there are none of his orders (`0`).

```csharp
modelBuilder.Entity<Book>()
    .HasOne(b => b.Author).WithMany(a => a.Books)
    .HasForeignKey(b => b.AuthorId)
    .OnDelete(DeleteBehavior.Restrict);
```

## One-to-one

The dependent side (`AuthorProfile`) holds the key `AuthorId`; a unique index is created on it — `IsUnique == true`. An author without a profile is allowed (`Profile == null`).

If the dependent side is not obvious (both classes have navigations and no keys), state it explicitly: `HasOne(...).WithOne(...).HasForeignKey<AuthorProfile>(p => p.AuthorId)`.

## Many-to-many

Two collections give a relationship without an explicit join entity:

```csharp
public List<Tag> Tags { get; set; } = [];     // in Book
public List<Book> Books { get; set; } = [];   // in Tag
```

- The table is called `BookTag`, the columns `BooksId` and `TagsId`.
- A query goes through the navigation and never mentions the table: `books.Where(b => b.Tags.Any(t => t.Name == "dotnet"))` → `C# in Depth`, `EF Core in Action`.
- `book.Tags.Add(tag)` inserts one join row: `(5, 6)`.
- Deleting a tag also deletes its join rows: `(5, 3)` — the two rows of the `data` tag.

If the relationship needs its own data (a date, a quantity), make an explicit entity and two one-to-many relationships — like `OrderLine` between `Order` and `Product`.

## Self-reference

`Employee.Manager` / `Employee.Reports` is a relationship of an entity with itself. `ManagerId` of type `int?` lets the root (the boss) have no manager. The query `Select(e => e.Name + ":" + (e.Manager == null ? "-" : e.Manager.Name))` gives `Ann:Boss`, `Bob:Boss`, `Boss:-`: an optional navigation translates to a `LEFT JOIN`, and rows without a manager are not lost.

## Reading related data

- Without `Include` the collection is empty: `(0, 2)` — before and after `Include` for Ada.
- `Include(c => c.Orders.Where(o => o.Status != OrderStatus.New))` loads only matching orders: one for Linus.

## Common mistakes

- ❌ Relying on the default cascade → ✅ for money, orders and audit use `Restrict`.
- ❌ Adding a second dependent in a one-to-one in the same context and expecting an error → ✅ see the gotchas in the [expert theory](expert.en.md).
- ❌ Modeling a relationship with attributes as an implicit many-to-many → ✅ an explicit entity is needed.

## Related materials

- [Overview](overview.en.md), [basics](basics.en.md), [expert](expert.en.md)
- [C# · EF Core, advanced theory](../../../csharp/modules/15-ef-core/advanced.en.md)

## Sources

- [Cascade Delete](https://learn.microsoft.com/en-us/ef/core/saving/cascade-delete)
- [One-to-one relationships](https://learn.microsoft.com/en-us/ef/core/modeling/relationships/one-to-one)
- [Many-to-many relationships](https://learn.microsoft.com/en-us/ef/core/modeling/relationships/many-to-many)
