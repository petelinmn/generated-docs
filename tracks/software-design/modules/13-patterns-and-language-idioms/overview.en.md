---
title: "Patterns and language idioms"
lang: en
track: software-design
kind: module
doc: overview
slug: 13-patterns-and-language-idioms
part: 3
levels: [1, 2, 3, 4]
tags: [design-patterns,idioms,first-class-functions,closure,decorator,iterator,generator,pattern-matching,strategy]
versions: "C# 15 (.NET 11); Python 3.12+ (checked on 3.15)"
status: verified
updated: 2026-12-02
---

# Patterns and language idioms

🌐 [Русский](overview.ru.md) · **English**

> Many GoF patterns collapse in modern C# and Python into one language construct: a function, a closure, a decorator, a generator, pattern matching.

## In short

The GoF patterns were described in 1994 for languages without first-class functions, generators and pattern matching. A pattern is a **solution to a recurring problem**, not a mandatory class structure. If the language solves the problem with a built-in construct, a separate class hierarchy becomes ceremony. [Strategy](../06-behavioral-patterns-2/overview.en.md) turns into a function, [Decorator](../04-structural-patterns/overview.en.md) into a function decorator, [Iterator](../06-behavioral-patterns-2/overview.en.md) into a generator, [Visitor](../06-behavioral-patterns-2/overview.en.md) into pattern matching. The idea of the pattern stays, the form changes. You need both levels to read other people's code, to talk in the language of patterns and not to write the extra.

## Key ideas

- **A pattern is an idea, not a code template:** the form depends on the language's capabilities.
- **First-class functions** replace Strategy, Command, Template Method and part of Observer.
- **A closure** holds state instead of a class with one method.
- **A function decorator** (`@decorator` in Python, a higher-order function in C#) replaces a wrapper class.
- **A generator** (`yield`) replaces a hand-written Iterator.
- **Pattern matching** replaces Visitor for a closed set of types.
- **A class remains appropriate** when an object has state, several operations and invariants.

## Minimal example

A strategy as a function, without an interface or a class:

```python
# Classic Strategy: a class per algorithm
class TenPercent:
    def apply(self, price): return price * 0.9

# Idiomatic: a function is the strategy
def checkout(price, discount): return discount(price)

print(f"class: {checkout(100, TenPercent().apply)}")
print(f"lambda: {checkout(100, lambda p: p - 5)}")
rules = {"ten": lambda p: p * 0.9, "flat": lambda p: p - 5}
print(f"by name: {checkout(100, rules['flat'])}")
```

```text
class: 90.0
lambda: 95
by name: 95
```

All examples were run on C# (.NET 11) and Python 3.15. Details are in the [basic theory](basics.en.md).

## When to use and when not

| Situation | What to take |
|---|---|
| One method, no state | a function instead of a class |
| State and several operations must be kept | a class |
| An extensible set of types | polymorphism (an interface) |
| A closed set of types, many operations | pattern matching |
| Lazy traversal of a structure | a generator |
| The team speaks the language of GoF | name the pattern, implement it idiomatically |

- ❌ Do not drag a "Java-like" class hierarchy into Python: it is unidiomatic.
- ❌ Do not replace a class with a closure if state and several operations are needed.

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | Strategy and Decorator as functions, generators instead of Iterator |
| [2. Advanced theory](advanced.en.md) | Visitor and pattern matching, the pattern-to-construct mapping, when a class is better |
| [3. Expert theory](expert.en.md) | the mapping reference, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn software-design 13-patterns-and-language-idioms level 5` |
| 6. Tests | not created yet — `/learn software-design 13-patterns-and-language-idioms level 6` |

## Related materials

- Prerequisites: [04 · Structural patterns](../04-structural-patterns/overview.en.md), [05 · Behavioral patterns, part 1](../05-behavioral-patterns-1/overview.en.md), [06 · Behavioral patterns, part 2](../06-behavioral-patterns-2/overview.en.md)
- Next: [14 · Designing for testability](../14-designing-for-testability/overview.en.md)
- In C#: [Delegates, events, lambdas](../../../csharp/modules/09-delegates-events-lambdas/overview.en.md)
- In Python: [Control flow and functions](../../../python/modules/03-control-flow-and-functions/overview.en.md)
