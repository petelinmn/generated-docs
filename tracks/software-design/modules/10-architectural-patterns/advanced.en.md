---
title: "Architectural patterns: advanced"
lang: en
track: software-design
kind: module
doc: advanced
slug: 10-architectural-patterns
part: 2
tags: [layered-architecture,hexagonal-architecture,onion-architecture,clean-architecture,ports-and-adapters,dependency-rule]
versions: "C# 15 (.NET 11); Python 3.12+ (checked on 3.15)"
status: verified
updated: 2026-12-02
---

# Architectural patterns: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basic theory](basics.en.md).

## Comparing the patterns

| | Layered | Hexagonal | Onion | Clean |
|---|---|---|---|---|
| Direction of dependencies | top to bottom | inward, to the core | inward, to the domain | inward, to the entities |
| The domain depends on data | usually yes | no | no | no |
| The central notion | a layer | a port and an adapter | a ring with the domain model | the dependency rule |
| Complexity | low | medium | medium | higher |
| Best for | CRUD, small systems | many external systems | a complex domain | long-lived systems |

The differences are largely terminological: all three "inward-pointing" patterns express one idea — the domain does not depend on infrastructure. Choose not the name but the observance of the rule.

## Layering: strict and relaxed

A **strict** layered architecture lets a layer call only the adjacent lower one; a **relaxed** one lets it call any lower one. Strict isolates better but produces "pass-through" layers that merely call the lower one. If a layer does nothing of its own, merge it with its neighbour.

## Architecture tests

A structural rule is checked by code: "the domain does not refer to infrastructure", "controllers do not touch the database", "layers have no cycles". The check runs together with ordinary tests and fails on a violation. This way the rule does not depend on the reviewer's attention ([the example in the basics](basics.en.md#the-dependency-rule-and-architecture-tests)).

## Boundaries and models

Every boundary between rings is a place where models are usually **converted**: a domain entity, a storage model and an API DTO are different classes even if their fields coincide now. It costs mapping code but protects the core from outside changes: a table edit does not break the API, an API edit does not touch the domain. For small applications it is acceptable to temporarily use one model, but the boundary must remain visible in the code ([DTO](../09-data-access-patterns/basics.en.md)).

## Incoming and outgoing ports

| | Incoming (driving) | Outgoing (driven) |
|---|---|---|
| Who calls | the outside world calls the core | the core calls the outside world |
| Example | `PlaceOrder.Execute` | `IOrderRepository`, `INotifier` |
| Who defines the interface | the core | the core |
| Who implements | the core (the scenario) | an adapter outside |

The outer adapter for an incoming port is an HTTP controller or a queue handler; for an outgoing one — a SQL repository or a mail service client.

## Migrating from layered architecture

1. Define storage interfaces in the business layer (dependency inversion), leaving the implementations in the data layer.
2. Remove references to the ORM and frameworks from the domain; replace ORM entities with domain objects and mapping.
3. Extract scenarios into separate classes (use cases).
4. Add an architecture test that forbids the dependency to return.

Every step is done separately and under test protection ([refactoring](../08-code-smells-and-refactoring/overview.en.md)).

## How to choose

| Situation | Choice |
|---|---|
| A small application, almost CRUD | layered |
| Many integrations, a domain test without infrastructure is needed | hexagonal |
| A rich domain with rules | onion or clean (+ [DDD](../11-domain-driven-design/overview.en.md)) |
| Several interfaces (HTTP, CLI, a queue) | hexagonal |
| In doubt | start with simple layers, limiting the domain's dependency on infrastructure |

## Best practices

- Define ports in the core, not in infrastructure.
- Keep the domain free of framework references.
- Check the dependency rule with a test.
- Do not create a layer that does nothing.
- Mapping at the boundaries is explicit.

## Common mistakes

- ❌ A port named after a technology (`ISqlOrders`) → ✅ named after the domain's need (`IOrderRepository`).
- ❌ Infrastructure types leaking into core signatures → ✅ only domain types.
- ❌ A controller with business logic → ✅ the scenario in the core.
- ❌ "One interface per class" → ✅ interfaces at the boundaries.

## Related materials

- Before: [basic theory](basics.en.md), [09 · Data access patterns](../09-data-access-patterns/advanced.en.md), [07 · Dependency injection](../07-dependency-injection/advanced.en.md)
- Next: [expert theory](expert.en.md)
- In C#: [Application architecture](../../../csharp/modules/21-architecture/advanced.en.md)
- In system design: [Architecture styles](../../../system-design/modules/11-architecture-styles/overview.en.md)

## Sources

- [The Clean Architecture (Robert C. Martin)](https://blog.cleancoder.com/uncle-bob/2012/08/13/the-clean-architecture.html)
- [Hexagonal architecture (Alistair Cockburn)](https://alistair.cockburn.us/hexagonal-architecture/)
- [Common web application architectures — Microsoft Learn](https://learn.microsoft.com/en-us/dotnet/architecture/modern-web-apps-azure/common-web-application-architectures)
