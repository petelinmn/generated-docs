---
title: "Core principles: expert"
lang: en
track: software-design
kind: module
doc: expert
slug: 02-core-principles
part: 1
tags: [dry,kiss,yagni,law-of-demeter,tell-dont-ask,composition-over-inheritance,coupling,cohesion,grasp]
versions: "C# 15 (.NET 11); Python 3.12+ (checked on 3.15)"
status: verified
updated: 2026-12-02
---

# Core principles: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced](advanced.en.md) theory. Origins and dates follow the commonly accepted sources (the pages in "Sources"); the behaviour of code was checked by running.

## Reference

### The principles: wording and origin

| Principle | Wording | Origin |
|---|---|---|
| DRY | "Every piece of knowledge has a single, unambiguous, authoritative representation within a system" | A. Hunt and D. Thomas, "The Pragmatic Programmer" (1999) |
| KISS | keep it simple | known since 1960 (the US Navy); the acronym is attributed to Kelly Johnson (Lockheed Skunk Works) |
| YAGNI | implement when needed, not when foreseen | extreme programming; R. Jeffries, 1998 |
| the Law of Demeter | "talk only to your friends, not to strangers" | I. Holland, the Demeter project, Northeastern University, 1987; the paper by Lieberherr and Holland, IEEE Software, 1989 |
| Composition over inheritance | favour object composition over class inheritance | GoF, "Design Patterns" (1994) |
| Tell, Don't Ask | command, do not query state | a common formulation (the exact source was not checked) |
| GRASP | nine heuristics for assigning responsibilities | C. Larman, "Applying UML and Patterns" |

### The formal Law of Demeter

A method `m` of an object `a` may call methods only of: `a` itself; the parameters of `m`; objects created inside `m`; the fields of `a`; accessible global objects. The short form is "use only one dot".

### Conflicts between principles

| Conflict | How to resolve |
|---|---|
| DRY against module independence | duplicate if the rules change independently; extract if it is one piece of knowledge |
| KISS against OCP and extensibility | while there is one variant choose the simple; introduce the extension point at the second |
| YAGNI against "expensive to change later" | a public contract is expensive to change; internals are cheap, so YAGNI |
| Demeter against simplicity | a chain over immutable data (a DTO, a record) may stay |
| Tell, Don't Ask against separating data and behaviour | invariants go into the object; reports and views can be built from data |
| composition against the brevity of inheritance | inheritance for true subtypes, composition for the rest |

### Signs (smells) the principles point at

| Principle | Smell |
|---|---|
| DRY | "shotgun surgery" (an edit in several places), copy-paste |
| KISS, YAGNI | speculative generality, unused parameters and interfaces |
| Demeter | chains `a.b.c.d`, a "train wreck" |
| Tell, Don't Ask | "feature envy": code works more with another class's data |
| composition | parallel hierarchies, a "combinatorial explosion" of subclasses |

## Internals

- **DRY measures knowledge, not text.** Two identical lines may express different facts (the number 12 for a name and 12 for months), and two different ones the same fact (a formula in two formats).
- **Duplication and coupling are inversely related.** Removing a duplicate creates a dependency: shared code now binds everyone who uses it. So DRY must be combined with an assessment of how stable the shared knowledge is.
- **The Law of Demeter reduces the "blast radius" of a change.** If the structure of `Address` changes, only its neighbours are affected, not all the code that went through it in a chain.
- **Tell, Don't Ask moves the invariant next to the data.** Then a single point of state change guarantees integrity: fewer places to go wrong.
- **Composition turns a compile-time relation into a run-time one.** The set of behaviours is chosen when an object is assembled, not when a class is defined (verified: a "silent rocket" without a new class).

## Gotchas

### 1. DRY applied to accidental similarity

A shared function for registration and renaming grows flags after the requirements diverge (verified on the name length rule: 12 against 20).

### 2. A shared constant binds independent things

One constant `12` for the name length and for the number of months is not DRY but a hidden link.

### 3. A LINQ chain is not a violation

A data pipeline works with one stream of values; the law is about access to foreign structure (the catch: do not count dots).

### 4. Getters and setters break Tell, Don't Ask

Public setters open the state; the invariant check multiplies across callers (verified: balance −50).

### 5. Inheritance "for reuse"

A subclass is tied to its parent forever; changing the parent breaks the subclasses (the fragile base class).

### 6. YAGNI does not forbid thinking

You must not build ahead, but you can keep the code easy to change: small functions, tests, narrow interfaces.

### 7. A principle does not replace measurement

"Violates DRY" without saying what changes and how often is no argument: the cost is determined by the history of changes.

## Trade-offs and alternatives

| Choice | Pros | Cons |
|---|---|---|
| extract the common part early | no duplication | the risk of a wrong abstraction |
| wait for the third case | an abstraction from facts | temporary duplication |
| a chain over data | less code | callers know the structure |
| delegating methods | encapsulation | more methods |
| inheritance | less code | a rigid link to the parent |
| composition | flexibility | more ceremony |

## Interview questions

<details><summary>1. What is DRY and what does it not mean?</summary>

One piece of knowledge, one representation in the system. It does not mean "no identical lines": accidental similarity is not duplication.

→ [Basics](basics.en.md#dry--do-not-repeat-knowledge)

</details>

<details><summary>2. Trick: two functions are almost the same. Should you extract a shared one?</summary>

If it is one piece of knowledge that will change together — yes; if the requirements are independent — better wait for the third case.

→ [Advanced theory](advanced.en.md#the-rule-of-three-and-the-wrong-abstraction)

</details>

<details><summary>3. What does YAGNI say?</summary>

Implement functionality when it is needed, not when it is foreseen; early flexibility is spending on a hypothesis.

→ [Basics](basics.en.md#yagni--do-not-write-until-needed)

</details>

<details><summary>4. State the Law of Demeter.</summary>

A module talks only to its "friends": itself, its parameters, objects it created and its fields; "use only one dot".

→ [Basics](basics.en.md#the-law-of-demeter--talk-to-your-neighbours)

</details>

<details><summary>5. Trick: does a builder's fluent interface violate the Law of Demeter?</summary>

No: each call returns the same object, and the chain does not reach into foreign structure.

→ [Advanced theory](advanced.en.md#exceptions-to-the-law-of-demeter)

</details>

<details><summary>6. What is Tell, Don't Ask and what problem does it solve?</summary>

An object accepts commands and guards its own invariant; otherwise the check multiplies across callers (the balance went to −50).

→ [Basics](basics.en.md#tell-dont-ask--command-do-not-query)

</details>

<details><summary>7. Why is composition better than inheritance by default?</summary>

Behaviour is assembled from parts without a combinatorial growth of classes and can change at run time; inheritance ties you rigidly to the parent.

→ [Basics](basics.en.md#composition-over-inheritance)

</details>

<details><summary>8. Trick: when is inheritance still appropriate?</summary>

When it is a true subtype that keeps the contract (LSP) and the shared implementation really is shared.

→ [Gotcha 5](#5-inheritance-for-reuse)

</details>

<details><summary>9. How does coupling differ from cohesion?</summary>

Coupling is a module's dependence on others (the lower the better); cohesion is the unity of a topic inside a module (the higher the better).

→ [Advanced theory](advanced.en.md#coupling-and-cohesion)

</details>

<details><summary>10. Name some GRASP heuristics.</summary>

Information Expert, Creator, Controller, Low Coupling, High Cohesion, Polymorphism, Pure Fabrication, Indirection, Protected Variations.

→ [Advanced theory](advanced.en.md#grasp--how-to-assign-responsibilities)

</details>

<details><summary>11. Trick: KISS and OCP conflict. What do you choose?</summary>

While there is one variant choose the simple; the extension point is introduced at the second real variant.

→ [Reference](#conflicts-between-principles)

</details>

<details><summary>12. How is duplication related to dependency?</summary>

Removing duplication introduces a shared dependency; so it matters how stable the shared knowledge is.

→ [Internals](#internals)

</details>

## Cheat sheet

```text
DRY   : one knowledge - one place (not one line)       KISS/YAGNI: simplest thing that works; build on need
Demeter: talk to neighbours (self, params, own fields)  Tell, Don't Ask: the object guards its own invariant
Composition by default; inheritance for true subtypes   low coupling + high cohesion; rule of three
```

- The principles are heuristics with exceptions and a price.
- The history of changes decides, not taste.

## Related materials

- Previous level: [advanced theory](advanced.en.md)
- Before: [01 · SOLID](../01-solid/expert.en.md)
- Next module: [03 · Creational GoF patterns](../03-creational-patterns/overview.en.md)

## Sources

- [Don't repeat yourself (Wikipedia)](https://en.wikipedia.org/wiki/Don%27t_repeat_yourself)
- [KISS principle (Wikipedia)](https://en.wikipedia.org/wiki/KISS_principle)
- [You aren't gonna need it (Wikipedia)](https://en.wikipedia.org/wiki/You_aren%27t_gonna_need_it)
- [Law of Demeter (Wikipedia)](https://en.wikipedia.org/wiki/Law_of_Demeter)
- [GRASP (Wikipedia)](https://en.wikipedia.org/wiki/GRASP_(object-oriented_design))
