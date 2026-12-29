---
title: "Software design: principles and patterns"
lang: en
track: software-design
kind: track
doc: overview
slug: software-design
tags: [software-design, design-patterns, solid, gof, architecture, refactoring]
versions: "C# 15 (.NET 11); Python 3.12+"
default_level: 4
status: verified
updated: 2026-12-29
---

# Software design: principles and patterns

🌐 [Русский](overview.ru.md) · **English**

## In short

Software design is the skill of arranging code so that it is cheap to change: principles (SOLID, DRY, the Law of Demeter), typical solutions (the 23 "Gang of Four" patterns, enterprise and architectural patterns) and the signs by which bad design is noticed (code smells, anti-patterns). Patterns are not recipes but a shared vocabulary: a pattern's name explains both its structure and its price. Every topic is shown in two languages, **C# and Python**: so you see where a pattern is needed only in a statically typed language and where a function or a protocol replaces it.

**Prerequisites:** OOP at the level of classes, interfaces and inheritance; see [OOP basics in C#](../csharp/modules/04-oop-basics/overview.en.md) or the [Python track](../python/overview.en.md).

Unfamiliar concepts are explained in the [glossary](glossary.en.md): on the site they are tinted in the text, and a click opens a hint.

## Environment

| What | Tool |
|---|---|
| C# | the .NET 11 SDK (C# 15): `dotnet --version`; the examples in the documents were checked in temporary `net11.0` projects |
| Python | 3.12 or newer (the examples were checked on 3.15); for static checking, `mypy` |
| Module code | there is no `code/` folder: the code is given in the documents themselves and was fully checked by running; runnable examples and tests are added with `/learn software-design <module> level 5` |
| Run an example | copy a fragment into a `dotnet new console` project or into a `.py` file |

> The code in the documents is educational and simplified (not all errors are handled) to show the idea of a pattern.

## Roadmap

Modules are generated at detail level **4** (theory and self-check) by default, see [detail levels](../../README.en.md#detail-levels).

### Part 1. Fundamentals

- [01 · SOLID](modules/01-solid/overview.en.md) — the principles of single responsibility, open–closed, Liskov substitution, interface segregation and dependency inversion
- [02 · Core design principles](modules/02-core-principles/overview.en.md) — DRY, KISS, YAGNI, the Law of Demeter, Tell, Don't Ask, composition over inheritance, cohesion and coupling, GRASP
- [03 · Creational GoF patterns](modules/03-creational-patterns/overview.en.md) — Singleton, Factory Method, Abstract Factory, Builder, Prototype
- [04 · Structural GoF patterns](modules/04-structural-patterns/overview.en.md) — Adapter, Bridge, Composite, Decorator, Facade, Flyweight, Proxy
- [05 · Behavioural GoF patterns: part 1](modules/05-behavioral-patterns-1/overview.en.md) — Strategy, Observer, Command, State, Template Method

### Part 2. Advanced topics

- [06 · Behavioural GoF patterns: part 2](modules/06-behavioral-patterns-2/overview.en.md) — Iterator, Chain of Responsibility, Mediator, Memento, Visitor, Interpreter
- [07 · Dependency injection and inversion of control](modules/07-dependency-injection/overview.en.md) — constructor, property, container, lifetimes, the composition root, the service locator as an anti-pattern
- [08 · Code smells and refactoring](modules/08-code-smells-and-refactoring/overview.en.md) — signs of bad design and safe refactoring techniques
- [09 · Data access and enterprise patterns](modules/09-data-access-patterns/overview.en.md) — Repository, Unit of Work, Data Mapper, Service Layer, DTO, Specification
- [10 · Architectural patterns](modules/10-architectural-patterns/overview.en.md) — layered, hexagonal, onion and clean architectures

### Part 3. Expert topics

- [11 · Domain-driven design](modules/11-domain-driven-design/overview.en.md) — entities, value objects, aggregates, domain events, bounded contexts
- [12 · Anti-patterns and when a pattern hurts](modules/12-anti-patterns/overview.en.md) — God Object, Service Locator, Anemic Model, Golden Hammer, over-engineering
- [13 · Patterns and language idioms](modules/13-patterns-and-language-idioms/overview.en.md) — what functions, closures, decorators, protocols and iterators replace in C# and Python
- [14 · Designing for testability](modules/14-designing-for-testability/overview.en.md) — seams, test doubles, pure functions, boundaries and ports
- [15 · REST as an architectural style](modules/15-rest-architecture/overview.en.md) — Fielding's constraints, the Richardson model, resources, HATEOAS, caching and conditional requests, long-running operations, versioning

## Recipes

- [Undo/redo with Command and Memento](recipes/undo-redo/overview.en.md) — an editor's action history
- [Plugin architecture](recipes/plugin-architecture/overview.en.md) — extension without editing the core
- [A validation pipeline with Chain of Responsibility](recipes/validation-pipeline/overview.en.md) — a chain of independent rules

## Projects

- [Refactoring an order system](projects/order-processing-refactoring/overview.en.md) — from a "big ball of mud" to patterns

## Related tracks

- [C#](../csharp/overview.en.md) — the language; [application architecture](../csharp/modules/21-architecture/overview.en.md) and [dependency injection](../csharp/modules/13-di-config-logging/overview.en.md)
- [Python](../python/overview.en.md) — the language of the examples
- [Architecture and system design](../system-design/overview.en.md) — the same at system scale: architecture styles, reliability, events
- [Testing](../testing/overview.en.md)
- [MongoDB](../mongodb/overview.en.md)
- [gRPC and Protocol Buffers](../grpc-and-protobuf/overview.en.md)
- [Unity](../unity/overview.en.md)
- [WPF](../wpf/overview.en.md) — MVVM and commands in desktop applications
- [Windows Forms](../winforms/overview.en.md) — events and MVP in desktop applications

## Sources

- Gamma, Helm, Johnson, Vlissides. "Design Patterns: Elements of Reusable Object-Oriented Software" (1994) — the GoF catalogue; a short description: [Design Patterns (Wikipedia)](https://en.wikipedia.org/wiki/Design_Patterns)
- [SOLID (Wikipedia)](https://en.wikipedia.org/wiki/SOLID)
- [C# language reference](https://learn.microsoft.com/en-us/dotnet/csharp/)
- [The Python Standard Library](https://docs.python.org/3/library/)
