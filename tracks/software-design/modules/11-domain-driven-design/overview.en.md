---
title: "Domain-driven design"
lang: en
track: software-design
kind: module
doc: overview
slug: 11-domain-driven-design
part: 3
levels: [1, 2, 3, 4]
tags: [ddd,domain-driven-design,entity,value-object,aggregate,domain-event,bounded-context,ubiquitous-language]
versions: "C# 15 (.NET 11); Python 3.12+ (checked on 3.15)"
status: verified
updated: 2026-12-02
---

# Domain-driven design

🌐 [Русский](overview.ru.md) · **English**

> An approach to complex subject areas: a shared language with experts, bounded contexts and the building blocks of a model — entities, value objects, aggregates, domain events.

## In short

**Domain-driven design** (DDD, Eric Evans, 2003) builds software around a model of the subject area agreed with experts. It has two parts. **Strategic**: the ubiquitous language, subdomains and **bounded contexts** — boundaries inside which terms are unambiguous. **Tactical** — the building blocks of the model: an **entity** (has identity), a **value object** (defined by its values), an **aggregate** (a group of objects with one entry point and invariants), a **domain service**, a **repository** and a **domain event**. DDD pays off where the logic is complex, not the technology; for simple CRUD it is excessive. The tactical blocks implement the [data access patterns](../09-data-access-patterns/overview.en.md) and [architectural patterns](../10-architectural-patterns/overview.en.md).

## Key ideas

- **A ubiquitous language**: the words in conversation with experts, in tests and in code coincide.
- **A bounded context**: one word ("product") means different things in sales and shipping; every context has its own model.
- **An entity is defined by identity**, a value object by its values and is immutable.
- **An aggregate protects an invariant**: changes go only through the aggregate root.
- **Other aggregates are referenced by identifier**, and one transaction changes one aggregate.
- **Domain events record facts** and connect aggregates and contexts.
- **DDD is for complex logic**: for simple CRUD it is dead weight.

## Minimal example

A value object is compared by values, an entity by identity:

```python
from dataclasses import dataclass
from uuid import UUID, uuid4


@dataclass(frozen=True)                          # value object: no identity, equality by value, immutable
class Money:
    amount: float
    currency: str

    def add(self, other: "Money") -> "Money":
        if other.currency != self.currency:
            raise ValueError("different currencies")
        return Money(self.amount + other.amount, self.currency)


class Customer:                                  # entity: identity matters, state may change over time
    def __init__(self, id: UUID, name: str) -> None:
        self.id, self.name = id, name

    def __eq__(self, other) -> bool:             # equality by identity
        return isinstance(other, Customer) and other.id == self.id

    def __hash__(self) -> int:
        return hash(self.id)


print(Money(5, "EUR") == Money(5, "EUR"))        # two different objects, equal values

id = uuid4()
before = Customer(id, "Ann")
after = Customer(id, "Ann Smith")                # the same customer, renamed
print(f"same customer: {before == after}")
print(f"different customers: {Customer(uuid4(), 'Ann') != before}")
```

```text
True
same customer: True
different customers: True
```

All examples were run on C# (.NET 11) and Python 3.15. Details are in the [basic theory](basics.en.md).

## When to use and when not

| Situation | Approach |
|---|---|
| Complex business rules, many terms | DDD |
| Experts and developers speak different languages | a ubiquitous language |
| Different parts of the system understand one notion differently | bounded contexts |
| Simple CRUD, few rules | no DDD |
| Technical complexity (performance, integrations) without complex logic | other approaches |

- ❌ Do not apply DDD for the sake of terminology: without complex logic it only adds layers.
- ❌ Do not build "one model for everything": it will fall apart on contradictions.

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | entities, value objects, aggregates, events, contexts with code in C# and Python |
| [2. Advanced theory](advanced.en.md) | aggregate boundaries, consistency, the context map, subdomains, domain services |
| [3. Expert theory](expert.en.md) | reference, gotchas (equality, hashing), interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn software-design 11-domain-driven-design level 5` |
| 6. Tests | not created yet — `/learn software-design 11-domain-driven-design level 6` |

## Related materials

- Prerequisites: [09 · Data access patterns](../09-data-access-patterns/overview.en.md), [10 · Architectural patterns](../10-architectural-patterns/overview.en.md)
- Next: [12 · Anti-patterns](../12-anti-patterns/overview.en.md)
- In system design: [Event sourcing and CQRS](../../../system-design/modules/13-event-sourcing-and-cqrs/overview.en.md), [Architecture styles](../../../system-design/modules/11-architecture-styles/overview.en.md)
- In C#: [Application architecture](../../../csharp/modules/21-architecture/overview.en.md)
- In EF Core: [Patterns and architecture](../../../entity-framework-core/modules/17-patterns-and-architecture/overview.en.md) — DDD aggregates and EF Core
