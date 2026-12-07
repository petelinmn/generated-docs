---
title: "SOLID principles"
lang: en
track: software-design
kind: module
doc: overview
slug: 01-solid
part: 1
levels: [1, 2, 3, 4]
tags: [solid,srp,ocp,lsp,isp,dip,design-principles]
versions: "C# 15 (.NET 11); Python 3.12+ (checked on 3.15)"
status: verified
updated: 2026-12-04
---

# SOLID principles

🌐 [Русский](overview.ru.md) · **English**

> Five object-oriented design principles that make code resilient to change: one reason to change, extension without editing, honest subtypes, narrow interfaces, dependence on abstractions.

## In short

SOLID is an acronym of five principles: **S**ingle responsibility, **O**pen–closed, **L**iskov substitution, **I**nterface segregation, **D**ependency inversion. They are not about "beauty" but about the cost of change: well-designed code changes locally, does not break its neighbours and can be tested without the whole application. The principles are heuristics, not laws: apply them when change hurts, not "just in case".

## Key ideas

- **S — a class has one reason to change**: it answers to one "actor" and does not do everything.
- **O — open for extension, closed for modification**: new behaviour is added as new code, not by editing proven code.
- **L — a subtype replaces its base type** without breaking the caller's expectations: the contract matters more than "is a".
- **I — a client does not depend on methods it does not use**: many narrow roles beat one fat interface.
- **D — high-level modules do not depend on details**: both depend on an abstraction owned by the high level.
- **A violation is felt through symptoms**: an edit in five places (S, O), `NotSupportedException` in a subclass (L, I), impossible to test without the network (D).
- **Overdoing it hurts**: an interface per class and abstractions "for growth" are also against common sense (YAGNI, [module 02](../02-core-principles/overview.en.md)).

## Minimal example

Principle D in its shortest form: a service gets its dependency from outside and knows nothing about how it works.

```python
class OrderService:
    def __init__(self, sender):                           # depends on an abstraction, not on SMTP
        self._sender = sender

    def place(self, email):
        self._sender.send(email, "order accepted")


class PrintSender:
    def send(self, to, text):
        print(f"-> {to}: {text}")


OrderService(PrintSender()).place("ann@example.com")
```

```text
-> ann@example.com: order accepted
```

All examples of the module were run: C# on .NET 11, Python on 3.15 (the code targets 3.12+). Details are in the [basic theory](basics.en.md).

## When to use and when not

| Situation | What to do |
|---|---|
| A class changes for different reasons, tests are heavy | split responsibilities (S), extract dependencies (D) |
| Every new "kind" needs an edit of a `switch` | polymorphism or strategies (O) |
| A subclass throws `NotSupportedException` | rethink the hierarchy (L, I) |
| A prototype, a one-week script, a single behaviour | do not complicate: principles matter when there is change |

- ❌ Do not introduce an interface "just in case" for a class with one implementation and no reason to change.
- ❌ Do not read the principles as "a class = one method".

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | the five principles: bad and good code in C# and Python |
| [2. Advanced theory](advanced.en.md) | contracts and LSP, covariance, DIP and DI, SOLID in Python, when it is overdone |
| [3. Expert theory](expert.en.md) | reference of the principles, origins, link to GoF patterns, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn software-design 01-solid level 5` |
| 6. Tests | not created yet — `/learn software-design 01-solid level 6` |

## Related materials

- Next: [02 · Core design principles](../02-core-principles/overview.en.md)
- Patterns that implement the principles: [03 · Creational GoF patterns](../03-creational-patterns/overview.en.md)
- In C#: [OOP basics](../../../csharp/modules/04-oop-basics/overview.en.md), [Dependency injection](../../../csharp/modules/13-di-config-logging/overview.en.md), [Application architecture](../../../csharp/modules/21-architecture/overview.en.md)
- In Python: [the Python track](../../../python/overview.en.md)
- [Go interfaces](../../../golang/modules/04-interfaces/overview.en.md)
