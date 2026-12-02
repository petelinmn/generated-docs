---
title: "Core design principles"
lang: en
track: software-design
kind: module
doc: overview
slug: 02-core-principles
part: 1
levels: [1, 2, 3, 4]
tags: [dry,kiss,yagni,law-of-demeter,tell-dont-ask,composition-over-inheritance,coupling,cohesion,grasp]
versions: "C# 15 (.NET 11); Python 3.12+ (checked on 3.15)"
status: verified
updated: 2026-12-02
---

# Core design principles

🌐 [Русский](overview.ru.md) · **English**

> The short rules behind good design: do not repeat knowledge, do not overcomplicate, do not write ahead of need, do not talk to strangers, tell an object instead of asking, composition over inheritance.

## In short

The principles in this module are smaller than SOLID and serve daily decisions when reading and editing code: **DRY** (one piece of knowledge, one place), **KISS** (simpler), **YAGNI** (do not write until needed), the **Law of Demeter** (talk only to your neighbours), **Tell, Don't Ask** (command, do not query state), **composition over inheritance**. Above them stand two measures of quality: **coupling** (the lower the better) and **cohesion** (the higher the better), and a set called GRASP helps to assign responsibilities.

## Key ideas

- **DRY is about knowledge, not lines**: two similar pieces of code that change for different reasons are not duplication.
- **KISS and YAGNI** protect against needless abstractions: complexity costs money now, while its benefit is hypothetical.
- **The Law of Demeter** limits chains `a.b.c.d`: a caller must not know the structure of its neighbours.
- **Tell, Don't Ask**: the rule "no overdraft" must live in the object that holds the account, not in every caller.
- **Composition is more flexible than inheritance**: behaviour is assembled from parts at run time, and hierarchies do not multiply.
- **Coupling and cohesion** measure the quality of boundaries: a module covers one topic (high cohesion) and knows little about others (low coupling).
- **The principles conflict with each other** (DRY against independence, KISS against flexibility): the choice is a compromise for the situation.

## Minimal example

The rule "a user name is 3–12 letters" is written in one place, and both scenarios obey it (DRY):

```python
MIN_LENGTH, MAX_LENGTH = 3, 12                            # one place that knows the rule


def is_valid_user_name(name: str) -> bool:
    return MIN_LENGTH <= len(name) <= MAX_LENGTH and name.isalpha()


def can_register(name: str) -> bool:
    return is_valid_user_name(name)


def can_rename(name: str) -> bool:
    return is_valid_user_name(name)


print("register 'AnnaMariaOlsen':", can_register("AnnaMariaOlsen"))
print("rename   'AnnaMariaOlsen':", can_rename("AnnaMariaOlsen"))
```

```text
register 'AnnaMariaOlsen': False
rename   'AnnaMariaOlsen': False
```

All examples were run on C# (.NET 11) and Python 3.15. Details are in the [basic theory](basics.en.md).

## When to use and when not

| Situation | Principle |
|---|---|
| The same rule was changed in one place and forgotten in three | DRY |
| You want to add extensibility "for growth" | YAGNI, KISS |
| A caller clings to the structure of foreign objects | the Law of Demeter |
| The check of an invariant multiplied across callers | Tell, Don't Ask |
| A hierarchy grows with every new combination of properties | composition |

- ❌ Do not merge code that is similar by accident: a shared abstraction will bind what must change independently.
- ❌ Do not turn every call into a chain of delegates just to satisfy Demeter.

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | six principles: bad and good code in C# and Python |
| [2. Advanced theory](advanced.en.md) | coupling and cohesion, the rule of three, exceptions to Demeter, GRASP |
| [3. Expert theory](expert.en.md) | reference of the principles and their conflicts, origins, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn software-design 02-core-principles level 5` |
| 6. Tests | not created yet — `/learn software-design 02-core-principles level 6` |

## Related materials

- Prerequisites: [01 · SOLID](../01-solid/overview.en.md)
- Next: [03 · Creational GoF patterns](../03-creational-patterns/overview.en.md)
- In C#: [OOP basics](../../../csharp/modules/04-oop-basics/overview.en.md), [Application architecture](../../../csharp/modules/21-architecture/overview.en.md)
- In Python: [the Python track](../../../python/overview.en.md)
