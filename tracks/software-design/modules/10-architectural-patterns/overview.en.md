---
title: "Architectural patterns"
lang: en
track: software-design
kind: module
doc: overview
slug: 10-architectural-patterns
part: 2
levels: [1, 2, 3, 4]
tags: [layered-architecture,hexagonal-architecture,onion-architecture,clean-architecture,ports-and-adapters,dependency-rule]
versions: "C# 15 (.NET 11); Python 3.12+ (checked on 3.15)"
status: verified
updated: 2026-12-02
---

# Architectural patterns

🌐 [Русский](overview.ru.md) · **English**

> How to organize a whole application: layered, hexagonal (ports and adapters), onion and clean architectures — and the shared dependency rule that unites them.

## In short

GoF patterns describe individual classes; **architectural patterns** describe a whole application — what parts it has and in which direction the dependencies point. In a **layered** architecture layers depend from top to bottom (UI → business logic → data). In **hexagonal** (ports and adapters), **onion** and **clean** architectures the domain is in the centre and depends on nothing, while the database, the UI and external services are plugged in from outside through interfaces. The shared idea is the **dependency rule**: dependencies point inward, towards the domain. It applies [DIP](../01-solid/overview.en.md) and [dependency injection](../07-dependency-injection/overview.en.md) at the scale of an application; at the scale of a system the same questions are covered by the [system design track](../../../system-design/modules/11-architecture-styles/overview.en.md).

## Key ideas

- **The direction of dependencies matters more than the number of layers**: business logic must not know about the database and the UI.
- **Layered architecture is simple but by default pulls a dependency towards data**: layers go top to bottom, the domain depends on storage.
- **Ports and adapters**: the core defines interfaces (ports), the outside world implements them (adapters).
- **Onion and clean architectures are the same rule as rings**: the domain is the centre, infrastructure is the outer ring.
- **The dependency rule is checked by architecture tests**, not only by review.
- **Not every application needs rings**: for simple CRUD two or three layers are enough.
- **Architecture is decisions that are expensive to change**: make them consciously.

## Minimal example

Three layers: each one calls only the layer below it:

```python
class OrderStore:                                # data layer: the lowest, knows nothing about the layers above
    def __init__(self) -> None:
        self._rows = {1: 120, 2: 40}

    def find(self, id: int):
        return self._rows.get(id)


class OrderService:                              # business layer: depends only on the data layer
    def __init__(self, store: OrderStore) -> None:
        self._store = store

    def describe(self, id: int) -> str:
        total = self._store.find(id)
        if total is None:
            return "unknown order"
        return f"big order: {total}" if total > 100 else f"small order: {total}"


class OrderPage:                                 # presentation layer: depends only on the business layer
    def __init__(self, service: OrderService) -> None:
        self._service = service

    def render(self, id: int) -> str:
        return f"<p>{self._service.describe(id)}</p>"


page = OrderPage(OrderService(OrderStore()))
for id in (1, 2, 3):
    print(page.render(id))
```

```text
<p>big order: 120</p>
<p>small order: 40</p>
<p>unknown order</p>
```

All examples were run on C# (.NET 11) and Python 3.15. Details are in the [basic theory](basics.en.md).

## When to use and when not

| Situation | What to take |
|---|---|
| A simple application, mostly CRUD | layered architecture |
| Complex domain logic, many external systems | hexagonal, onion or clean |
| Domain tests without a database and UI are needed | ports and adapters |
| Several interfaces to one core (HTTP, console, a queue) | hexagonal |
| A small utility or a script | no architectural patterns |

- ❌ Do not introduce rings and ports for an application that stores three tables.
- ❌ Do not call an architecture "clean" if the domain imports the ORM.

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | layers, ports and adapters, clean architecture, the dependency rule |
| [2. Advanced theory](advanced.en.md) | comparing the patterns, architecture tests, boundaries and DTOs, migration |
| [3. Expert theory](expert.en.md) | reference, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn software-design 10-architectural-patterns level 5` |
| 6. Tests | not created yet — `/learn software-design 10-architectural-patterns level 6` |

## Related materials

- Prerequisites: [01 · SOLID](../01-solid/overview.en.md), [07 · Dependency injection](../07-dependency-injection/overview.en.md), [09 · Data access patterns](../09-data-access-patterns/overview.en.md)
- Next: [11 · Domain-driven design](../11-domain-driven-design/overview.en.md)
- In C#: [Application architecture](../../../csharp/modules/21-architecture/overview.en.md)
- In system design: [Architecture styles](../../../system-design/modules/11-architecture-styles/overview.en.md)
- Recipe: [Plugin architecture](../../recipes/plugin-architecture/overview.en.md)
- Further on APIs: [15 · REST as an architectural style](../15-rest-architecture/overview.en.md)
