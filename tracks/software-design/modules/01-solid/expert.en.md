---
title: "SOLID: expert"
lang: en
track: software-design
kind: module
doc: expert
slug: 01-solid
part: 1
tags: [solid,srp,ocp,lsp,isp,dip,design-principles]
versions: "C# 15 (.NET 11); Python 3.12+ (checked on 3.15)"
status: verified
updated: 2026-12-02
---

# SOLID: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced](advanced.en.md) theory. Dates and wordings follow the commonly accepted sources (the pages in "Sources"); the behaviour of code was checked by running.

## Reference

### The principles: wording and origin

| Principle | Wording | Origin |
|---|---|---|
| **S** | "a class should have no more than one reason to change"; later "a module answers to one actor" | R. Martin: the article "The Principles of OOD", the 2003 book; the actor wording — "Clean Architecture" (2018) |
| **O** | "software entities are open for extension, closed for modification" | B. Meyer, "Object-Oriented Software Construction" (1988); the polymorphic version — R. Martin, a 1996 article |
| **L** | a subclass must replace the base type without the caller knowing | B. Liskov, the OOPSLA 1987 keynote; Liskov and Wing, "A behavioral notion of subtyping" (1994) |
| **I** | "clients should not be forced to depend on interface methods they do not use" | R. Martin |
| **D** | "depend upon abstractions, not concretions" | R. Martin |
| the acronym | SOLID | coined by Michael Feathers around 2004; Martin set out the basic principles in his 2000 paper "Design Principles and Design Patterns" |

### The formal LSP rules

| Rule | Essence |
|---|---|
| preconditions | not strengthened in a subtype (verified: `PdfStorage` broke the caller) |
| postconditions | not weakened |
| invariants | not weakened |
| contravariance of parameters | a subtype's method parameters are no narrower than the base's |
| covariance of the result | the result is no wider than the base's |
| exceptions | new exceptions are allowed only as subtypes of the base method's exceptions |
| the history constraint | a subtype adds no state changes the base type forbids |

### Principles and GoF patterns

| Principle | Patterns that realise it |
|---|---|
| S | Facade, Decorator (adds a duty from outside), Command |
| O | Strategy, Template Method, Decorator, Observer, Visitor |
| L | Template Method and any hierarchy: checking subtype contracts |
| I | Adapter (turns a wide interface into a narrow one), Facade |
| D | Abstract Factory, Factory Method, Strategy, Observer; dependency injection |

### The language: C# and Python

| Topic | C# | Python |
|---|---|---|
| an interface | `interface` (default methods since C# 8) | `Protocol` or `ABC`; duck typing may suffice |
| checking an implementation | the compiler | a static checker (`mypy`, verified) and an error on creating an `ABC` (verified) |
| covariance | `out T` on interfaces and delegates; arrays are unsafely covariant (verified) | expressed in types (`Sequence` is covariant, `list` invariant) |
| immutability | `record`, `readonly`, `init` | `@dataclass(frozen=True)`, `NamedTuple` |
| substituting a dependency | an interface and constructor injection | any object with the needed methods |
| "closedness" | `sealed`, `internal`, extension through interfaces | the `_x` naming convention, a module as a boundary |

## Internals

- **SRP is defined by people, not by code.** A "reason to change" is a source of requirements. Two methods changed at the request of the same group in one class are not a violation; one method into which accounting and marketing both reach is.
- **OCP is achieved through extension points.** A module can be made "closed" only against changes you foresaw (which kinds will be added). There is no universal closedness, so an abstraction is introduced at the second or third variant.
- **LSP is a property of behaviour.** The compiler checks signatures but not preconditions and invariants; a violation is found by tests written against the base type and run for every subclass.
- **ISP lowers build-time coupling.** Changing a method a client does not use must not force it to rebuild and re-test.
- **DIP changes the direction of the dependency in source code, not at run time.** At run time the call still goes from high to low, but the low-level source depends on an interface owned by the high level.

## Gotchas

### 1. SRP is not "one method per class"

A class with ten methods that change for one reason follows SRP; a one-method class that depends on four sources of requirements does not.

### 2. An interface per class is neither ISP nor DIP

An interface with one implementation lying next to it adds a file and inverts nothing (the catch: the dependency on the detail remains, just through an interface).

### 3. Square and rectangle are not solved by inheritance

A mutable `Square : Rectangle` breaks the caller (verified: 50 against 25). Immutable values or a common "shape" interface solve it (verified).

### 4. An exception in a subclass is an LSP violation

`NotSupportedException` and `NotImplementedError` in an overridden method signal that the subclass cannot fulfil the contract; the remedy is a narrow interface (verified on `CheapPrinter`).

### 5. C# arrays are unsafely covariant

`Animal[] a = new Cat[2]; a[0] = new Dog();` compiles and fails at run time (`ArrayTypeMismatchException`, verified); `IReadOnlyList<Animal>` is safe covariance.

### 6. DIP is not a DI container

You can pass dependencies through a constructor by hand, or use a container and still create concrete classes inside business logic.

### 7. "Closed for modification" does not forbid fixing bugs

The principle is about **new behaviour**: fixing a bug is a modification, and it is allowed.

## Trade-offs and alternatives

| Choice | Pros | Cons |
|---|---|---|
| strict SOLID | easy changes and tests | more types and indirection |
| a simple procedural structure | little code | the cost of change grows with size |
| functions instead of strategy classes | less ceremony (especially in Python) | less structure for complex rules |
| duplication instead of an early abstraction | independent variants | divergence on change ([DRY](../02-core-principles/basics.en.md)) |

## Interview questions

<details><summary>1. Spell out SOLID.</summary>

Single responsibility, Open–closed, Liskov substitution, Interface segregation, Dependency inversion.

→ [Basics](basics.en.md#why-the-principles-exist)

</details>

<details><summary>2. What does "one reason to change" mean?</summary>

One source of requirements (an actor): a class is changed at the request of one group of people; it does not merely "do one thing".

→ [Basics](basics.en.md#s--one-reason-to-change)

</details>

<details><summary>3. How do you follow OCP without a `switch` on type?</summary>

Put the varying behaviour behind an abstraction (an interface or a function) and choose the implementation from outside; a new variant is a new class.

→ [Basics](basics.en.md#o--open-for-extension-closed-for-modification)

</details>

<details><summary>4. Trick: `Square` inherits `Rectangle`. What is wrong?</summary>

The sides are mutable: setting one changes the other, and code for `Rectangle` breaks (verified: 50 against 25). LSP is violated.

→ [Basics](basics.en.md#l--a-subclass-replaces-its-parent)

</details>

<details><summary>5. Which LSP rules concern preconditions and postconditions?</summary>

Preconditions cannot be strengthened, postconditions cannot be weakened; invariants are preserved.

→ [Advanced theory](advanced.en.md#lsp-the-contract-matters-more-than-inheritance)

</details>

<details><summary>6. How does ISP differ from SRP?</summary>

SRP is about a class's reasons to change, ISP is about which methods a client sees: narrow interfaces for roles.

→ [Basics](basics.en.md#i--narrow-interfaces)

</details>

<details><summary>7. Trick: an implementation throws `NotSupportedException`. Which principles are violated?</summary>

LSP (the subclass does not fulfil the contract) and ISP (the interface forces supporting the unneeded).

→ [Gotcha 4](#4-an-exception-in-a-subclass-is-an-lsp-violation)

</details>

<details><summary>8. How does dependency inversion differ from dependency injection?</summary>

Inversion is a principle about the direction of dependencies (the high level owns the abstraction); injection is a technique for passing dependencies from outside.

→ [Basics](basics.en.md#d--depend-on-abstractions)

</details>

<details><summary>9. Do you need a DI container to follow DIP?</summary>

No: constructor injection and assembling in one place are enough.

→ [Gotcha 6](#6-dip-is-not-a-di-container)

</details>

<details><summary>10. Trick: every class has an interface, yet tests are still heavy. Why?</summary>

An interface next to the implementation and creating concrete classes inside the logic do not invert the dependency.

→ [Gotcha 2](#2-an-interface-per-class-is-neither-isp-nor-dip)

</details>

<details><summary>11. When should you not apply SOLID?</summary>

In throwaway scripts and prototypes where nothing changes; the principles matter when change is expensive.

→ [Advanced theory](advanced.en.md#when-principles-do-harm)

</details>

<details><summary>12. How do you implement an interface in Python?</summary>

`Protocol` (structural, checked by an analyser), `ABC` (an error on creation) or just duck typing.

→ [Advanced theory](advanced.en.md#solid-in-python-protocols-abcs-and-duck-typing)

</details>

## Cheat sheet

```text
S: one reason to change (one actor)      O: new behaviour = new code (strategy, polymorphism)
L: subtype keeps the contract (pre/post/invariants)   I: narrow role interfaces
D: depend on abstractions owned by the high level; inject through the constructor
smells: switch on type, isinstance, NotSupported, `new` in business logic, untestable without network
```

- Principles matter where change hurts.
- A contract is checked by behaviour, not by a signature.

## Related materials

- Previous level: [advanced theory](advanced.en.md)
- Next module: [02 · Core design principles](../02-core-principles/overview.en.md)
- In C#: [Application architecture](../../../csharp/modules/21-architecture/overview.en.md)

## Sources

- [SOLID (Wikipedia)](https://en.wikipedia.org/wiki/SOLID)
- [Open–closed principle (Wikipedia)](https://en.wikipedia.org/wiki/Open%E2%80%93closed_principle)
- [Liskov substitution principle (Wikipedia)](https://en.wikipedia.org/wiki/Liskov_substitution_principle)
- [Single-responsibility principle (Wikipedia)](https://en.wikipedia.org/wiki/Single-responsibility_principle)
