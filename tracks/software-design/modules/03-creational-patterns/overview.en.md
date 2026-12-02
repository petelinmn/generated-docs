---
title: "Creational GoF patterns"
lang: en
track: software-design
kind: module
doc: overview
slug: 03-creational-patterns
part: 1
levels: [1, 2, 3, 4]
tags: [gof,creational-patterns,singleton,factory-method,abstract-factory,builder,prototype]
versions: "C# 15 (.NET 11); Python 3.12+ (checked on 3.15)"
status: verified
updated: 2026-12-02
---

# Creational GoF patterns

🌐 [Русский](overview.ru.md) · **English**

> The five "Gang of Four" patterns that answer "how to create objects": Singleton, Factory Method, Abstract Factory, Builder, Prototype — and why creating objects should be decoupled from using them.

## In short

Creational patterns hide **how and which** object is created, so that the rest of the code depends on an abstraction, not on a concrete class ([DIP](../01-solid/overview.en.md)). Of the 23 GoF patterns five are creational: **Singleton** (a single instance), **Factory Method** (a subclass chooses what to create), **Abstract Factory** (a family of matching objects), **Builder** (step-by-step assembly of a complex object) and **Prototype** (copying a ready specimen). In practice a "simple factory" (a registry of creators) is added: it is not a GoF pattern but the most common technique.

## Key ideas

- **Creation is a separate responsibility**: `new` scattered around the code means replacing an implementation requires edits everywhere.
- **Singleton is dangerous**: it is global state; in applications prefer one instance in a container rather than a static.
- **Factory Method** keeps the algorithm in the base and leaves the choice of product to subclasses.
- **Abstract Factory** guarantees that the products of a family fit each other (a light theme will not mix with a dark one).
- **Builder** is needed when an object has many parameters and validation rules; in Python named arguments often replace it.
- **Prototype** requires deciding what to copy deeply: a shallow copy shares nested objects.
- **A pattern is not a goal**: apply it when creation is really complex or changes.

## Minimal example

The simplest factory is a registry: the report format is chosen by a string, and the calling code does not know the classes:

```python
class CsvExporter:
    def export(self, rows):
        return ",".join(rows)


class JsonExporter:
    def export(self, rows):
        return "[" + ",".join(f'"{r}"' for r in rows) + "]"


# Not a GoF pattern, but the most common "factory" in practice: a registry of creators.
_creators = {"csv": CsvExporter, "json": JsonExporter}


def create_exporter(fmt: str):
    try:
        return _creators[fmt]()
    except KeyError:
        raise ValueError(f"unknown format '{fmt}'") from None


print(create_exporter("json").export(["x", "y"]))
try:
    create_exporter("xml")
except ValueError as e:
    print(e)
```

```text
["x","y"]
unknown format 'xml'
```

All examples were run on C# (.NET 11) and Python 3.15. Details are in the [basic theory](basics.en.md).

## When to use and when not

| Need | Pattern |
|---|---|
| Choose an implementation by configuration or a parameter | a simple factory, Factory Method |
| Create matching sets of objects | Abstract Factory |
| Assemble an object from many optional parts with validation | Builder |
| Cheaply get a copy of a ready complex object | Prototype |
| Exactly one shared resource | one instance managed by a container (not the classic Singleton) |

- ❌ Do not introduce a factory for a class that is created in one place and does not change.
- ❌ Do not use Singleton as "convenient global access".

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | the five patterns and a simple factory: code in C# and Python |
| [2. Advanced theory](advanced.en.md) | thread safety, Singleton against DI, Builder against kwargs, deep copying, how to choose |
| [3. Expert theory](expert.en.md) | reference of the GoF patterns, relations, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn software-design 03-creational-patterns level 5` |
| 6. Tests | not created yet — `/learn software-design 03-creational-patterns level 6` |

## Related materials

- Prerequisites: [01 · SOLID](../01-solid/overview.en.md), [02 · Core design principles](../02-core-principles/overview.en.md)
- Next: [04 · Structural GoF patterns](../04-structural-patterns/overview.en.md)
- In C#: [Dependency injection](../../../csharp/modules/13-di-config-logging/overview.en.md), [OOP basics](../../../csharp/modules/04-oop-basics/overview.en.md)
- In Python: [the Python track](../../../python/overview.en.md)
