---
title: "Patterns and architecture: basics"
lang: en
track: entity-framework-core
kind: module
doc: basics
slug: 17-patterns-and-architecture
part: 3
tags: [ef-core, repository, unit-of-work, ddd, aggregate, cqrs, dapper, specification, domain-events, code-review]
versions: "EF Core 11.0, Dapper 2.1, .NET 11"
status: draft
updated: 2026-12-15
---

# Patterns and architecture: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on [saving data](../04-saving-data/basics.en.md) and [transactions](../10-transactions/basics.en.md). The patterns in general form are in [Data access patterns](../../../software-design/modules/09-data-access-patterns/overview.en.md). Code: [Domain.cs](code/Examples/Domain.cs), [Ex01_AggregateAndRepository.cs](code/Examples/Ex01_AggregateAndRepository.cs).

## DbContext is already a Unit of Work

A Unit of Work collects the changes of several objects and writes them together. This is exactly what `DbContext` does: changes accumulate in the tracker, `SaveChanges` sends them in one transaction. Verified with a commit counter: two repositories over one context, two carts, one `SaveChanges` — one commit (`TransactionCommitted` fired `1` time), and the table holds `2` carts.

`DbSet<T>` is a repository: an entry to queries on a type and the operations `Add`/`Remove`. So a generic `IRepository<T>` with `GetAll`, `Add`, `Save` adds almost nothing and hides `Include`, projections and bulk operations.

## A repository per aggregate

A justified repository is not "per table" but per aggregate root, and speaks the language of the domain:

```csharp
public interface ICartRepository
{
    Cart? Find(int id);
    IReadOnlyList<Cart> OpenCartsOf(string customer);
    void Add(Cart cart);
}
```

What such an interface gives: the query with `Include` is written once, the caller knows nothing about EF Core, the repository can be replaced in tests. Filtering runs in the database: for the query "Ada's carts" the tracker held `1` cart, not all `3` (with `GetAll().Where(...)` it is `3`).

## An aggregate with invariants

An aggregate is a group of objects that changes as a whole through its root. The root holds the rules itself:

```csharp
public void CheckOut()
{
    if (_lines.Count == 0) throw new InvalidOperationException("An empty cart cannot be checked out.");
    Status = CartStatus.CheckedOut;
}
```

Verified: a repeated `AddItem("book", ...)` merges lines (a cart of `book×1`, `book×2`, `pen×3` has `2` lines, `3` items of `book`, total `141`); zero quantity, an empty checkout and adding to an already checked-out cart are refused.

## How EF Core works with private state

- **Private setters** (`private set`) are used by EF Core when reading from the database.
- **A private parameterless constructor** is needed for EF Core to create the object.
- **A collection behind a field:** the public property returns `IReadOnlyList`, while EF Core fills the private field `_lines`: `HasField("_lines").UsePropertyAccessMode(PropertyAccessMode.Field)`.
- **Only the root in a `DbSet`:** lines are reached through the aggregate; the table `CartLines` is set with `ToTable`.

After writing and reading in a new context the cart came back with `2` lines and the status `CheckedOut`.

## Related materials

- [Advanced level](advanced.en.md): specifications, events, CQRS.
- [Relationships](../05-relationships/basics.en.md), [Transactions](../10-transactions/basics.en.md).
- [Domain-driven design](../../../software-design/modules/11-domain-driven-design/overview.en.md).

## Sources

- [Implementing the infrastructure persistence layer with Entity Framework Core](https://learn.microsoft.com/en-us/dotnet/architecture/microservices/microservice-ddd-cqrs-patterns/infrastructure-persistence-layer-implementation-entity-framework-core)
- [Backing fields](https://learn.microsoft.com/en-us/ef/core/modeling/backing-field)
