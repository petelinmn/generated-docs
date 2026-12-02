---
title: "Architectural patterns: expert"
lang: en
track: software-design
kind: module
doc: expert
slug: 10-architectural-patterns
part: 2
tags: [layered-architecture,hexagonal-architecture,onion-architecture,clean-architecture,ports-and-adapters,dependency-rule]
versions: "C# 15 (.NET 11); Python 3.12+ (checked on 3.15)"
status: verified
updated: 2026-12-02
---

# Architectural patterns: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced](advanced.en.md) theory.

## Reference

### Patterns

| Pattern | Author / year | Essence | Centre |
|---|---|---|---|
| Layered | classic | layers from top to bottom | the data layer (by default) |
| Ports and adapters (hexagonal) | A. Cockburn, 2005 | the core defines ports, adapters implement them | the application core |
| Onion | J. Palermo, 2008 | rings around the domain model | the domain model |
| Clean | R. Martin, 2012 | rings and the dependency rule | entities |

### Rings of clean architecture

| Ring | Contains | Knows about |
|---|---|---|
| Entities | enterprise business rules | nothing |
| Use cases | application rules | entities |
| Interface adapters | controllers, presenters, gateways | use cases, entities |
| Frameworks and drivers | a web framework, a database, the UI | everything inner |

### Idioms: C# and Python

| What | C# | Python |
|---|---|---|
| A port | an `interface` in the core project | a `Protocol` in the core package |
| An adapter | a class in the infrastructure project | a class in an outer package |
| Boundaries between projects | assemblies with forbidden references (`ProjectReference`) | packages and `import-linter` |
| An architecture test | NetArchTest, ArchUnitNET | import-linter, an `ast` check |
| Assembling the graph | the composition root ([DI](../07-dependency-injection/expert.en.md)) | a `main` function |

## Internals

- **The dependency rule is about the direction of source dependencies, not the flow of execution:** a call goes outward (use case → presenter), but at the source level the core depends only on an interface it defines itself.
- **Dependency inversion places such an interface in the core:** the implementation in the outer ring refers to the core, not the other way round (verified: `TextPresenter` implements `IWithdrawOutput`).
- **Assemblies as boundaries:** in .NET forbidding a `ProjectReference` from the domain project to the infrastructure project makes the compiler enforce the rule.
- **An architecture test checks static structure:** it looks at fields, parameters and imports (verified: a violation in the domain was found).
- **One scenario works with different adapters** because the core knows only ports (verified: console and message recording).

## Gotchas

### 1. "Clean" architecture with an ORM in the domain

If domain classes are marked with ORM attributes or inherit an ORM entity base class, the domain effectively depends on infrastructure however the folders are named.

### 2. A port as a copy of a library API

A port `IHttpClientPort` with the same methods as `HttpClient` isolates nothing: changing the library changes the port. A port describes a **need** ("send a notification"), not a technology.

### 3. Pass-through layers

A controller method calls a service method which calls a repository method with no logic of its own: three classes for one call. Such layers are removed or filled with meaning.

### 4. A violation of the rule quietly returns

One line `using Infrastructure;` in the domain destroys the isolation. Without an architecture test (verified: it finds the violation) it is discovered too late.

### 5. Architecture for architecture's sake

Rings, ports and mappers for an application of three tables multiply the amount of code without benefit. Proportion is part of design.

## Trade-offs and alternatives

- **Layers against rings:** layers are simpler, rings protect the domain.
- **Mapping at boundaries against one model:** isolation against the amount of code.
- **A monolith with modules against microservices:** the ring boundaries can stay inside one process ([architecture styles](../../../system-design/modules/11-architecture-styles/overview.en.md)).
- **Vertical slices against layers:** organizing code by features (a whole request slice) instead of layers; reduces pass-throughs.
- **An architecture test against a convention:** a test is more reliable.

## Interview questions

<details><summary>1. How does layered architecture differ from hexagonal?</summary>

In layered, dependencies go top to bottom and the domain usually depends on data; in hexagonal the core defines ports and the outside world implements them, so the dependency points into the core.

→ [Basics](basics.en.md#ports-and-adapters-hexagonal-architecture)

</details>

<details><summary>2. What is the dependency rule?</summary>

Source code depends only inward, towards the domain; inner rings know nothing about outer ones.

→ [Basics](basics.en.md#clean-architecture)

</details>

<details><summary>3. What are a port and an adapter?</summary>

A port is an interface the core defines for communicating with the outside world; an adapter is the implementation of a port for a specific technology.

→ [Basics](basics.en.md#ports-and-adapters-hexagonal-architecture)

</details>

<details><summary>4. How does an incoming port differ from an outgoing one?</summary>

An incoming one is called by the outside world (a scenario), an outgoing one is called by the core (storage, notifications). The core defines the interface in both cases.

→ [Advanced theory](advanced.en.md#incoming-and-outgoing-ports)

</details>

<details><summary>5. How are onion and clean architectures related to hexagonal?</summary>

They are variants of one idea — the domain in the centre with no dependencies on infrastructure — expressed as rings.

→ [Advanced theory](advanced.en.md#comparing-the-patterns)

</details>

<details><summary>6. Gotcha: are "Domain" and "Infrastructure" folders enough for clean architecture?</summary>

No. The directions of dependencies matter: if the domain refers to the ORM there is no isolation.

→ [Expert theory](expert.en.md#gotchas)

</details>

<details><summary>7. How do you check that the dependency rule is observed?</summary>

With an architecture test (NetArchTest, ArchUnitNET, import-linter or an import parse) run in CI; in .NET also by forbidding references between projects.

→ [Advanced theory](advanced.en.md#architecture-tests)

</details>

<details><summary>8. What are pass-through layers and how do you fight them?</summary>

Layers that merely call the lower layer with no logic of their own. They are merged with neighbours or filled with meaning.

→ [Advanced theory](advanced.en.md#layering-strict-and-relaxed)

</details>

<details><summary>9. Why are models converted at the boundaries between rings?</summary>

So that changes in an outer ring (a table, an API format) do not change the core; the cost is mapping code.

→ [Advanced theory](advanced.en.md#boundaries-and-models)

</details>

<details><summary>10. Gotcha: should a port be named after a technology or a need?</summary>

After the domain's need (`IOrderRepository`), otherwise the port repeats a library API and isolates nothing.

→ [Expert theory](expert.en.md#gotchas)

</details>

<details><summary>11. How do you migrate from layered to hexagonal architecture?</summary>

Invert the dependency on storage (an interface in the business layer), remove the ORM from the domain, extract scenarios, add an architecture test; every step separately and under test protection.

→ [Advanced theory](advanced.en.md#migrating-from-layered-architecture)

</details>

<details><summary>12. Gotcha: is clean architecture always needed?</summary>

No. For simple CRUD it increases the amount of code without benefit; the structure must be proportionate to the task.

→ [Expert theory](expert.en.md#gotchas)

</details>

## Cheat sheet

| Pattern | In one phrase |
|---|---|
| Layered | layers from top to bottom |
| Hexagonal | a core + ports, adapters outside |
| Onion | rings around the domain model |
| Clean | the rule: dependencies point inward |
| Architecture test | the rule is checked by code |

## Related materials

- Before: [basic](basics.en.md) and [advanced theory](advanced.en.md)
- Next module: [11 · Domain-driven design](../11-domain-driven-design/overview.en.md)
- In C#: [Application architecture](../../../csharp/modules/21-architecture/expert.en.md)

## Sources

- [The Clean Architecture (Robert C. Martin)](https://blog.cleancoder.com/uncle-bob/2012/08/13/the-clean-architecture.html)
- [Hexagonal architecture (Alistair Cockburn)](https://alistair.cockburn.us/hexagonal-architecture/)
- [The Onion Architecture (Jeffrey Palermo)](https://jeffreypalermo.com/2008/07/the-onion-architecture-part-1/)
