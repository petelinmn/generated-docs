---
title: "Advanced modeling"
lang: en
track: entity-framework-core
kind: module
doc: overview
slug: 11-advanced-modeling
part: 2
levels: [1, 2, 3, 4, 5, 6]
tags: [ef-core, owned-types, inheritance, tph, tpt, tpc, value-conversion, json-columns, query-filters]
versions: "EF Core 11.0, .NET 11"
status: draft
updated: 2026-12-15
---

# Advanced modeling

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

When simple entities are not enough: value objects are stored as owned types, class hierarchies are mapped to tables (TPH, TPT, TPC), values are transformed by converters, documents go into JSON columns, and soft delete and multitenancy are expressed with global query filters.

## Key ideas

- **Owned types** (`OwnsOne`) — value objects in the owner's table: `Home_Street`, `Home_City`.
- **Inheritance:** TPH (one table and a `Discriminator`, the default), TPT (a table per type), TPC (a table per concrete type).
- **Value converters:** `HasConversion` — an enum as a string, a value object as text.
- **Shadow properties:** a column without a class property, accessed through `EF.Property` and `Entry`.
- **JSON columns:** `OwnsOne(...).ToJson()` — a document in one column, still queryable.
- **Global filters:** `HasQueryFilter` adds a condition to every query; `IgnoreQueryFilters` turns it off.
- **Named filters** can be turned off by name without touching the others.

## Minimal example

```csharp
modelBuilder.Entity<Client>(b =>
{
    b.OwnsOne(c => c.Home);                          // Home_Street, Home_City
    b.Property(c => c.Tier).HasConversion<string>(); // "Gold"
});
```

## When to use and when not

- ✅ Owned types and converters — for value objects (address, money, email).
- ✅ TPH — the default for hierarchies; TPT/TPC — when you need normalization or clean tables.
- ❌ Global filters for business rules that are not needed everywhere.
- ❌ JSON columns as a replacement for a normal schema for data that is often searched and joined.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | owned types, converters, shadow properties |
| [2. Advanced](advanced.en.md) | TPH, TPT, TPC and their SQL |
| [3. Expert](expert.en.md) | global filters, JSON columns, gotchas, interview questions, a code review checklist |
| [4. Self-check](quiz.en.md) | a quiz and [exercises](exercises.en.md) |
| [5. Runnable examples](code/) | `code/Examples/` and `code/Solutions/` |
| [6. Tests](code/) | `code/Tests/` — `dotnet test` in the `code/` folder |

## Related materials

- Next: [12 · Raw SQL](../12-raw-sql/overview.en.md)
- Previous module: [Transactions](../10-transactions/overview.en.md)
- [Modeling basics](../02-modeling-basics/overview.en.md)
- [Interceptors and auditing](../16-interceptors-and-auditing/overview.en.md): soft delete and tenants through interceptors
- [Track glossary](../../glossary.en.md)
- [11 · Inheritance and custom types (SQLAlchemy)](../../../sqlalchemy/modules/11-inheritance-and-custom-types/overview.en.md)
