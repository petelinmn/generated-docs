---
title: "Data access patterns: expert"
lang: en
track: software-design
kind: module
doc: expert
slug: 09-data-access-patterns
part: 2
tags: [repository,unit-of-work,data-mapper,active-record,service-layer,dto,specification,n-plus-one]
versions: "C# 15 (.NET 11); Python 3.12+ (checked on 3.15)"
status: verified
updated: 2026-12-02
---

# Data access patterns: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced](advanced.en.md) theory. The patterns come from the catalogue "Patterns of Enterprise Application Architecture" (Fowler, 2002) and Evans's book on domain-driven design.

## Reference

### Patterns

| Pattern | Purpose | Key idea |
|---|---|---|
| **Repository** | access to aggregates as a collection | the interface in the domain, the implementation in infrastructure |
| **Unit of Work** | atomic application of a set of changes | tracks changes, one `Commit` |
| **Data Mapper** | translation between objects and rows | the domain does not know the storage |
| **Active Record** | the object knows how to save itself | a table row = an object |
| **Service Layer** | the boundary of application scenarios | one operation = one scenario and transaction |
| **DTO** | carrying data across a boundary | no behaviour, only fields |
| **Specification** | a selection condition as an object | combined with `And/Or/Not` |
| **Identity Map** | one object per row in a session | prevents duplicates of one record |
| **Lazy Load** | deferred loading of related data | loaded on first access |

### Idioms: C# and Python

| Pattern | C# | Python |
|---|---|---|
| Repository | an interface + an implementation, `DbSet<T>` | a `Protocol` + an implementation |
| Unit of Work | `DbContext.SaveChanges` | `Session.commit` (SQLAlchemy) |
| Data Mapper | EF Core (entity configuration), Dapper by hand | SQLAlchemy (imperative mapping) |
| Active Record | base classes with `Save()` | the Django ORM |
| DTO | `record` | `dataclass`, `TypedDict`, `pydantic` models |
| Specification | `Expression<Func<T,bool>>` | ORM conditions, predicate objects |

## Internals

- **A Unit of Work keeps lists of new, changed and deleted objects** and executes them in one transaction on `Commit` (in the example — on a copy of the data).
- **An Identity Map guarantees one object per record within a session:** a repeated read returns the same object, not a new one.
- **A lazy sequence** (`yield`, a generator) runs on enumeration; the connection may be closed by then (verified).
- **The number of queries in N+1 grows linearly** with the number of records (verified: 3 books — 4 queries, batch loading — 2).
- **A specification as an expression tree** is translated by the ORM into SQL, and as a delegate it runs in memory.

## Gotchas

### 1. An entity leak through serialization

A serializer takes all public fields of an entity, including the password hash (verified: `PasswordHash` ended up in the JSON). The fix is a DTO.

### 2. N+1 is invisible on small data

With 3 records the difference is 4 queries against 2; with 10,000 — 10,001 against 2. It is noticeable only under load, so queries are counted in tests.

### 3. A lazy fetch after the connection is closed

A repository returned a lazy sequence and the connection closed: the error shows up on enumeration, far from where it was created (verified).

### 4. A repository that returns `IQueryable`

The caller completes the query: storage details leaked into business code and execution happens at an unexpected moment.

### 5. A Unit of Work that lives longer than a request

A long-lived context accumulates tracked objects: memory grows and data goes stale. In the web the context lives for one request ([scoped](../07-dependency-injection/overview.en.md)).

## Trade-offs and alternatives

- **Your own repository against the ORM directly:** a repository gives isolation and tests but duplicates ORM features.
- **Data Mapper against Active Record:** domain purity against simplicity.
- **A service layer against logic in the domain:** the service layer coordinates, the rules stay in the domain.
- **A DTO against showing an entity:** a DTO adds mapping code but protects the contract.
- **Specifications against a set of repository methods:** specifications are more flexible, methods read more simply.

## Interview questions

<details><summary>1. What is a Repository?</summary>

An abstraction that gives access to domain objects as a collection and hides the storage method.

→ [Basics](basics.en.md#repository--a-collection-in-domain-terms)

</details>

<details><summary>2. What is a Unit of Work?</summary>

A pattern that collects changes and applies them atomically ("all or nothing"). In EF Core `DbContext` plays the role.

→ [Basics](basics.en.md#unit-of-work--applying-changes-atomically)

</details>

<details><summary>3. How does Data Mapper differ from Active Record?</summary>

In Data Mapper a separate mapper translates between the object and the storage and the domain stays clean; in Active Record the object saves itself.

→ [Advanced theory](advanced.en.md#data-mapper-against-active-record)

</details>

<details><summary>4. Is a repository needed over EF Core?</summary>

`DbContext` already implements Unit of Work and Repository; your own repository is justified for complex aggregates and tests without a database, for simple CRUD it is excessive.

→ [Advanced theory](advanced.en.md#repository-and-orm)

</details>

<details><summary>5. What is a Service Layer?</summary>

A layer of application scenarios: a method is one scenario and one transaction; controllers stay thin.

→ [Basics](basics.en.md#service-layer--the-boundary-of-a-scenario)

</details>

<details><summary>6. What is a DTO for?</summary>

To pass only the needed fields across a boundary and not expose an entity; the API contract does not depend on the domain.

→ [Basics](basics.en.md#dto--data-across-a-boundary)

</details>

<details><summary>7. Gotcha: what happens if you serialize an entity with a password hash?</summary>

The hash goes into the response (in the example — into the JSON). A DTO is needed.

→ [Expert theory](expert.en.md#gotchas)

</details>

<details><summary>8. What is the N+1 problem and how do you solve it?</summary>

1 query for the list and N for the related records. The fix: eager loading or a batch query by a set of keys.

→ [Advanced theory](advanced.en.md#the-n1-problem)

</details>

<details><summary>9. Gotcha: why must a repository return materialized collections?</summary>

A lazy sequence runs on enumeration, possibly after the connection is closed.

→ [Advanced theory](advanced.en.md#lazy-queries-and-a-closed-connection)

</details>

<details><summary>10. What is wrong with returning `IQueryable` from a repository?</summary>

The caller completes the query, storage details leak and execution happens at an unexpected moment.

→ [Expert theory](expert.en.md#gotchas)

</details>

<details><summary>11. What is a Specification and where is it executed?</summary>

A selection condition as an object. As an expression tree the ORM translates it into SQL; as a delegate it runs in memory after the fetch.

→ [Advanced theory](advanced.en.md#specification-and-queries)

</details>

<details><summary>12. Gotcha: why must a Unit of Work not live longer than a request?</summary>

It accumulates tracked objects: memory grows and data goes stale. In the web the context is scoped.

→ [Expert theory](expert.en.md#gotchas)

</details>

## Cheat sheet

| Pattern | In one phrase |
|---|---|
| Repository | a collection of domain objects |
| Unit of Work | atomic application of changes |
| Data Mapper | a separate object ↔ row translation |
| Service Layer | a scenario = a transaction |
| DTO | only the needed fields across a boundary |
| Specification | a selection condition as an object |

## Related materials

- Before: [basic](basics.en.md) and [advanced theory](advanced.en.md)
- Earlier in the track: [08 · Code smells and refactoring](../08-code-smells-and-refactoring/expert.en.md), [07 · Dependency injection](../07-dependency-injection/expert.en.md)
- Roadmap: [the "Software design" track](../../overview.en.md)

## Sources

- [Patterns of Enterprise Application Architecture — catalogue (Fowler)](https://martinfowler.com/eaaCatalog/)
- [DbContext Class — EF Core](https://learn.microsoft.com/en-us/dotnet/api/microsoft.entityframeworkcore.dbcontext)
- [Session Basics — SQLAlchemy](https://docs.sqlalchemy.org/en/20/orm/session_basics.html)
