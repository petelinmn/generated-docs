---
title: "Internals: advanced"
lang: en
track: entity-framework-core
kind: module
doc: advanced
slug: 15-internals
part: 3
tags: [ef-core, internals, expression-trees, iqueryable, model, detect-changes, snapshot, query-pipeline]
versions: "EF Core 11.0, .NET 11"
status: draft
updated: 2026-12-15
---

# Internals: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Code: [Ex03_Model.cs](code/Examples/Ex03_Model.cs).

## The model and metadata

From the `DbSet` properties, conventions, attributes and `OnModelCreating` EF Core builds the **model** (`IModel`). It is available through `context.Model` and holds entity types, properties, keys, relationships. Checked on the shop:

```csharp
IEntityType entity = context.Model.FindEntityType(typeof(Product))!;
entity.GetTableName();                           // "Products"
entity.FindPrimaryKey()!.Properties.Single().Name; // "Id"
entity.GetProperties().Select(p => $"{p.Name}:{p.ClrType.Name}");
// Id:Int32, CategoryId:Int32, Name:String, Price:Decimal, Stock:Int32
```

Foreign keys: `CategoryId->Category`, delete behavior `Cascade` (by convention for a required relationship). The entity types of the whole model: `Category, Customer, Order, OrderLine, Product`.

## The model is built once

Building a model is expensive, so the result is cached by context type. Two instances of one context see one model object (checked: `ReferenceEquals` gives `True`). `OnModelCreating` runs once per process for a context type, not for each instance. Consequence: you cannot use instance data in `OnModelCreating` (such as a tenant id) — the model is shared. For such cases there are filters with context parameters (see [advanced modeling](../11-advanced-modeling/basics.en.md)).

## Internal services

EF Core has its own service provider: the SQL generator, the query cache, the change tracker, factories. It is created from the options configuration and cached, so different contexts with the same configuration share it (and the query cache, see [performance](../13-performance/advanced.en.md)). You can reach the services through `IInfrastructure<IServiceProvider>`:

```csharp
IServiceProvider services = ((IInfrastructure<IServiceProvider>)context).Instance;
services.GetService(typeof(IModel));                    // not null
services.GetService(typeof(IQuerySqlGeneratorFactory)); // not null
```

The result is `(True, True)`. You do not need this in application code: it is an extension point for providers and libraries. Replacing services is `ReplaceService<TService, TImplementation>()`, a last resort.

## When you need to know this

| Situation | What it explains |
|---|---|
| A query "does not translate" | the expression tree and translation limits |
| A slow first query | compilation and the query cache |
| `OnModelCreating` with instance data | the model is shared, built once |
| A "magic" relationship | conventions, `context.Model.ToDebugString()` |

## Related materials

- [Basic level](basics.en.md), [expert level](expert.en.md).
- [Modeling basics](../02-modeling-basics/basics.en.md).

## Sources

See the list below.

## Related materials

- [Overview](overview.en.md), [basics](basics.en.md), [expert](expert.en.md)
- [C# · EF Core, advanced](../../../csharp/modules/15-ef-core/advanced.en.md)
- [LINQ in C#](../../../csharp/modules/07-linq/overview.en.md)

## Sources

- [Model building](https://learn.microsoft.com/en-us/ef/core/modeling/)
- [Dependency Injection and EF Core internals](https://learn.microsoft.com/en-us/ef/core/extensions/)
