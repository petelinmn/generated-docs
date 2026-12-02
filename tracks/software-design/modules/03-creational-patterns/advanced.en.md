---
title: "Creational patterns: advanced"
lang: en
track: software-design
kind: module
doc: advanced
slug: 03-creational-patterns
part: 1
tags: [gof,creational-patterns,singleton,factory-method,abstract-factory,builder,prototype]
versions: "C# 15 (.NET 11); Python 3.12+ (checked on 3.15)"
status: verified
updated: 2026-12-02
---

# Creational patterns: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basic theory](basics.en.md).

## Singleton against dependency injection

The criticism of Singleton is old and serious: it is **global state**, a hidden dependency (not visible in the signature, only in the implementation), harder tests (shared state between tests, as in the counter example) and a violation of SRP (the class also guards its own uniqueness). The main mitigation is dependency injection: **one instance** is created and held by a container, and consumers receive it as an ordinary dependency. The "exactly one" requirement stays, the global access disappears. In C# the built-in container registers a service as `AddSingleton<TService, TImpl>()` ([Dependency injection](../../../csharp/modules/13-di-config-logging/basics.en.md)).

| Approach | One instance | Substitution in a test | Hidden dependencies |
|---|---|---|---|
| the classic Singleton (`Instance`) | yes | hard | yes |
| one instance in a container | yes | easy | no |
| a static class | yes | hard | yes |

## Thread safety of lazy creation

A naive check `if (_instance == null) _instance = new ...` in a multithreaded program can create two instances. The solutions:

| Solution | Essence |
|---|---|
| `Lazy<T>` (C#) | thread safe by default: the value is created once (per the documentation the mode is `ExecutionAndPublication`) |
| a static initialiser (C#) | the runtime guarantees one-time initialisation of a type |
| double-checked locking | a fast path without a lock, a slow one under a lock (like `__new__` in the Python example) |
| a module (Python) | an import is executed once |

In the example above 8 threads got the same instance and the constructor ran once.

## Factories: three levels

| Technique | When |
|---|---|
| a simple factory (a function, a registry) | choice by a parameter, few creators |
| Factory Method | a general algorithm in the base, the choice of product in subclasses |
| Abstract Factory | a whole matching set is needed |

Factories are useful not on their own but together with the principles: the caller depends on the product's interface ([DIP](../01-solid/basics.en.md#d--depend-on-abstractions)), and a new variant is added as a new class ([OCP](../01-solid/basics.en.md#o--open-for-extension-closed-for-modification)). For a "string → creator" registry you must decide what to do with an unknown key: the example above throws a clear exception.

## Builder against named arguments

| Language | What replaces a builder |
|---|---|
| C# | object initialisers, `record` with `required`/`init`, `with` expressions |
| Python | named arguments with defaults, `dataclass` |

A builder is justified when you need **step-by-step** assembly and **validation across a set** of parameters ("GET cannot have a body"), when assembly goes step by step from different parts of the program or an immutable object with complex rules is created. For simple data an initialiser or kwargs is enough.

## Prototype: shallow and deep copy

| Operation | C# | Python |
|---|---|---|
| shallow copy | `MemberwiseClone()` | `copy.copy(x)` |
| deep copy | manual or serialisation | `copy.deepcopy(x)` |
| a copy of a record with a change | `with` for `record` | `dataclasses.replace(x, ...)` |

`MemberwiseClone` and `copy.copy` copy fields but **references to nested objects stay shared** (verified: editing the copy changed the original). `copy.deepcopy` copies recursively and can handle cyclic references. In C# the `ICloneable` interface does not say whether the copy is deep or shallow, so it is advised not to use it in public APIs: explicit methods (`DeepCopy`) are better.

## How to choose

1. Is `new` enough? If a class is created in one place and does not change, no pattern is needed.
2. Do you need to choose an implementation by a parameter? A simple factory or a registry.
3. Many optional parts, validation across a set? A Builder (or kwargs/an initialiser).
4. Do you need a matching set of different objects? Abstract Factory.
5. Do you need one instance? A container, not a static Singleton.
6. Is copying a complex object cheaper than creating it? Prototype (with explicit deep copying).

## Best practices

- Create objects in one place (the composition root), the rest of the code receives ready objects.
- Singleton only under a container's control; do not let classes guard their own uniqueness.
- A builder yields an immutable object and validates it at `Build()`.
- For Prototype decide explicitly what is copied deeply; say so in the method name.
- Do not introduce a factory "for growth": wait for the second variant.

## Common mistakes

- ❌ A Singleton with public mutable state → ✅ immutable data or a container.
- ❌ Double-checked locking without proper synchronisation → ✅ `Lazy<T>`, a static initialiser, a module.
- ❌ `ICloneable` without an agreement on depth → ✅ explicit `DeepCopy`/`ShallowCopy`.
- ❌ A factory returning a concrete class → ✅ the product's interface.
- ❌ A huge Builder for three fields → ✅ an initialiser or kwargs.

## Related materials

- Before: [basics](basics.en.md)
- Next: [expert theory](expert.en.md)
- [01 · SOLID](../01-solid/advanced.en.md) — DIP and dependency injection
- Next module: [04 · Structural GoF patterns](../04-structural-patterns/overview.en.md)

## Sources

- [Singleton pattern (Wikipedia)](https://en.wikipedia.org/wiki/Singleton_pattern)
- [`Lazy<T>` — .NET API](https://learn.microsoft.com/en-us/dotnet/api/system.lazy-1)
- [copy — Shallow and deep copy operations](https://docs.python.org/3/library/copy.html)
