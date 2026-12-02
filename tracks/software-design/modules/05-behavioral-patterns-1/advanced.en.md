---
title: "Behavioural patterns, part 1: advanced"
lang: en
track: software-design
kind: module
doc: advanced
slug: 05-behavioral-patterns-1
part: 1
tags: [gof,behavioral-patterns,strategy,observer,command,state,template-method]
versions: "C# 15 (.NET 11); Python 3.12+ (checked on 3.15)"
status: verified
updated: 2026-12-02
---

# Behavioural patterns, part 1: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basic theory](basics.en.md).

## Strategy and State look alike but differ

The structure is the same: a context holds a reference to an object with a shared interface and delegates to it.

| | Strategy | State |
|---|---|---|
| Who chooses | the client from outside | the context/states themselves on transitions |
| Does it change during the object's life | rarely | constantly |
| Do the variants know each other | no | yes (a state knows the next one) |
| Goal | swap an algorithm | remove a `switch` on a state |

For a simple state machine without different behaviour an `enum` and a transition table are enough:
```python
from enum import Enum


class S(Enum):
    NEW = "New"
    PAID = "Paid"
    SHIPPED = "Shipped"


# (current state, action) -> next state; anything missing is an invalid transition
TRANSITIONS = {(S.NEW, "pay"): S.PAID, (S.PAID, "ship"): S.SHIPPED}


def apply(state: S, action: str) -> S:
    try:
        return TRANSITIONS[(state, action)]
    except KeyError:
        raise RuntimeError(f"{state.value}: cannot {action}") from None


state = S.NEW
for action in ("ship", "pay", "ship", "pay"):
    try:
        state = apply(state, action)
        print(f"{action} -> {state.value}")
    except RuntimeError as e:
        print(e)
```

```text
New: cannot ship
pay -> Paid
ship -> Shipped
Shipped: cannot pay
```

A transition table is more compact, and state classes are justified when every state has a lot of distinct behaviour.

## Events in C# and Python

In C# an `event` is an encapsulated multicast delegate: from outside you can only `+=` and `-=`, and only the owner can invoke it. The invocation goes through a **snapshot** of the subscriber list, so a subscriber can unsubscribe during the dispatch without breaking the traversal. In Python with a list this is not so: unsubscribing during the traversal of a live list skips the next one (verified below). The rule: dispatch over a copy of the list.

The source holds strong references to subscribers, so a subscriber that did not unsubscribe from a long-lived source will not be collected by the garbage collector. Python has `weakref` (weak references) for such cases.

## Command with undo and a queue

- **Undo**: a command saves what is needed for rollback (the previous value) instead of trying to compute the inverse action. The history is a stack; for Redo a second stack is added.
- **Queue and log**: a command is data (what to do), so it can be serialized, sent to another node and repeated after a failure.
- **Composite commands (macros)**: a command that holds a list of commands is a [Composite](../04-structural-patterns/overview.en.md).
- **Idempotence**: if a command can be executed twice (a retry after a failure), its action must be idempotent.

## Template Method against Strategy

| | Template Method | Strategy |
|---|---|---|
| Mechanism | inheritance | composition |
| When the variant is chosen | when a subclass is created | at run time |
| How many variable steps | several in one class | one whole algorithm |
| Testing | the whole subclass | the strategy separately |

[Composition is preferable to inheritance](../02-core-principles/overview.en.md): if variability is needed at run time or there are many steps, take Strategy. Template Method is justified when the skeleton is stable and there are few subclasses (in frameworks: a test base class, a handler).

## How to choose

| Situation | Pattern |
|---|---|
| Several ways to do the same thing | Strategy |
| Many react to a change of one | Observer |
| A queue, a log or undo is needed | Command |
| Behaviour depends on the object's life cycle | State |
| A fixed algorithm with configurable steps | Template Method |

## Best practices

- For a one-method strategy use a function or a delegate, not a class.
- Dispatch events over a copy of the subscriber list and document what a subscriber should do on an exception.
- Unsubscribe explicitly (`-=`, `unsubscribe`, `Dispose`) or use weak references.
- A command must be self-contained: store all data for execution and undo.
- Make states immutable objects: then they can be shared ([Flyweight](../04-structural-patterns/overview.en.md)).
- Make the skeleton method in C# non-virtual.

## Common mistakes

- ❌ A subscriber that changes the subscriber list during dispatch → ✅ dispatch over a copy.
- ❌ A subscriber exception that aborts the dispatch for the others → ✅ decide a policy: catch and log or rethrow.
- ❌ A command with shared mutable state that breaks Undo → ✅ store a snapshot of the needed data.
- ❌ States that reach into the context's fields in all directions → ✅ a clear context interface.
- ❌ Template Method where a run-time replacement is needed → ✅ Strategy.

## Related materials

- Before: [basic theory](basics.en.md), [04 · Structural patterns](../04-structural-patterns/advanced.en.md), [02 · Core design principles](../02-core-principles/advanced.en.md)
- Next: [expert theory](expert.en.md)
- Next module: [06 · Behavioural patterns, part 2](../06-behavioral-patterns-2/overview.en.md)
- In C#: [Dependency injection](../../../csharp/modules/13-di-config-logging/advanced.en.md)

## Sources

- [Events — C# programming guide](https://learn.microsoft.com/en-us/dotnet/csharp/programming-guide/events/)
- [weakref — Weak references](https://docs.python.org/3/library/weakref.html)
- [Design Patterns (Wikipedia)](https://en.wikipedia.org/wiki/Design_Patterns)
