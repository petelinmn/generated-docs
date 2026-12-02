---
title: "Creational patterns: expert"
lang: en
track: software-design
kind: module
doc: expert
slug: 03-creational-patterns
part: 1
tags: [gof,creational-patterns,singleton,factory-method,abstract-factory,builder,prototype]
versions: "C# 15 (.NET 11); Python 3.12+ (checked on 3.15)"
status: verified
updated: 2026-12-02
---

# Creational patterns: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced](advanced.en.md) theory. The GoF catalogue is the book "Design Patterns" (1994): 23 patterns, 5 creational, 7 structural and 11 behavioural.

## Reference

### The patterns of the group

| Pattern | Purpose | Participants | When |
|---|---|---|---|
| **Singleton** | one instance with global access | a class with a private constructor and `Instance` | almost never as a static: take one instance in a container |
| **Factory Method** | a subclass decides which product to create | `Creator` with an abstract `FactoryMethod`, `Product` | an algorithm in the base, a varying step in subclasses |
| **Abstract Factory** | a family of related products | an abstract factory, concrete factories, product families | matching sets (themes, platforms) |
| **Builder** | step-by-step assembly of a complex object | `Builder`, `Director` (optional), `Product` | many parameters, validation across a set |
| **Prototype** | creation by copying a specimen | a cloning interface, concrete prototypes | copying is cheaper than creating |

### Related techniques (not GoF)

| Technique | Essence |
|---|---|
| a simple factory (a static method, a registry) | choosing a class by a parameter |
| a class factory method (`Create`, `from_...`) | a named constructor |
| an object pool | reusing expensive objects |
| dependency injection | creation handed to a container |

### Idioms: C# and Python

| Pattern | C# | Python |
|---|---|---|
| Singleton | `Lazy<T>`, a static initialiser, `AddSingleton` | a module, `__new__` with a lock, a container |
| Factory Method | an abstract method in the base | an abstract method or a simple function |
| Abstract Factory | a factory interface and families of classes | a `Protocol` and several classes |
| Builder | a call chain, `record` with `with` | a call chain, kwargs, `dataclass` |
| Prototype | `MemberwiseClone`, `with` | `copy.copy`, `copy.deepcopy`, `dataclasses.replace` |

## Internals

- **Factory Method is a special case of Template Method.** The base class sets the skeleton, and the step "create a product" is abstract (verified: `Report.Build` calls `CreateExporter`).
- **Abstract Factory is often built from Factory Methods.** Each factory method is a factory method, and the set of methods forms the family.
- **Singleton violates SRP:** the class solves its task and also guarantees its own uniqueness.
- **Builder separates assembly from representation.** One process can yield different products (text, JSON); a `Director` fixes the order of steps.
- **Prototype is needed when the class is not known in advance** or creation is expensive: the client works with a cloning interface. In return you must define the copy semantics (verified: a shallow copy shares nested objects).
- **`Lazy<T>` and a type initialiser move the responsibility for thread safety to the runtime** (verified: 8 threads, one instance).

## Gotchas

### 1. Singleton hides a dependency

A method that reaches for `AppClock.Instance` says nothing about it in its signature: the dependency is invisible and cannot be substituted (the catch: testing a "foreign" instance).

### 2. Singleton state leaks between tests

A shared counter showed "after test A: 2" and "test B starts with: 2" (verified).

### 3. A shallow copy shares nested objects

After editing the copy the original changed: `tags=[draft,shared?]`, `city=Oslo` (verified in C# and Python).

### 4. `ICloneable` says nothing about depth

The interface does not define the semantics; in an API explicit `DeepCopy`/`ShallowCopy` are better.

### 5. A builder without validation

An object is built with an invalid combination (GET with a body): validation at `Build()` prevents it (verified: "rejected: GET cannot have a body").

### 6. A factory with an unknown key

A registry must report the error explicitly (verified: "unknown format 'xml'"), not return `null`.

### 7. Double-checked locking without synchronisation

In languages with a memory model without barriers the publication of an object may be partly visible: use ready-made tools (`Lazy<T>`, a module) instead of inventing your own.

## Trade-offs and alternatives

| Choice | Pros | Cons |
|---|---|---|
| `new` directly | simple | rigid coupling, hard substitution |
| a simple factory | flexible and cheap | grows with the number of variants |
| Abstract Factory | consistency of families | many classes |
| Builder | validation and readability | an extra class |
| a DI container | creation and lifetime in one place | dependence on the container |
| Singleton | one instance | global state |

## Interview questions

<details><summary>1. Which creational patterns do you know?</summary>

Singleton, Factory Method, Abstract Factory, Builder, Prototype (five of the 23 GoF patterns).

→ [Basics](basics.en.md#why-creational-patterns-exist)

</details>

<details><summary>2. How does Factory Method differ from Abstract Factory?</summary>

Factory Method creates one product (the choice is the subclass's); Abstract Factory creates a family of related products.

→ [Basics](basics.en.md#abstract-factory--a-family-of-matching-products)

</details>

<details><summary>3. Trick: why is Singleton called an anti-pattern?</summary>

It is global state: a hidden dependency, hard tests, an SRP violation; the mitigation is one instance in a container.

→ [Advanced theory](advanced.en.md#singleton-against-dependency-injection)

</details>

<details><summary>4. How do you make a Singleton thread safe in C#?</summary>

`Lazy<T>` (thread safe by default) or a static initialiser.

→ [Advanced theory](advanced.en.md#thread-safety-of-lazy-creation)

</details>

<details><summary>5. When do you need a Builder?</summary>

Many parameters, step-by-step assembly, validation across a set, an immutable result.

→ [Basics](basics.en.md#builder--step-by-step-assembly)

</details>

<details><summary>6. Trick: what replaces a Builder in Python?</summary>

Named arguments with defaults and a `dataclass`; a Builder when you need step-by-step assembly with validation.

→ [Advanced theory](advanced.en.md#builder-against-named-arguments)

</details>

<details><summary>7. How does a shallow copy differ from a deep one?</summary>

A shallow one shares nested objects with the original, a deep one copies them recursively.

→ [Basics](basics.en.md#prototype--copying-a-specimen)

</details>

<details><summary>8. Trick: what is wrong with `ICloneable`?</summary>

It does not define whether the copy is deep or shallow; for an API explicit methods are better.

→ [Gotcha 4](#4-icloneable-says-nothing-about-depth)

</details>

<details><summary>9. How are Factory Method and Template Method related?</summary>

Factory Method is a special case of Template Method: a skeleton in the base, creating the product is an abstract step.

→ [Internals](#internals)

</details>

<details><summary>10. Why a simple factory if it is not GoF?</summary>

It chooses an implementation by a parameter without a hierarchy of subclasses: cheap and enough in most cases.

→ [Basics](basics.en.md#a-simple-factory-not-gof)

</details>

<details><summary>11. Trick: how do you replace a Singleton while keeping "one instance"?</summary>

Register the service as a singleton in a container and inject it; the global access disappears.

→ [Advanced theory](advanced.en.md#singleton-against-dependency-injection)

</details>

<details><summary>12. When is Prototype better than creating from scratch?</summary>

When copying a ready complex object is cheaper than assembling it or the needed class is not known in advance.

→ [Reference](#the-patterns-of-the-group)

</details>

## Cheat sheet

```text
Singleton       : one instance - let the DI container own it (Lazy<T> / module if static is unavoidable)
Factory Method  : base class = algorithm, subclass = which product      Simple factory: dict / registry of creators
Abstract Factory: one factory = one matching family                     Builder: step by step + validate in Build()
Prototype       : copy a specimen - decide deep vs shallow explicitly
```

- Creation is a separate responsibility.
- A pattern is introduced for a real reason.

## Related materials

- Previous level: [advanced theory](advanced.en.md)
- Before: [02 · Core design principles](../02-core-principles/expert.en.md)
- Next module: [04 · Structural GoF patterns](../04-structural-patterns/overview.en.md)

## Sources

- [Design Patterns (Wikipedia)](https://en.wikipedia.org/wiki/Design_Patterns)
- [Singleton pattern (Wikipedia)](https://en.wikipedia.org/wiki/Singleton_pattern)
- [`Lazy<T>` — .NET API](https://learn.microsoft.com/en-us/dotnet/api/system.lazy-1)
- [copy — Shallow and deep copy operations](https://docs.python.org/3/library/copy.html)
