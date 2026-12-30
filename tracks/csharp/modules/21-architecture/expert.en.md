---
title: "Application architecture: expert"
lang: en
track: csharp
kind: module
doc: expert
slug: 21-architecture
part: 3
tags: [bounded-context, context-map, anti-corruption-layer, outbox-pattern, inbox-pattern, saga, architecture-tests, modular-monolith, microservices, event-sourcing, conways-law, interview-questions]
versions: ".NET 11, C# 15"
status: verified
updated: 2026-12-30
---

# Application architecture: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md) · [5–6. Code and tests](code/)

**Prerequisites:** [basic](basics.en.md) and [advanced](advanced.en.md) theory. **Time:** ~1.5 h.

## Strategic DDD

Tactical DDD (entities, aggregates) describes the structure of one model. **Strategic** DDD is how to divide a large system into models.

- A **bounded context** is a boundary inside which terms have one meaning. A "customer" in sales (contacts, discounts) and a "customer" in delivery (address, time) are different models; one shared model for everything turns into a bloated "god" class.
- A **context map** describes the relationships between contexts: a shared kernel, customer–supplier, conformist, and an **anti-corruption layer** (ACL) — a layer that translates a foreign model into yours so that a legacy or external system does not pollute the domain.
- **Subdomains:** core (the competitive advantage — put your best effort here), supporting and generic (authentication, payments — buy off the shelf).

| Context map relationship | Meaning |
|---|---|
| Partnership | two teams succeed or fail together and plan changes jointly |
| Shared kernel | a small shared part of the model, changed only by agreement |
| Customer–supplier | the downstream context's needs are part of the upstream's plans |
| Conformist | the downstream context takes the upstream model as is |
| Anti-corruption layer | the downstream context translates a foreign model into its own |
| Open host service + published language | the upstream context publishes a documented protocol for all consumers |
| Separate ways | no integration: duplication is cheaper than coupling |

A context usually corresponds to a module of a monolith or a service, and the code boundaries should coincide with the model boundaries.

## Events and consistency

A **domain event** is a fact inside a context; an **integration event** is a message between contexts/services (a contract, versioned, not exposing internals). The problem: saving an aggregate to the database and **reliably** publishing an event are two operations with a possible failure between them (saved but not published — or vice versa). The solution is the **Outbox** pattern: the event is written to a table in the same transaction as the aggregate change, and a separate process reads the table and publishes messages (at least once, so consumers must be idempotent).

**Eventual consistency:** between aggregates and services data is reconciled not instantly but through events; the user interface and business rules must live with this. Distributed transactions (2PC) are usually avoided; long scenarios use **sagas** (chains of local transactions with compensations).

**Event sourcing** stores not the current state but the sequence of events from which it is restored; it gives an audit trail and a "time machine" but complicates queries and event schema migration. Apply it selectively, not by default.

## Outbox and Inbox in EF Core

An interceptor of `SaveChanges` turns the events accumulated by aggregates into rows of an `Outbox` table, so the data and the events are written by one `SaveChanges` — one transaction ([EF Core: interceptors](../../../entity-framework-core/modules/16-interceptors-and-auditing/overview.en.md)):

```csharp
// Turns aggregate events into outbox rows inside the same SaveChanges (and so the same transaction).
public sealed class OutboxInterceptor : SaveChangesInterceptor
{
    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(DbContextEventData e, InterceptionResult<int> result, CancellationToken ct = default)
    {
        var db = e.Context!;
        foreach (var order in db.ChangeTracker.Entries<Order>().Select(x => x.Entity).ToList())
        {
            foreach (var ev in order.Events)
                db.Set<OutboxMessage>().Add(new OutboxMessage { Type = ev.GetType().Name, Payload = JsonSerializer.Serialize(ev, ev.GetType()) });
            order.ClearEvents();
        }
        return base.SavingChangesAsync(e, result, ct);
    }
}

public sealed class OutboxMessage { public Guid Id { get; set; } = Guid.CreateVersion7(); public string Type { get; set; } = ""; public string Payload { get; set; } = ""; public DateTimeOffset? ProcessedAt { get; set; } }
public sealed class InboxMessage { public Guid MessageId { get; set; } }   // the key is the message id

// in OnModelCreating: a strongly typed id is stored as its Guid
b.Entity<Order>().Property(x => x.Id).HasConversion(id => id.Value, v => new OrderId(v));
b.Entity<Order>().Ignore(x => x.Events);
b.Entity<InboxMessage>().HasKey(x => x.MessageId);
```

Verified on SQLite (EF Core 11.0.0):

- after `Place()` and one `SaveChangesAsync` the database had `orders=1 outbox=1 type=OrderPlaced`;
- a `SaveChanges` that added a new order and a duplicate of an existing key failed with `DbUpdateException`, and neither the new order nor its outbox row appeared (`orders=1 outbox=1`);
- a relay that "sent" a message and crashed before marking `ProcessedAt` sent it again on the next run: `deliveries=2 distinct=1` — this is "at least once";
- a consumer that first inserts the message id into an `Inbox` table with that id as the key handled the message once: the second insert failed with `DbUpdateException` (`duplicate ignored`, `handled=1`). In real code the side effect and the inbox row are written in one transaction;
- the strongly typed `OrderId` with `HasConversion` is stored as a `Guid` and works in queries (`Where(x => x.Id == id)` found the order).

Ready implementations: the transactional outbox of [MassTransit](../../libraries/masstransit/overview.en.md) and of other message buses; the same pattern on PostgreSQL — in the [outbox recipe](../../../postgresql/recipes/outbox/overview.en.md).

## Sagas: choreography and orchestration

| | Choreography | Orchestration |
|---|---|---|
| Who drives | each service reacts to events and publishes its own | a coordinator (a state machine) sends commands and waits for replies |
| Coupling | low, but the scenario is spread across services | the scenario is in one place, the coordinator knows all participants |
| Fits | 2–3 steps | long scenarios with branches, timeouts and compensations |
| In .NET | event handlers | MassTransit state machines, durable workflows |

Compensation is not a rollback: it is a new business action ("refund the payment"), and it must be idempotent as well. More: [distributed transactions](../../../system-design/modules/10-distributed-transactions/overview.en.md).

## Monolith, modular monolith, microservices

| Option | Pros | Cons |
|---|---|---|
| A monolith without structure | starts fast | a "big ball of mud", hard to change |
| **A modular monolith** | module boundaries and one deployment, cheap debugging | needs discipline of boundaries (architecture tests) |
| Microservices | independent deployment and scaling, autonomous teams | distributed complexity: network, consistency, observability, contract versions |

In practice: start with a modular monolith and extract services when there is a real need (different pace of change, load, teams). **Conway's law:** a system's structure mirrors the organization's communication structure; service boundaries should follow contexts and teams, not layers.

## A repository on top of EF Core, and what about the mediator

- **`DbContext` already implements a "unit of work" and repositories** (`DbSet<T>`): an extra `IRepository<T>` layer over it often merely duplicates the API. Justified reasons: a port in the application layer to isolate from the ORM and for testability (like `IOrderRepository` above), queries with domain meaning. A universal `IRepository<T>` with `GetAll()` is usually harmful: queries leak.
- **A mediator hides control flow:** a `SendAsync` call does not show which code will run; finding the handler through `MakeGenericType` and `dynamic` costs time and drags in a dependency (in the verified solution `dynamic` added a reference to `Microsoft.CSharp` to `Application`, and the architecture test caught it). If there are few commands, a direct service call is simpler; if there are many — use a ready library or a generator ([20 · Reflection and source generators](../20-reflection-and-source-generators/overview.en.md)).
- **Validation:** formal (input format) — at the boundary; business invariants — in the domain; do not duplicate the same rule in three layers without need.

## Architecture tests with NetArchTest

Checks of assembly references (the [advanced theory](advanced.en.md#architecture-tests)) see only the assemblies. NetArchTest.Rules (1.3.2) checks dependencies and conventions of types:

```csharp
[Fact]
public void Domain_DoesNotDependOnOuterLayers()
{
    var result = Types.InAssembly(typeof(Domain.Order).Assembly)
        .ShouldNot().HaveDependencyOnAny("Application", "Infrastructure", "Microsoft.EntityFrameworkCore")
        .GetResult();
    Assert.True(result.IsSuccessful);
}

[Fact]
public void Handlers_AreSealed_AndNamedHandler()
{
    var result = Types.InAssembly(typeof(Application.Mediator).Assembly)
        .That().ImplementInterface(typeof(Application.IRequestHandler<,>))
        .Should().BeSealed().And().HaveNameEndingWith("Handler")
        .GetResult();
    Assert.True(result.IsSuccessful, string.Join(", ", result.FailingTypeNames ?? []));
}
```

Verified: both tests pass on the teaching solution, and the rule "`Infrastructure` must not depend on `Application`" applied to the infrastructure assembly fails, and `FailingTypeNames` contains `Infrastructure.InMemoryOrderRepository`. ArchUnitNET is an alternative with a richer language of rules.

## Reference

| Concept | In brief |
|---|---|
| The dependency rule | dependencies point to the domain |
| Port / adapter | an interface at the consumer / an implementation in an outer layer |
| Aggregate | a consistency boundary, changes through the root |
| CQRS | separate write and read models |
| Outbox | the event is written in one transaction with the data |
| Saga | a chain of local transactions with compensation |
| Bounded context | the boundary of the meaning of terms |
| ACL | a translation layer between models |
| Modular monolith | modules with hard boundaries in one deployment |
| Inbox / idempotent consumer | the id of a processed message is stored with a unique key |
| Strongly typed ID | `readonly record struct OrderId(Guid Value)` + `HasConversion` |
| Context map | partnership, shared kernel, customer–supplier, conformist, ACL, open host service, separate ways |
| Architecture tests | assembly references, NetArchTest, ArchUnitNET |

## Gotchas

**1. An anemic model.** Entities are sets of properties, logic is in services: invariants are lost (a check is a set of `if`s in different places).

**2. A leaky abstraction.** `IRepository<T>` returns `IQueryable<T>` — the consumer depends on the ORM again.

**3. An aggregate that is too big.** Locks and conflicts; reference other aggregates by identifier, not by object.

**4. An event without reliability.** The order is saved but the event is not sent (or vice versa): you need an Outbox.

**5. Excess architecture.** CQRS/DDD/layers for a CRUD form — cost without gain; complexity must grow with the domain.

**6. Boundaries violated "silently".** Without architecture tests a reference from `Domain` to infrastructure will one day appear (verified: the test found an unexpected `Microsoft.CSharp` reference because of `dynamic`).

**7. One shared "Common/Shared" project.** It becomes a dumping ground and couples contexts; share as little as possible.

**8. Microservices too early.** Distributed complexity before there is a need.

**9. Publishing right after `SaveChanges` is not an outbox.** If the process dies between saving and sending, the event is lost; the experiment above shows the other half: a relay that died after sending resends the message (`deliveries=2 distinct=1`), so the consumer without an inbox processes it twice.

**10. A domain event and an integration event are the same class.** The internal type becomes a public contract: renaming a property breaks other services. Map domain events to separate, versioned integration events.

**11. `dynamic` in the application layer.** It drags `Microsoft.CSharp` into the references (verified: `Application` references `Microsoft.CSharp` next to `Domain`) and moves errors to run time.

## Trade-offs and alternatives

| Approach | When it fits |
|---|---|
| A simple structure (folders, few layers) | small services, CRUD |
| Layered | typical business applications |
| Clean/Hexagonal | long-lived systems with rich logic and tests |
| Vertical slices | many independent scenarios, a team that likes whole features |
| DDD (tactics) | complex domain rules |
| Microservices | independent teams and load, a mature platform |

## Code review checklist

- Do dependencies point inward: does `Domain` reference nothing but the platform, do ports belong to the consumer?
- Are invariants inside the aggregate (closed setters, methods with checks), and not `if`s in handlers and controllers?
- Are other aggregates referenced by identifier, does one transaction change one aggregate?
- Are events published through an outbox in the same transaction, are consumers idempotent (an inbox or a natural key)?
- Are integration events separate, versioned contracts rather than domain types?
- Does a repository expose domain methods (`FindAsync(OrderId)`) rather than `IQueryable<T>`?
- Is the complexity justified: does a CRUD scenario have layers, CQRS and a mediator only because "that's how it's done"?
- Are the boundaries guarded by architecture tests in CI?

## Interview questions

<details><summary>1. What is the dependency rule?</summary>

Dependencies point inward, to the domain: the domain does not know about the database and the web; the application knows the domain but not a concrete database. The inversion is achieved with interfaces at the consumer.

</details>

<details><summary>2. How does Clean/Hexagonal differ from ordinary layered architecture?</summary>

In layered architecture the business layer often depends on the data layer. In Clean/Hexagonal the dependency is inverted: ports (interfaces) belong to the core, adapters implement them from outside.

</details>

<details><summary>3. What are an aggregate and an aggregate root?</summary>

A group of objects kept consistent as a whole (the boundary of invariants and a transaction); outside code changes it only through the root (`Order`), which protects the rules.

</details>

<details><summary>4. Entity and value object: what is the difference?</summary>

An entity is defined by identity (`OrderId`), a value object by its contents and is immutable (`Money`: verified — objects equal by value are equal).

</details>

<details><summary>5. What is an anemic model and why is it bad?</summary>

A model without behavior: logic lives outside entities. Invariants are smeared across services and easily violated.

</details>

<details><summary>6. What is CQRS and when is it needed?</summary>

Separating write models (commands) and read models (queries). It is needed when read and write requirements differ or the logic is complex; for simple CRUD it is excessive.

</details>

<details><summary>7. What is a bounded context?</summary>

A boundary inside which the model and terms are unambiguous. Different contexts may model a "customer" differently; between them are explicit contracts.

</details>

<details><summary>8. How do you reliably publish an event after saving data?</summary>

Outbox: write the event in the same transaction, and a separate process will publish it; consumers are idempotent ("at least once" delivery).

</details>

<details><summary>9. A monolith or microservices?</summary>

Start with a modular monolith and extract services when truly needed; microservices add network and organizational complexity.

</details>

<details><summary>10. How do you protect the architecture from erosion?</summary>

Architecture tests in CI (checking references between assemblies and namespaces); verified: three dependency tests and a reaction to an unexpected reference.

</details>

<details><summary>11. Trick question: is an `IRepository<T>` on top of `DbContext` needed?</summary>

Not necessarily: `DbContext` is already a unit of work. A port is needed for isolation and testability with a domain interface (`FindAsync(OrderId)`), while a universal repository with `IQueryable` leaks.

</details>

<details><summary>12. Trick question: the `Application` assembly got a reference to `Microsoft.CSharp`, although nobody added a package. Where from?</summary>

From `dynamic` in `Mediator`: the compiler adds the dependency (verified: `Application` references `Domain`, `Microsoft.Extensions.DependencyInjection.Abstractions`, `Microsoft.CSharp` and the platform). The architecture test found it; `dynamic` is replaced with a generator or explicit code.

</details>

<details><summary>13. How does an Inbox differ from an Outbox?</summary>

An outbox is on the sender's side: the event is stored in the same transaction as the data and is sent at least once. An inbox is on the receiver's side: the id of a processed message is stored with a unique key, so a repeated delivery is recognized and skipped (verified: the second insert gave `DbUpdateException`).

</details>

<details><summary>14. Choreography or orchestration of a saga?</summary>

Choreography (services react to each other's events) suits short scenarios and gives low coupling, but the process is spread across services. Orchestration (a coordinator state machine) keeps a long scenario with timeouts and compensations in one place. Compensations are new idempotent business actions, not rollbacks.

</details>

<details><summary>15. Trick question: is a strongly typed `OrderId` an obstacle for EF Core?</summary>

No: a value converter `HasConversion(id => id.Value, v => new OrderId(v))` stores it as a `Guid`, and LINQ queries with comparison work (verified). The gain: the compiler does not let you pass a `CustomerId` where an `OrderId` is expected.

</details>

## Related materials

- Back: [advanced theory](advanced.en.md). Check yourself: [quiz](quiz.en.md) and [exercises](exercises.en.md).
- [22 · Observability](../22-observability/overview.en.md) — tracing across services.
- [18 · Concurrency](../18-concurrency/overview.en.md) — concurrency of aggregates.
- [15 · EF Core](../15-ef-core/overview.en.md) — concurrency and transactions.
- [Kubernetes](../../../kubernetes/overview.en.md) — deploying microservices.
- [Software design · DDD](../../../software-design/modules/11-domain-driven-design/overview.en.md) and [architectural patterns](../../../software-design/modules/10-architectural-patterns/overview.en.md) — the same ideas independent of the language.
- [System design · distributed transactions](../../../system-design/modules/10-distributed-transactions/overview.en.md) and [event sourcing and CQRS](../../../system-design/modules/13-event-sourcing-and-cqrs/overview.en.md).
- [EF Core · patterns and architecture](../../../entity-framework-core/modules/17-patterns-and-architecture/overview.en.md) — repositories, unit of work, specifications.
- [MassTransit](../../libraries/masstransit/overview.en.md) — sagas and the transactional outbox.

## Sources

- [.NET microservices architecture](https://learn.microsoft.com/dotnet/architecture/microservices/)
- [The Outbox pattern](https://learn.microsoft.com/azure/architecture/best-practices/transactional-outbox-cosmos)
- [Saga](https://learn.microsoft.com/azure/architecture/patterns/saga)
- [Anti-corruption layer](https://learn.microsoft.com/azure/architecture/patterns/anti-corruption-layer)
- [Domain events: design and implementation](https://learn.microsoft.com/dotnet/architecture/microservices/microservice-ddd-cqrs-patterns/domain-events-design-implementation)
- [EF Core interceptors](https://learn.microsoft.com/ef/core/logging-events-diagnostics/interceptors)
- [NetArchTest](https://github.com/BenMorris/NetArchTest)
