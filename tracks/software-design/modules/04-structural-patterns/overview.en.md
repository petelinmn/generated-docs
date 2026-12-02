---
title: "Structural GoF patterns"
lang: en
track: software-design
kind: module
doc: overview
slug: 04-structural-patterns
part: 1
levels: [1, 2, 3, 4]
tags: [gof,structural-patterns,adapter,bridge,composite,decorator,facade,flyweight,proxy]
versions: "C# 15 (.NET 11); Python 3.12+ (checked on 3.15)"
status: verified
updated: 2026-12-02
---

# Structural GoF patterns

🌐 [Русский](overview.ru.md) · **English**

> Seven "Gang of Four" patterns about composing classes and objects into larger structures: Adapter, Bridge, Composite, Decorator, Facade, Flyweight, Proxy.

## In short

Structural patterns describe **how objects are connected to each other** without changing the objects themselves. Almost all of them rely on composition and a shared interface: a wrapper holds another object and delegates work to it ([composition over inheritance](../02-core-principles/overview.en.md)). They differ by **intent**: Adapter reconciles incompatible interfaces, Bridge separates an abstraction from its implementation, Composite builds a tree, Decorator adds behaviour, Facade simplifies the entry to a subsystem, Flyweight saves memory with shared objects, Proxy stands in for an object and controls access to it.

## Key ideas

- **A wrapper with the same interface**: Decorator and Proxy are indistinguishable by structure — only the goal differs (add behaviour or control access).
- **Adapter changes the interface, Decorator does not**: an adapter is needed when existing code "does not fit by shape".
- **Bridge is about axes of change that are separated in advance**: it prevents an explosion of subclasses "abstraction × implementation".
- **Composite gives a leaf and a branch one interface**, so the client does not tell one element from a tree.
- **Facade forbids nothing**: the subsystem can still be used directly.
- **Flyweight works only with immutable shared state**: a shared mutable object is a source of bugs.
- **A pattern is not a goal**: in Python functions and the dynamic features of the language replace a lot of this.

## Minimal example

Adapter brings a "foreign" class to the interface the application expects:

```python
class LegacySensor:                              # third-party code we cannot change
    def read_fahrenheit(self) -> float:
        return 98.6


class SensorAdapter:                             # exposes the interface our application expects
    def __init__(self, legacy: LegacySensor) -> None:
        self._legacy = legacy

    def celsius(self) -> float:
        return round((self._legacy.read_fahrenheit() - 32) * 5 / 9, 1)


sensor = SensorAdapter(LegacySensor())
print(f"{sensor.celsius()} C")
```

```text
37.0 C
```

All examples were run on C# (.NET 11) and Python 3.15. Details are in the [basic theory](basics.en.md).

## When to use and when not

| Need | Pattern |
|---|---|
| Connect a class with an unsuitable interface | Adapter |
| Change an abstraction and an implementation independently | Bridge |
| Work with a part–whole tree uniformly | Composite |
| Add behaviour to an object without multiplying subclasses | Decorator |
| Give a simple entry to a complex subsystem | Facade |
| Store a very large number of similar objects | Flyweight |
| Defer creation, cache, check permissions | Proxy |

- ❌ Do not wrap an object "just in case": every wrapper is one more layer in the call stack.
- ❌ Do not call every wrapper a facade: a facade simplifies a subsystem, it does not just rename methods.

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | seven patterns with code in C# and Python |
| [2. Advanced theory](advanced.en.md) | Decorator against Proxy and Adapter, Composite and type safety, dynamic proxies, how to choose |
| [3. Expert theory](expert.en.md) | reference of the GoF patterns, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn software-design 04-structural-patterns level 5` |
| 6. Tests | not created yet — `/learn software-design 04-structural-patterns level 6` |

## Related materials

- Prerequisites: [01 · SOLID](../01-solid/overview.en.md), [02 · Core design principles](../02-core-principles/overview.en.md), [03 · Creational patterns](../03-creational-patterns/overview.en.md)
- Next: [05 · Behavioural GoF patterns, part 1](../05-behavioral-patterns-1/overview.en.md)
- In C#: [OOP basics](../../../csharp/modules/04-oop-basics/overview.en.md), [Dependency injection](../../../csharp/modules/13-di-config-logging/overview.en.md)
- In Python: [the Python track](../../../python/overview.en.md)
