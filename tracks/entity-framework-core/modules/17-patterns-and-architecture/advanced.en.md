---
title: "Patterns and architecture: advanced"
lang: en
track: entity-framework-core
kind: module
doc: advanced
slug: 17-patterns-and-architecture
part: 3
tags: [ef-core, repository, unit-of-work, ddd, aggregate, cqrs, dapper, specification, domain-events, code-review]
versions: "EF Core 11.0, Dapper 2.1, .NET 11"
status: draft
updated: 2026-12-15
---

# Patterns and architecture: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md) and [interceptors](../16-interceptors-and-auditing/advanced.en.md). Code: [Domain.cs](code/Examples/Domain.cs), [Ex01_AggregateAndRepository.cs](code/Examples/Ex01_AggregateAndRepository.cs), [Ex02_Cqrs.cs](code/Examples/Ex02_Cqrs.cs).

## Specifications

A specification is an object holding a query condition: a name, reuse, a separate test. The condition is stored as an `Expression`, so EF Core translates it to SQL ([internals](../15-internals/basics.en.md)):

```csharp
var open = new Spec<Cart>(c => c.Status == CartStatus.Open);
var ofAda = new Spec<Cart>(c => c.Customer == "Ada");
IQueryable<Cart> query = open.And(ofAda).Apply(context.Carts);
```

Two specifications are glued into one condition (the parameter of the second expression is replaced with the parameter of the first): `WHERE "c"."Status" = 0 AND "c"."Customer" = 'Ada'`. Out of three carts (Ada open and checked out, Linus open) one came back — `Ada1`. Do not combine through `Expression.Invoke`: not every provider translates a lambda call.

## Domain events

The aggregate does not know about EF Core and does not publish events itself: it puts them into a list (`CartCheckedOut` on `CheckOut`). An interceptor hands them out **after** a successful commit:

```csharp
public override int SavedChanges(SaveChangesCompletedEventData eventData, int result)
{
    foreach (var entry in eventData.Context!.ChangeTracker.Entries<IEventSource>().ToList())
    {
        sink.AddRange(entry.Entity.Events);
        entry.Entity.ClearEvents();
    }
    return result;
}
```

Verified: before `SaveChanges` the receiver got `0` events, after — `1` (`Ada 90`: the customer and the total). If the write fails, `SavedChanges` is not called and no events go out.

## Separating reads from writes (CQRS)

Writes go through the aggregate and the repository, reads bypass them. A list screen reads not the aggregate but a projection:

```csharp
context.Carts.AsNoTracking()
    .Select(c => new CartSummary(c.Id, c.Customer, c.Lines.Count));
```

Verified: `(1, Ada, 2)` and `(2, Linus, 1)` came back, the tracker holds `0` entities, the SQL has a `COUNT(*)` subquery instead of loading rows. See [performance](../13-performance/basics.en.md).

## Dapper next to EF Core

When raw SQL is needed (reports, complex joins), Dapper takes the connection from EF Core:

```csharp
var connection = context.Database.GetDbConnection();
connection.Query<CartRow>("SELECT c.Id, c.Customer, COUNT(l.Id) AS Items FROM Carts c LEFT JOIN CartLines l ON l.CartId = c.Id GROUP BY c.Id, c.Customer");
```

Two points from the check. First, the type of a record constructor parameter must match the column type: SQLite returns integers as 64-bit, and `record CartSummary(int Id, string Customer, int Items)` gives `InvalidOperationException: A parameterless default constructor or one matching signature (System.Int64 Id, ...) is required` — so Dapper gets its own `CartRow(long Id, string Customer, long Items)`. Second, a raw command can join the EF Core transaction by passing `tx.GetDbTransaction()`: on `Commit` the outcome is `(3 carts, 0 lines for cart 2)`, on `Rollback` both the EF write and the raw `DELETE` are undone — `(2 carts, 1 line)`.

## Related materials

- [Basics](basics.en.md), [expert](expert.en.md).
- [Raw SQL](../12-raw-sql/advanced.en.md), [performance](../13-performance/advanced.en.md).
- [Data access patterns](../../../software-design/modules/09-data-access-patterns/overview.en.md).

## Sources

- [Interceptors](https://learn.microsoft.com/en-us/ef/core/logging-events-diagnostics/interceptors)
- [Using transactions](https://learn.microsoft.com/en-us/ef/core/saving/transactions)
- [Dapper](https://github.com/DapperLib/Dapper)
- [Domain events: design and implementation](https://learn.microsoft.com/en-us/dotnet/architecture/microservices/microservice-ddd-cqrs-patterns/domain-events-design-implementation)
