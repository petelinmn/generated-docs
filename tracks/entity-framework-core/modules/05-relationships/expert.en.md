---
title: "Relationships: expert"
lang: en
track: entity-framework-core
kind: module
doc: expert
slug: 05-relationships
part: 1
tags: [ef-core, relationships, fixup, cascade-delete, interview]
versions: "EF Core 11.0, .NET 11"
status: draft
updated: 2026-12-15
---

# Relationships: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

- **Building a relationship.** When creating the model, EF Core walks the navigations and key properties, pairs the two ends and picks the dependent side: the one with the foreign key. If it cannot be determined, an exception is thrown while building the model — specify `HasForeignKey`.
- **Shadow keys.** If there is no key property, EF Core creates a shadow property `<Navigation>Id`.
- **Fix-up.** When the tracker gets an object (`Add`, `Attach`, a query result), it puts references into the navigations of tracked neighbors and sets the foreign key value. It runs during `DetectChanges`, without touching the database.
- **Cascade in two places.** `Cascade` is implemented both as `ON DELETE CASCADE` in the database schema and in the tracker: tracked dependents get the `Deleted` state. So the result depends on what is loaded and on whether EF Core created the schema.
- **Many-to-many.** The join entity is a "shared-type" entity with `Dictionary<string, object>` as its CLR type; its key is composite from the two foreign keys.

## Reference

| What | Detail |
|---|---|
| `HasOne` / `HasMany` | start configuring a relationship from the entity's point of view |
| `WithOne` / `WithMany` | the inverse end |
| `HasForeignKey(...)` | which property is the key; for one-to-one — `HasForeignKey<T>` |
| `HasPrincipalKey(...)` | reference an alternate key instead of the primary one |
| `IsRequired(bool)` | relationship optionality |
| `OnDelete(...)` | delete behavior (the table above) |
| `UsingEntity(...)` | configure the many-to-many join entity |
| `Navigation(...).AutoInclude()` | always load the navigation |
| `Include` / `ThenInclude` | load related data in a query |
| `Entry(e).Reference(...)` / `Collection(...)` | manage a navigation: `Load`, `IsLoaded`, `Query` |

## Gotchas

### Gotcha 1. A second profile in the same context raises no error

```csharp
Author jon = context.Authors.Include(a => a.Profile).Single(a => a.Name == "Jon");
context.Profiles.Add(new AuthorProfile { AuthorId = jon.Id, Bio = "replacement" });
context.SaveChanges();   // 2 rows touched: the old profile is deleted, the new one inserted
```

Result: `(2, 1, "replacement")`. Fix-up replaced the relationship, the old profile is deleted. The unique index fires only if the second insert comes from another context (there it is a `DbUpdateException`).

### Gotcha 2. `ClientSetNull` does not null what is not loaded

For an optional relationship the default nulls keys only of tracked dependents. Unloaded dependents stay, and the database either refuses the delete or leaves dangling references — depending on the constraint. The fix is `SetNull` at the database level or loading the dependents.

> ⚠️ Проверить: behavior not reproduced by a run, described from the documentation.

### Gotcha 3. Cascade "by itself" deletes what you did not load

After deleting customer Linus there are no orders of his in the database (`0`), although the code did not load them: `ON DELETE CASCADE` fires. It is convenient but not obvious when reading the code.

### Gotcha 4. The dangerous default cascade

Any required relationship is cascading by default: deleting a `Category` deletes all its `Product`s. For data with history set `Restrict` explicitly.

### Gotcha 5. Implicit many-to-many stores no relationship data

If you need the date a tag was added or an order, you need an explicit entity. Switching to it later changes the model and the migration.

### Gotcha 6. An unconventional key name without `HasForeignKey`

`Order.OwnerRef` instead of `CustomerId` — EF Core will not match it and will add a shadow `CustomerId`: the table ends up with two columns.

> ⚠️ Проверить: behavior not reproduced by a run, described from the documentation.

## Code review checklist

- [ ] The foreign key and required-ness are set explicitly (`int` vs `int?`, `HasForeignKey`).
- [ ] Delete behavior is chosen deliberately: for data with history — `Restrict`, not the default cascade.
- [ ] Are navigations needed on both sides? Extra inverse references are removed.
- [ ] A many-to-many join with its own data is an explicit entity.
- [ ] No assumption that navigations are filled without `Include`.

## Trade-offs and alternatives

| Approach | Pro | Con |
|---|---|---|
| Two-way navigations | convenient queries and graphs | harder serialization, cycles |
| Key only (no navigation) | a simple model | queries with an explicit `Join` |
| Implicit many-to-many | less code | no data in the relationship |
| Cascade in the database | fast, atomic | a risk of mass deletion |
| `Restrict` | safe | deleting by hand in the right order |

## Interview questions

**1. How does EF Core determine the dependent side of a relationship?**

<details><summary>Answer</summary>

The dependent side is the one with the foreign key property. If neither side has it, it cannot be determined: `HasForeignKey` is needed (for one-to-one — `HasForeignKey<T>`).

</details>

**2. How does a required relationship differ from an optional one?**

<details><summary>Answer</summary>

By the key type: `int` — required (`NOT NULL`, cascade by default), `int?` — optional (`NULL`, `ClientSetNull` by default). `IsRequired` also sets it.

</details>

**3. What is fix-up?**

<details><summary>Answer</summary>

Automatic reconciliation of navigations and keys of tracked objects without queries: add a book with `AuthorId` — it appears in `author.Books` (checked).

</details>

**4. What do `Cascade`, `Restrict`, `SetNull` do?**

<details><summary>Answer</summary>

Delete the dependents; forbid deleting the principal (`DbUpdateException`); null the dependents' foreign key (needs `int?`).

</details>

**5. (Trick) What happens if you add a second profile for an author in the same context?**

<details><summary>Answer</summary>

Fix-up replaces the relationship: the old profile is deleted, the new one inserted, no error. A unique index error comes only from another context.

</details>

**6. How does many-to-many work without an explicit entity?**

<details><summary>Answer</summary>

Two collection navigations; EF Core creates the join entity and table (`BookTag` with columns `BooksId`, `TagsId`).

</details>

**7. When is an explicit join entity needed?**

<details><summary>Answer</summary>

When the relationship has its own data (a date, a quantity, an order) or needs additional relationships to it.

</details>

**8. (Trick) Why are a customer's orders gone after deleting the customer although they were not loaded?**

<details><summary>Answer</summary>

The database performs the cascade (`ON DELETE CASCADE`), not the tracker. The tracker only marks the dependents that are loaded.

</details>

**9. How do you model an "employee — manager" hierarchy?**

<details><summary>Answer</summary>

A self-reference with `int? ManagerId`; the root has `NULL`. Queries over the optional navigation give a `LEFT JOIN`, so the root is not lost.

</details>

**10. How do you reference an alternate key instead of the primary one?**

<details><summary>Answer</summary>

`HasPrincipalKey(c => c.Code)`, provided an alternate key is configured on `Code` (`HasAlternateKey`).

</details>

**11. (Trick) Will EF Core load `customer.Orders` by itself?**

<details><summary>Answer</summary>

No: without `Include`, `Load` or lazy loading the collection is empty (checked: `0` versus `2`).

</details>

## Cheat sheet

```text
Key int           required relationship, Cascade
Key int?          optional, ClientSetNull
OnDelete          Cascade | Restrict | SetNull | ClientSetNull
One-to-one        a unique index on the foreign key
Many-to-many      two collections → the BookTag table by itself
Fix-up            no queries, tracked objects only
```

## Related materials

- [Overview](overview.en.md), [basics](basics.en.md), [advanced](advanced.en.md)
- [C# · EF Core, expert theory](../../../csharp/modules/15-ef-core/expert.en.md)

## Sources

- [Relationships](https://learn.microsoft.com/en-us/ef/core/modeling/relationships)
- [Cascade Delete](https://learn.microsoft.com/en-us/ef/core/saving/cascade-delete)
- [Changing foreign keys and navigations](https://learn.microsoft.com/en-us/ef/core/change-tracking/relationship-changes)
