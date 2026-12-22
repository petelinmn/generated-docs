---
title: "Patterns and architecture"
lang: en
track: entity-framework-core
kind: module
doc: overview
slug: 17-patterns-and-architecture
part: 3
levels: [1, 2, 3, 4, 5, 6]
tags: [ef-core, repository, unit-of-work, ddd, aggregate, cqrs, dapper, specification, domain-events, code-review]
versions: "EF Core 11.0, Dapper 2.1, .NET 11"
status: draft
updated: 2026-12-15
---

# Patterns and architecture

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

EF Core already implements two classic patterns: `DbContext` is a Unit of Work, `DbSet` is a repository. So the question is not "do we need a repository layer" but "what does it add". This module covers when it is justified (a repository per aggregate), how to model DDD aggregates with private state, how to separate reads from writes (CQRS), how to use Dapper next to EF Core and how to publish domain events after the commit.

## Key ideas

- **`DbContext` is the Unit of Work:** one `SaveChanges` is one transaction, however many aggregates it carries.
- **A repository per aggregate, not per table:** methods in the language of the domain (`OpenCartsOf`), not an `IQueryable` handed out.
- **The aggregate** holds its own invariants: private setters, a collection behind a field, changes through methods; only the root has a `DbSet`.
- **A specification** is a named, reusable query condition that can be tested on its own.
- **CQRS the simple way:** writes go through the aggregate, reads through an `AsNoTracking` projection or Dapper on the same connection.
- **Domain events** are collected by the aggregate and handed out by an interceptor after a successful commit.
- **Do not over-engineer upfront:** for simple CRUD applications a direct `DbContext` in the service beats a wrapper.

## Minimal example

```csharp
public void AddItem(string sku, int quantity, decimal unitPrice)
{
    ArgumentOutOfRangeException.ThrowIfNegativeOrZero(quantity);
    CartLine? existing = _lines.SingleOrDefault(l => l.Sku == sku);
    if (existing is null) _lines.Add(new CartLine(sku, quantity, unitPrice)); else existing.Increase(quantity);
}
```

## When to use and when not to

- ✅ A rich domain with rules: aggregates and a repository per root.
- ✅ List screens and reports: projections or Dapper instead of loading aggregates.
- ❌ A generic `IRepository<T>` over `DbSet<T>`: it duplicates `DbContext` and hides EF Core features.
- ❌ Patterns for their own sake in a small CRUD service.

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | Unit of Work and repository, an aggregate with invariants, mapping through a field |
| [2. Advanced](advanced.en.md) | specifications, domain events, CQRS, Dapper alongside |
| [3. Expert](expert.en.md) | aggregate boundaries, gotchas, code review walkthroughs, interview questions, checklist |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| [5. Runnable examples](code/) | `code/Examples/` and `code/Solutions/` |
| [6. Tests](code/) | `code/Tests/` — `dotnet test` in the `code/` folder |

## Related materials

- Previous module: [Interceptors and auditing](../16-interceptors-and-auditing/overview.en.md)
- Next module: [Migrations in production](../18-migrations-in-production/overview.en.md)
- Layers, aggregates and the outbox in an application: [C# · 21 · Application architecture](../../../csharp/modules/21-architecture/overview.en.md)
- [Saving data](../04-saving-data/overview.en.md), [Transactions](../10-transactions/overview.en.md)
- [Data access patterns](../../../software-design/modules/09-data-access-patterns/overview.en.md), [Domain-driven design](../../../software-design/modules/11-domain-driven-design/overview.en.md)
- [Track glossary](../../glossary.en.md)
