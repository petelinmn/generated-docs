---
title: "Core principles: advanced"
lang: en
track: software-design
kind: module
doc: advanced
slug: 02-core-principles
part: 1
tags: [dry,kiss,yagni,law-of-demeter,tell-dont-ask,composition-over-inheritance,coupling,cohesion,grasp]
versions: "C# 15 (.NET 11); Python 3.12+ (checked on 3.15)"
status: verified
updated: 2026-12-02
---

# Core principles: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basic theory](basics.en.md).

## Coupling and cohesion

Two measures of the quality of boundaries between modules:

| Measure | Question | Goal |
|---|---|---|
| **coupling** | how much a module knows about others and depends on them | the lower the better |
| **cohesion** | how much of what is inside a module belongs to one topic | the higher the better |

Kinds of coupling, from dangerous to safe:

| Kind | Example |
|---|---|
| content | a module edits another's internal fields |
| shared state | global variables, singletons |
| data | only the needed values are passed |
| message | they call each other through a narrow interface or events |

The Law of Demeter, Tell, Don't Ask and SOLID are ways to lower coupling; SRP and "one actor" are ways to raise cohesion. They rarely conflict, but the dose matters: splitting for cohesion without judgement increases the number of links.

## The rule of three and the "wrong abstraction"

DRY is easily turned into harm: two similar functions were merged under a shared abstraction, then their requirements diverged, and instead of two simple pieces of code there is one with flags and branches. The practice (the community calls it AHA, "avoid hasty abstractions", and WET, "write everything twice"):

1. The first copy: write as needed.
2. The second: tolerate it, notice the similarity.
3. The third: extract, because it is clear what is common.

Duplication is cheaper than a wrong abstraction: removing a duplicate is easy, untangling a wrong generalisation is hard.

## Exceptions to the Law of Demeter

Not every chain of calls is a violation:

- **Fluent interfaces** (`builder.Method("POST").Url(...).Build()`): each call returns the same object or one of the same layer, rather than reaching into foreign structure.
- **Data pipelines** (LINQ, Python generators): the chain works with one type of value stream.
- **Plain data structures** (DTOs, records): they have no behaviour that can be "broken".

The law targets **foreign behaviour and structure**, not dots in the text. An example of a violation is access to nested state (`order.Customer.Address.City.Name` in the [basics](basics.en.md#the-law-of-demeter--talk-to-your-neighbours)).

## Composition: delegation and protocols

Composition is realised in several ways:

| Technique | Essence |
|---|---|
| a field with delegation | an object holds a part and forwards calls to it |
| injecting a strategy | the behaviour is passed to the constructor (as in the duck example) |
| a protocol or interface | the dependency is described by a role, not a concrete class |
| mixins (Python) | small classes add methods; acceptable, but couple more strongly than composition |

Composition gives up the "freebie" of inheritance: you have to write forwarding methods. In C# and Python this is softened: in C# by delegates and lambdas (`Func<>`), in Python by functions as values (in the "duck" example the behaviours are just lambdas).

## GRASP — how to assign responsibilities

GRASP (Craig Larman, "Applying UML and Patterns") is nine heuristics for distributing responsibilities among objects:

| Heuristic | Essence |
|---|---|
| **Information Expert** | give the responsibility to whoever has the needed data |
| **Creator** | an object is created by whoever contains it or uses it closely |
| **Controller** | the first object beyond the UI that receives a system event |
| **Low Coupling** | assign so that coupling is minimal |
| **High Cohesion** | assign so that an object stays focused |
| **Polymorphism** | variations of behaviour through polymorphic operations, not conditions |
| **Pure Fabrication** | an artificial class, not from the domain, for the sake of low coupling (for example, a repository) |
| **Indirection** | an intermediate object decouples two others |
| **Protected Variations** | a stable interface around points of instability |

"Tell, Don't Ask" from the [basics](basics.en.md#tell-dont-ask--command-do-not-query) is a special case of Information Expert: the account knows the balance, so it decides whether money can be withdrawn.

## Best practices

- Extract common code by the "rule of three", not at the first similarity.
- Measure not lines but reasons to change: what usually changes together should live together.
- Close invariants inside objects; expose commands outward, not fields.
- By default assemble behaviour by composition; inheritance is for true subtypes.
- Keep module boundaries narrow: calls through small interfaces or messages.

## Common mistakes

- ❌ Extracting a shared function with flags `if (isRename)` → ✅ keep two simple places.
- ❌ A chain of delegating methods five calls long → ✅ rethink who really owns the knowledge.
- ❌ Public getters and setters for every field → ✅ methods expressing domain operations.
- ❌ A deep inheritance hierarchy for reuse → ✅ composition and strategies.
- ❌ Treating the principles as laws → ✅ they are heuristics with exceptions.

## Related materials

- Before: [basics](basics.en.md)
- Next: [expert theory](expert.en.md)
- [01 · SOLID](../01-solid/advanced.en.md)
- Next module: [03 · Creational GoF patterns](../03-creational-patterns/overview.en.md)

## Sources

- [GRASP (Wikipedia)](https://en.wikipedia.org/wiki/GRASP_(object-oriented_design))
- [Law of Demeter (Wikipedia)](https://en.wikipedia.org/wiki/Law_of_Demeter)
- [Don't repeat yourself (Wikipedia)](https://en.wikipedia.org/wiki/Don%27t_repeat_yourself)
