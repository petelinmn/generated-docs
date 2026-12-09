---
title: "Glossary: Software design: principles and patterns"
lang: en
track: software-design
kind: track
doc: glossary
slug: software-design
tags: [software-design, glossary]
versions: "C# 15 (.NET 11); Python 3.12+"
status: draft
updated: 2026-12-09
---

# Glossary: Software design: principles and patterns

🌐 [Русский](glossary.ru.md) · **English**

Short explanations of the concepts. On the site these words are slightly tinted in the text, and a click opens the explanation. The "Hints" switch in the site header turns the tint off.

## SOLID

<!-- match: =SOLID -->

Five object-oriented design principles: SRP, OCP, LSP, ISP, DIP. [More](modules/01-solid/basics.en.md)

## SRP

<!-- match: =SRP, single responsibility -->

A class should have only one reason to change. [More](modules/01-solid/basics.en.md)

## OCP

<!-- match: =OCP, open/closed, open-closed -->

Code is open for extension and closed for modification. [More](modules/01-solid/basics.en.md)

## LSP

<!-- match: =LSP, liskov substitution -->

A subtype can replace its base type without breaking program behaviour. [More](modules/01-solid/basics.en.md)

## Dependency inversion

<!-- match: =DIP, dependency inversion -->

High-level modules depend on abstractions rather than low-level details. [More](modules/01-solid/basics.en.md)

## Coupling and cohesion

<!-- match: coupling, cohesion -->

Coupling is how much modules depend on each other (should be low); cohesion is unity of purpose inside a module (should be high). [More](modules/02-core-principles/basics.en.md)

## DRY, KISS, YAGNI

<!-- match: =DRY, =KISS, =YAGNI -->

Don't repeat yourself; keep it simple; don't build what is not needed yet. [More](modules/02-core-principles/basics.en.md)

## Design pattern

<!-- match: design pattern, design patterns -->

A proven typical solution to a recurring design problem. [More](modules/03-creational-patterns/basics.en.md)

## Factory

<!-- match: factory, factory method, abstract factory -->

Moves object creation out of client code, hiding the concrete class. [More](modules/03-creational-patterns/basics.en.md)

## Singleton

<!-- match: singleton, singletons -->

A class with a single instance and a global access point; often considered an anti-pattern. [More](modules/03-creational-patterns/basics.en.md)

## Builder

<!-- match: builder, builders -->

Builds a complex object step by step, separating construction from representation. [More](modules/03-creational-patterns/basics.en.md)

## Adapter

<!-- match: adapter, adapters -->

Converts one class's interface to the one a client expects. [More](modules/04-structural-patterns/basics.en.md)

## Decorator

<!-- match: decorator, decorators -->

Adds behaviour to an object by wrapping it in another object with the same interface. [More](modules/04-structural-patterns/basics.en.md)

## Facade

<!-- match: facade, facades -->

A simple interface to a complex subsystem. [More](modules/04-structural-patterns/basics.en.md)

## Proxy

<!-- match: proxy, proxies -->

A stand-in object that controls access to another object. [More](modules/04-structural-patterns/basics.en.md)

## Composite

<!-- match: composite -->

Composes objects into trees and treats parts and wholes uniformly. [More](modules/04-structural-patterns/basics.en.md)

## Strategy

<!-- match: =Strategy, strategy pattern -->

A family of interchangeable algorithms chosen at run time. [More](modules/05-behavioral-patterns-1/basics.en.md)

## Observer

<!-- match: observer, observers -->

Objects subscribe to another object's events and are notified of changes. [More](modules/05-behavioral-patterns-1/basics.en.md)

## Command

<!-- match: =Command, command pattern -->

Turns a request into an object: it can be stored, queued and undone. [More](modules/05-behavioral-patterns-1/basics.en.md)

## Iterator

<!-- match: iterator, iterators -->

Sequential access to a collection's elements without exposing its structure. [More](modules/06-behavioral-patterns-2/basics.en.md)

## State pattern

<!-- match: state pattern -->

An object changes behaviour when its internal state changes; states are modelled as classes. [More](modules/06-behavioral-patterns-2/basics.en.md)

## Template method

<!-- match: template method -->

A base class defines an algorithm's skeleton and subclasses override individual steps. [More](modules/06-behavioral-patterns-2/basics.en.md)

## Chain of responsibility

<!-- match: chain of responsibility -->

A request passes along a chain of handlers until one handles it. [More](modules/06-behavioral-patterns-2/basics.en.md)

## Dependency injection

<!-- match: dependency injection, =DI, ioc, di container -->

An object receives its dependencies from outside instead of creating them. [More](modules/07-dependency-injection/basics.en.md)

## Code smell

<!-- match: code smell, code smells -->

A sign that the code may have a design problem. [More](modules/08-code-smells-and-refactoring/basics.en.md)

## Refactoring

<!-- match: refactoring -->

Changing the structure of code without changing its behaviour. [More](modules/08-code-smells-and-refactoring/basics.en.md)

## Repository

<!-- match: repository pattern -->

An abstraction of a collection of objects that hides how they are stored. [More](modules/09-data-access-patterns/basics.en.md)

## Unit of Work

<!-- match: unit of work -->

Tracks changes and writes them in one transaction. [More](modules/09-data-access-patterns/basics.en.md)

## ORM

<!-- match: =ORM, data mapper, active record -->

Mapping objects to tables; Active Record keeps access logic in the object itself, Data Mapper keeps it separate. [More](modules/09-data-access-patterns/basics.en.md)

## Layered architecture

<!-- match: layered architecture, clean architecture, hexagonal architecture -->

Splits code into layers with directed dependencies; clean and hexagonal architectures make the domain independent of infrastructure. [More](modules/10-architectural-patterns/basics.en.md)

## MVC

<!-- match: =MVC, =MVVM, =MVP -->

Patterns that separate UI, data and presentation logic. [More](modules/10-architectural-patterns/basics.en.md)

## DDD

<!-- match: =DDD, domain-driven design -->

An approach in which code structure follows the domain model and the language of experts. [More](modules/11-domain-driven-design/basics.en.md)

## Aggregate

<!-- match: aggregate, aggregates -->

A group of objects modified as a whole through the aggregate root. [More](modules/11-domain-driven-design/basics.en.md)

## Bounded context

<!-- match: bounded context, bounded contexts -->

A boundary inside which terms and the model have one meaning. [More](modules/11-domain-driven-design/basics.en.md)

## Ubiquitous language

<!-- match: ubiquitous language -->

A shared vocabulary of developers and experts used in both conversations and code. [More](modules/11-domain-driven-design/basics.en.md)

## Value object

<!-- match: value object, value objects, entity, entities -->

An object defined by its field values rather than identity; usually immutable. [More](modules/11-domain-driven-design/basics.en.md)

## Anti-pattern

<!-- match: anti-pattern, anti-patterns, antipattern, antipatterns -->

A common solution that looks reasonable but leads to problems. [More](modules/12-anti-patterns/basics.en.md)

## God object

<!-- match: god object, god class, spaghetti code -->

A class that knows and does too much. [More](modules/12-anti-patterns/basics.en.md)

## Testability

<!-- match: testability, testable, mock, mocks, stub, stubs -->

How easy it is to test code in isolation; mocks and stubs replace real dependencies in tests. [More](modules/14-designing-for-testability/basics.en.md)

## REST

<!-- match: REST, RESTful -->

Fielding's architectural style: client-server, statelessness, caching, uniform interface, layers. [More](modules/15-rest-architecture/basics.en.md)

## HATEOAS

<!-- match: HATEOAS, hypermedia -->

Hypermedia as the engine of application state: a response contains links to the actions permitted right now. [More](modules/15-rest-architecture/advanced.en.md)

## ETag

<!-- match: ETag, ETags, If-Match, If-None-Match -->

A version label of a representation: conditional requests (`304`, `412`) and optimistic concurrency rely on it. [More](modules/15-rest-architecture/advanced.en.md)

## Richardson maturity model

<!-- match: Richardson maturity model -->

A four-level scale: HTTP as a transport, resources, methods and status codes, hypermedia. [More](modules/15-rest-architecture/basics.en.md)
