---
title: "Behavioural GoF patterns, part 2"
lang: en
track: software-design
kind: module
doc: overview
slug: 06-behavioral-patterns-2
part: 2
levels: [1, 2, 3, 4]
tags: [gof,behavioral-patterns,iterator,chain-of-responsibility,mediator,memento,visitor,interpreter]
versions: "C# 15 (.NET 11); Python 3.12+ (checked on 3.15)"
status: verified
updated: 2026-12-02
---

# Behavioural GoF patterns, part 2

🌐 [Русский](overview.ru.md) · **English**

> The remaining six behavioural patterns of the "Gang of Four": Iterator, Chain of Responsibility, Mediator, Memento, Visitor, Interpreter — traversal, handler chains, mediators, snapshots, operations over a structure and languages.

## In short

A continuation of [part one](../05-behavioral-patterns-1/overview.en.md). **Iterator** traverses a collection without exposing its structure; **Chain of Responsibility** passes a request along a chain of handlers; **Mediator** gathers the communication of many objects in one mediator; **Memento** saves and restores an object's state without breaking encapsulation; **Visitor** adds operations over a set of types without changing the types; **Interpreter** represents sentences of a simple language as a tree of objects. Iterator is built into languages (`foreach`, `for`), Chain is found almost everywhere as middleware, and Interpreter and Visitor are needed less often.

## Key ideas

- **Iterator separates traversal from the structure**: `yield` and generators make it almost free.
- **Chain of Responsibility decouples the sender of a request from the handler**; the order of links is part of the logic.
- **Mediator reduces "everyone with everyone" links to "everyone with the mediator"** but risks becoming a "god object".
- **Memento keeps an immutable snapshot**: the basis of Undo and transactions.
- **Visitor wins when operations are added and loses when types are added.**
- **Interpreter is justified for small grammars**: large ones need parser generators.
- **A pattern is not a goal**: much is already built into languages (iterators, `match`, `singledispatch`).

## Minimal example

Iterator: a collection yields elements one by one, and the consumer does not know how it is built:

```python
class Countdown:
    def __init__(self, start: int) -> None:
        self.start = start

    def __iter__(self):                          # a generator function returns an iterator
        for i in range(self.start, 0, -1):
            yield i


for n in Countdown(3):
    print(n, end=" ")
print()
print(",".join(str(n) for n in Countdown(5) if n % 2 == 1))
```

```text
3 2 1 
5,3,1
```

All examples were run on C# (.NET 11) and Python 3.15. Details are in the [basic theory](basics.en.md).

## When to use and when not

| Need | Pattern |
|---|---|
| Traverse a structure without exposing its internals | Iterator |
| Several checks/handlers of a request in order | Chain of Responsibility |
| Relieve a web of links between components | Mediator |
| Roll an object back to a previous state | Memento |
| Add operations over a stable set of types | Visitor |
| Evaluate expressions of a simple language | Interpreter |

- ❌ Do not write your own iterator where a generator is enough.
- ❌ Do not make a Visitor if element types are added often.

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | six patterns with code in C# and Python |
| [2. Advanced theory](advanced.en.md) | modifying a collection during traversal, middleware, a mediator and events, Visitor against `match`, how to choose |
| [3. Expert theory](expert.en.md) | reference of the patterns, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn software-design 06-behavioral-patterns-2 level 5` |
| 6. Tests | not created yet — `/learn software-design 06-behavioral-patterns-2 level 6` |

## Related materials

- Prerequisites: [05 · Behavioural patterns, part 1](../05-behavioral-patterns-1/overview.en.md), [04 · Structural patterns](../04-structural-patterns/overview.en.md)
- Next: [07 · Dependency injection](../07-dependency-injection/overview.en.md)
- In C#: [OOP basics](../../../csharp/modules/04-oop-basics/overview.en.md)
- In Python: [the Python track](../../../python/overview.en.md)
- Recipe: [Undo/redo with Command and Memento](../../recipes/undo-redo/overview.en.md)
- Recipe: [A validation pipeline](../../recipes/validation-pipeline/overview.en.md)
