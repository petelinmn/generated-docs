---
title: "Advanced modeling: expert"
lang: en
track: entity-framework-core
kind: module
doc: expert
slug: 11-advanced-modeling
part: 2
tags: [ef-core, owned-types, inheritance, tph, tpt, tpc, value-conversion, json-columns, query-filters]
versions: "EF Core 11.0, .NET 11"
status: draft
updated: 2026-12-15
---

# Advanced modeling: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Code: [Ex04_FiltersJson.cs](code/Examples/Ex04_FiltersJson.cs).

## Under the hood

- **A filter in a query.** A global filter is inserted into the expression tree as a `Where` for every access to the entity (including through navigations and `Include`), so it is visible in SQL: `WHERE NOT ("d"."IsDeleted")` (checked).
- **Named filters.** An entity may have several filters; `HasQueryFilter("SoftDelete", ...)` gives a name, `IgnoreQueryFilters(["SoftDelete"])` turns off only it.
- **`ExecuteUpdate`/`ExecuteDelete`.** The filter applies to them as well: of two documents one was updated (checked).
- **A JSON column.** `OwnsOne(...).ToJson()` maps an owned object to one column `Settings`; the value in the database is `{"Tags":["a","b"],"Theme":"dark"}`. Queries on inner values translate to the provider's JSON functions: `Where(d => d.Settings.Tags.Contains("a"))` found `keep`.
- **Converters and comparison.** For mutable values (lists, arrays) a `ValueComparer` is needed, otherwise `DetectChanges` will not notice an edit inside the value: it compares by reference.
- **Shadow keys and indexes.** A filter does not change unique indexes: a "soft-deleted" row keeps occupying the unique key value.

## Reference

| API | What it does |
|---|---|
| `OwnsOne` / `OwnsMany` | owned types; `ToJson()` — into a JSON column |
| `HasConversion(...)` / `HasConversion<T>()` | a value converter |
| `ValueComparer<T>` | comparison and copying for mutable values |
| `Property<T>("Name")` | a shadow property |
| `UseTphMappingStrategy` / `UseTptMappingStrategy` / `UseTpcMappingStrategy` | the inheritance strategy |
| `HasDiscriminator` | the discriminator's name and values |
| `HasQueryFilter([name,] expr)` | a global (named) filter |
| `IgnoreQueryFilters([names])` | turn off all or the named ones |
| `HasDefaultValue`, `HasComputedColumnSql` | default values and computed columns |

## Gotchas

### Gotcha 1. A filter acts on navigations too

A query `Include(o => o.Doc)` will not return a "deleted" document; the related row disappears, and a required relationship returns `null` or loses the parent. Check filters at both ends of a relationship.

> ⚠️ Проверить: the filter's behavior with `Include` through a required relationship is described from the documentation.

### Gotcha 2. `IgnoreQueryFilters()` removes all filters

An unnamed call turns off both soft delete and, for example, the tenant: a data leak between tenants. Use names (`IgnoreQueryFilters(["SoftDelete"])`) — checked, returns `keep` and `gone`.

### Gotcha 3. Uniqueness with soft delete

A filter hides the row but a unique index sees it: you cannot create a record with the same key. Use a filtered index (`HasFilter`) where the database supports it.

### Gotcha 4. Mutable values in converters

A list in a converter without a `ValueComparer`: changing the contents does not mark the entity as changed.

### Gotcha 5. TPT and TPC without registered descendants

An abstract root with no concrete types in the model — `InvalidOperationException` (checked).

### Gotcha 6. A JSON column does not replace a schema

Indexes and constraints on document fields depend on the provider; frequent queries on them are better moved to ordinary columns.

## Code review checklist

- [ ] Value objects are owned types or converters, not entities with an `Id`.
- [ ] The inheritance strategy is chosen deliberately (TPH by default); descendants are registered in the model.
- [ ] All global filters are named; places with `IgnoreQueryFilters()` are checked for data leaks.
- [ ] Unique indexes agree with soft delete.
- [ ] Converters of mutable values have a `ValueComparer`; nullability is considered.
- [ ] A JSON column is only for data that does not need frequent joins and indexes.
- [ ] Shadow properties are not used where an explicit model is needed.

## Trade-offs and alternatives

| Approach | Pro | Con |
|---|---|---|
| An owned type | no extra table | no identity of its own |
| TPH | the fastest | many `NULL`s |
| TPT | a clean schema | joins |
| TPC | no joins per type | `UNION` by the base type |
| A JSON column | a flexible schema | weaker indexes and constraints |
| A global filter | the rule in one place | hidden magic, leak risk |

## Interview questions

**1. How does an owned type differ from an ordinary entity?**

<details><summary>Answer</summary>

It has no identity of its own and no `DbSet`; it lives in the owner's table (or a JSON column) and is loaded with it.

</details>

**2. The three inheritance strategies and their tables?**

<details><summary>Answer</summary>

TPH — one table with a `Discriminator`; TPT — a table per type; TPC — a table per concrete type (checked).

</details>

**3. (Trick) What happens if you do not register the descendants with TPT?**

<details><summary>Answer</summary>

`InvalidOperationException`: an abstract type cannot be instantiated without concrete descendants.

</details>

**4. What does a value converter do and when is a `ValueComparer` needed?**

<details><summary>Answer</summary>

It transforms a value on write and read; a comparer is needed for mutable values so the tracker notices inner edits.

</details>

**5. What is a shadow property?**

<details><summary>Answer</summary>

A model property without a member in the CLR class: the column exists, access is through `EF.Property` and `Entry` (checked).

</details>

**6. How do global filters work?**

<details><summary>Answer</summary>

A condition is added to every query on the entity; visible in SQL as `WHERE NOT ("d"."IsDeleted")`.

</details>

**7. (Trick) Does the filter apply to `ExecuteUpdate`?**

<details><summary>Answer</summary>

Yes: only the visible row was updated (checked: `1`).

</details>

**8. How do you turn off one of several filters?**

<details><summary>Answer</summary>

Name the filters and call `IgnoreQueryFilters(["SoftDelete"])`.

</details>

**9. What does a JSON column store and how do you query it?**

<details><summary>Answer</summary>

The owned type's document in one column; queries on its fields translate to the provider's JSON functions.

</details>

**10. Why does soft delete break unique indexes?**

<details><summary>Answer</summary>

The index sees hidden rows too; the fix is a filtered index or a composite key with a flag.

</details>

**11. When should you choose TPC?**

<details><summary>Answer</summary>

When queries almost always go to concrete types and you need clean tables without joins.

</details>

## Cheat sheet

```text
OwnsOne                  a value object in the owner's table (Home_City)
HasConversion            enum → string, Email → text
TPH / TPT / TPC          one table / a table per type / per concrete type
HasQueryFilter("Name")   a global filter; IgnoreQueryFilters(["Name"])
OwnsOne(...).ToJson()    a document in one column
```

## Related materials

- [Overview](overview.en.md), [basics](basics.en.md), [advanced](advanced.en.md)
- [C# · EF Core, expert](../../../csharp/modules/15-ef-core/expert.en.md)
- [Modeling basics](../02-modeling-basics/overview.en.md)

## Sources

- [Global Query Filters](https://learn.microsoft.com/en-us/ef/core/querying/filters)
- [Owned Entity Types (JSON)](https://learn.microsoft.com/en-us/ef/core/modeling/owned-entities#mapping-owned-types-to-json)
- [Value Comparers](https://learn.microsoft.com/en-us/ef/core/modeling/value-comparers)
