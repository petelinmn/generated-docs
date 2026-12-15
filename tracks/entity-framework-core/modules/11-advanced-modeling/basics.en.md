---
title: "Advanced modeling: basics"
lang: en
track: entity-framework-core
kind: module
doc: basics
slug: 11-advanced-modeling
part: 2
tags: [ef-core, owned-types, inheritance, tph, tpt, tpc, value-conversion, json-columns, query-filters]
versions: "EF Core 11.0, .NET 11"
status: draft
updated: 2026-12-15
---

# Advanced modeling: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on [modeling basics](../02-modeling-basics/basics.en.md). Code: [Ex02_Owned.cs](code/Examples/Ex02_Owned.cs), helper [Mem.cs](code/Examples/Mem.cs).

## Owned types

A value object with no identity of its own (an address) is stored in the owner's table:

```csharp
public record Address(string Street, string City);
modelBuilder.Entity<Client>().OwnsOne(c => c.Home);
```

The columns of the `Clients` table: `Id`, `Name`, `Home_Street`, `Home_City`, `Contact`, `Tier`, `LastSeen` — the owned type's properties got the prefix `Home_`. An owned object is always loaded together with its owner (no `Include`): `Home.City == "London"`. In queries its properties are available as ordinary ones: `Where(c => c.Home!.City == "London")`.

## Value converters

A converter transforms a value on write and read:

```csharp
b.Property(c => c.Contact).HasConversion(e => e!.Value, s => new Email(s));
b.Property(c => c.Tier).HasConversion<string>();
```

In the database: `Contact = 'ada@example.com'`, `Tier = 'Gold'` (checked through raw SQL). You can filter by the original type: EF Core translates `c.Tier == Tier.Gold` into a comparison with a string. Built-in converters: enum ↔ string, `bool` ↔ number, `Guid` ↔ string and others.

## Shadow properties

A column without a property in the class:

```csharp
b.Property<DateTime>("LastSeen");
context.Entry(client).Property("LastSeen").CurrentValue = stamp;
context.Clients.Select(c => EF.Property<DateTime>(c, "LastSeen"));
```

`typeof(Client).GetProperties()` has no `LastSeen`, but the table has the column and the value is saved. Used for service fields (a modification time, a user).

## Common mistakes

- ❌ An owned type with its own table without need → ✅ by default it lives in the owner's table.
- ❌ A converter without `null` handling → ✅ check nullability (`e!.Value` is fine when the property is not `null`).
- ❌ Searching by a shadow property without `EF.Property` → ✅ it is not available as a class member.

## Related materials

- [Overview](overview.en.md), [advanced](advanced.en.md), [expert](expert.en.md)
- [C# · EF Core, basics](../../../csharp/modules/15-ef-core/basics.en.md)
- [Modeling basics](../02-modeling-basics/overview.en.md)

## Sources

- [Owned Entity Types](https://learn.microsoft.com/en-us/ef/core/modeling/owned-entities)
- [Value Conversions](https://learn.microsoft.com/en-us/ef/core/modeling/value-conversions)
- [Shadow and Indexer Properties](https://learn.microsoft.com/en-us/ef/core/modeling/shadow-properties)
