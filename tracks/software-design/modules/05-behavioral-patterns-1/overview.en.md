---
title: "Behavioural GoF patterns, part 1"
lang: en
track: software-design
kind: module
doc: overview
slug: 05-behavioral-patterns-1
part: 1
levels: [1, 2, 3, 4]
tags: [gof,behavioral-patterns,strategy,observer,command,state,template-method]
versions: "C# 15 (.NET 11); Python 3.12+ (checked on 3.15)"
status: verified
updated: 2026-12-02
---

# Behavioural GoF patterns, part 1

🌐 [Русский](overview.ru.md) · **English**

> The five most common behavioural patterns of the "Gang of Four": Strategy, Observer, Command, State, Template Method — how to distribute responsibilities among objects and swap behaviour.

## In short

Behavioural patterns describe **how objects interact and share responsibilities**. This part has the five most practical ones: **Strategy** (interchangeable algorithms), **Observer** (notifying subscribers), **Command** (a request as an object: queue, log, undo), **State** (behaviour depends on a state) and **Template Method** (the skeleton of an algorithm in the base, the steps in subclasses). The other six are in the [next module](../06-behavioral-patterns-2/overview.en.md). For Strategy, Observer and Command modern languages provide built-in means (functions, events), and the pattern often reduces to them.

## Key ideas

- **Strategy chooses an algorithm from outside**: the object receives it as a dependency and does not know which one it is ([DIP](../01-solid/overview.en.md)).
- **Observer decouples the source from subscribers** but requires unsubscribing: otherwise the source keeps the subscriber alive.
- **Command turns a call into an object**: it can be queued, logged and undone.
- **State moves the `if` on the state into state classes**; the transitions between them are part of the model.
- **Template Method is inheritance used to reuse a skeleton**; subclasses supply the steps.
- **Strategy and State look alike structurally**, but the client picks a strategy while a state changes by itself.
- **A pattern is not a goal**: a function or an event is often simpler than a class.

## Minimal example

Strategy: the way to calculate shipping is passed into the order as a function:

```python
from typing import Callable

# a strategy is just a function: no class hierarchy needed
def standard(weight_kg: float) -> float:
    return 5 + weight_kg


def express(weight_kg: float) -> float:
    return 15 + weight_kg * 2


class Order:
    def __init__(self, shipping: Callable[[float], float]) -> None:
        self._shipping = shipping                # injected, the order does not choose it

    def shipping_cost(self, weight_kg: float) -> float:
        return self._shipping(weight_kg)


print(f"standard: {Order(standard).shipping_cost(3)}")
print(f"express:  {Order(express).shipping_cost(3)}")
print(f"pickup:   {Order(lambda w: 0).shipping_cost(3)}")
```

```text
standard: 8
express:  21
pickup:   0
```

All examples were run on C# (.NET 11) and Python 3.15. Details are in the [basic theory](basics.en.md).

## When to use and when not

| Need | Pattern |
|---|---|
| Swap an algorithm (sorting, discounts, shipping) | Strategy |
| Notify an unknown number of subscribers about a change | Observer |
| Queue, log and undo actions | Command |
| Behaviour depends strongly on a state, transitions are strict | State |
| An algorithm with a fixed order of steps and variable details | Template Method |

- ❌ Do not create a hierarchy of strategies for two variants that will not grow: an `if` or a function is enough.
- ❌ Do not subscribe to events without a plan for unsubscribing.

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | five patterns with code in C# and Python |
| [2. Advanced theory](advanced.en.md) | Strategy against State, events in C# and Python, Command with undo, Template Method against Strategy, how to choose |
| [3. Expert theory](expert.en.md) | reference of the patterns, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn software-design 05-behavioral-patterns-1 level 5` |
| 6. Tests | not created yet — `/learn software-design 05-behavioral-patterns-1 level 6` |

## Related materials

- Prerequisites: [01 · SOLID](../01-solid/overview.en.md), [04 · Structural GoF patterns](../04-structural-patterns/overview.en.md)
- Next: [06 · Behavioural GoF patterns, part 2](../06-behavioral-patterns-2/overview.en.md)
- In C#: [OOP basics](../../../csharp/modules/04-oop-basics/overview.en.md)
- In Python: [the Python track](../../../python/overview.en.md)
- Recipe: [Undo/redo with Command and Memento](../../recipes/undo-redo/overview.en.md)
