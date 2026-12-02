---
title: "Code smells and refactoring"
lang: en
track: software-design
kind: module
doc: overview
slug: 08-code-smells-and-refactoring
part: 2
levels: [1, 2, 3, 4]
tags: [code-smells,refactoring,characterization-test,extract-method,primitive-obsession,technical-debt]
versions: "C# 15 (.NET 11); Python 3.12+ (checked on 3.15)"
status: verified
updated: 2026-12-02
---

# Code smells and refactoring

🌐 [Русский](overview.ru.md) · **English**

> How to recognize bad design by its signs ("code smells") and fix it safely in small steps without changing behaviour.

## In short

A **code smell** is a superficial sign that the design may have a problem: a long method, a large class, a switch on a type, the same pair of parameters everywhere. A smell is not a bug but a reason to look more closely. **Refactoring** is changing the structure of code without changing its observable behaviour, in small verifiable steps. The main condition of safety is tests that pin the current behaviour (in old code, "characterization" tests). Refactoring applies the [SOLID](../01-solid/overview.en.md) principles and the [core design principles](../02-core-principles/overview.en.md) to code that is already written.

## Key ideas

- **A smell is a hypothesis, not a verdict**: context decides whether to fix it.
- **Refactoring does not change behaviour**: adding features and refactoring are not mixed in one step.
- **Tests first**: without them you cannot know that behaviour is preserved.
- **Small steps and frequent commits**: every step is verified and can be rolled back.
- **The names of techniques** (Extract Method, Move Method, Introduce Parameter Object) are a shared team language.
- **Patterns are the goal of refactoring, not its start**: first remove the smell, then, if needed, arrive at a pattern.
- **Technical debt grows if smells accumulate**: fix them as you go.

## Minimal example

A long function is split into small ones with clear names, and the result did not change:

```python
def receipt_before(items, member):               # a long function doing three things
    total = 0
    for name, price, qty in items:
        total += price * qty
    if member:
        total *= 0.9
    lines = [f"{name} x{qty} = {price * qty:.2f}" for name, price, qty in items]
    lines.append(f"TOTAL {total:.2f}")
    return "\n".join(lines)


def subtotal(items):
    return sum(price * qty for _, price, qty in items)


def total(items, member):
    return subtotal(items) * 0.9 if member else subtotal(items)


def lines(items):
    return [f"{name} x{qty} = {price * qty:.2f}" for name, price, qty in items]


def receipt_after(items, member):                # reads like a table of contents
    return "\n".join([*lines(items), f"TOTAL {total(items, member):.2f}"])


items = [("pen", 1.5, 4), ("book", 12, 1)]
print(receipt_after(items, member=True))
print(f"same as before: {receipt_before(items, True) == receipt_after(items, True)}")
```

```text
pen x4 = 6.00
book x1 = 12.00
TOTAL 16.20
same as before: True
```

All examples were run on C# (.NET 11) and Python 3.15. Details are in the [basic theory](basics.en.md).

## When to use and when not

| Situation | What to do |
|---|---|
| You need to change hard-to-read code | refactor first, then change |
| The code works, does not change and does not get in the way | leave it |
| There are no tests | characterization tests first |
| You need both to fix behaviour and to clean up | two separate steps |

- ❌ Do not rewrite everything from scratch if you can improve it piece by piece.
- ❌ Do not refactor "while you are at it" without tests.

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | the main smells and refactoring techniques with code in C# and Python |
| [2. Advanced theory](advanced.en.md) | the refactoring process, characterization tests, technical debt, how to choose a technique |
| [3. Expert theory](expert.en.md) | a catalogue of smells, refactoring gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn software-design 08-code-smells-and-refactoring level 5` |
| 6. Tests | not created yet — `/learn software-design 08-code-smells-and-refactoring level 6` |

## Related materials

- Prerequisites: [01 · SOLID](../01-solid/overview.en.md), [02 · Core design principles](../02-core-principles/overview.en.md)
- Next: [09 · Data access patterns](../09-data-access-patterns/overview.en.md)
- Analogs: [12 · Anti-patterns](../12-anti-patterns/overview.en.md)
- Before: [07 · Dependency injection](../07-dependency-injection/overview.en.md)
- In C#: [OOP basics](../../../csharp/modules/04-oop-basics/overview.en.md), [Application architecture](../../../csharp/modules/21-architecture/overview.en.md)
- In Python: [the Python track](../../../python/overview.en.md)
