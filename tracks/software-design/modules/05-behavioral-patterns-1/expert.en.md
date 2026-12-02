---
title: "Behavioural patterns, part 1: expert"
lang: en
track: software-design
kind: module
doc: expert
slug: 05-behavioral-patterns-1
part: 1
tags: [gof,behavioral-patterns,strategy,observer,command,state,template-method]
versions: "C# 15 (.NET 11); Python 3.12+ (checked on 3.15)"
status: verified
updated: 2026-12-02
---

# Behavioural patterns, part 1: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced](advanced.en.md) theory. Of the 11 behavioural GoF patterns five are here; the other six are in [module 06](../06-behavioral-patterns-2/overview.en.md).

## Reference

### Patterns of the group

| Pattern | Purpose | Participants | When |
|---|---|---|---|
| **Strategy** | interchangeable algorithms | `Context`, `Strategy` | swapping an algorithm |
| **Observer** | broadcasting changes to subscribers | `Subject`, `Observer` | one source, many receivers |
| **Command** | a request as an object | `Command`, `Invoker`, `Receiver` | queue, log, undo |
| **State** | behaviour depends on a state | `Context`, `State` | life cycle, state machines |
| **Template Method** | a skeleton in the base, steps in subclasses | an abstract class, subclasses | a fixed order of steps |

### Similarities and differences

| Pair | What they share | What differs |
|---|---|---|
| Strategy and State | the context delegates to an object | the client chooses a strategy, a state changes by itself |
| Strategy and Template Method | both vary an algorithm | composition against inheritance |
| Command and Strategy | both are an action object | a command is a concrete request with data and undo, a strategy is a method |
| Observer and Command | both decouple a sender from a receiver | an observer is a broadcast, a command has one addressee |

### Idioms: C# and Python

| Pattern | C# | Python |
|---|---|---|
| Strategy | an interface, `Func<...>`, `IComparer<T>` | a function, `key=` of `sorted` |
| Observer | `event`, `IObservable<T>` | a list of callbacks, library signals |
| Command | the `ICommand` interface, delegates in a queue | a class with `execute/undo`, `functools.partial` |
| State | state classes, a `switch` expression | classes or an `enum` and a table |
| Template Method | an abstract class, a non-virtual skeleton method | `ABC` and `@abstractmethod` |

## Internals

- **`event` in C# is a delegate with restricted access.** A multicast delegate is immutable: `+=` creates a new delegate, so the invocation goes over a snapshot (verified: the self-unsubscription did not skip `B`).
- **In Python dispatch over a live list is sensitive to removal** (verified: the self-unsubscription of `A` skipped `B`).
- **A command is a closure plus data.** Any deferred function (`partial`, a lambda with captured data) is a command without `Undo`.
- **State is a special case of Strategy** with transitions: a state itself returns the next state (verified: `Order.Pay` replaces the state object).
- **Template Method is an inversion of control:** the base class calls the subclass code, not the other way round (the "Hollywood principle").

## Gotchas

### 1. Self-unsubscription during dispatch

Subscriber `A` unsubscribes itself when called. In C# the others got the event, in Python traversing a live list lost `B`:
```csharp
public class Subject
{
    public event Action? Fired;
    public void Fire() => Fired?.Invoke();
}

public static class Demo
{
    public static void Run()
    {
        var subject = new Subject();
        Action? once = null;
        once = () => { Console.WriteLine("A (unsubscribes itself)"); subject.Fired -= once; };
        subject.Fired += once;
        subject.Fired += () => Console.WriteLine("B");
        subject.Fired += () => Console.WriteLine("C");

        subject.Fire();
        Console.WriteLine("--");
        subject.Fire();
    }
}
```

```python
class Subject:
    def __init__(self) -> None:
        self.subscribers = []

    def fire(self) -> None:
        for callback in self.subscribers:         # iterating the live list
            callback()

    def fire_safe(self) -> None:
        for callback in list(self.subscribers):   # iterating a snapshot
            callback()


def make(subject: Subject):
    def once() -> None:
        print("A (unsubscribes itself)")
        subject.subscribers.remove(once)
    return once


for method in ("fire", "fire_safe"):
    subject = Subject()
    subject.subscribers += [make(subject), lambda: print("B"), lambda: print("C")]
    print(f"{method}:")
    getattr(subject, method)()
```

```text
A (unsubscribes itself)
B
C
--
B
C
```

Python output:

```text
fire:
A (unsubscribes itself)
C
fire_safe:
A (unsubscribes itself)
B
C
```

Dispatch over the live list (`fire`) skipped `B`: after `A` was removed the elements shifted while the iterator moved on to the next index. A copy of the list (`fire_safe`) solves the problem.

### 2. A forgotten subscription

An event keeps a reference to the subscriber, so a short-lived object subscribed to a long-lived source will not be released until it unsubscribes. This is the most common memory leak when using Observer.

### 3. A subscriber exception interrupts the dispatch

If a subscriber throws, the others will not get the event (in C# when a multicast delegate is invoked, the exception aborts the chain). Decide the policy in advance: catch and log for each, or collect the exceptions.

### 4. Undo through an "inverse action"

A "delete a character" command cannot undo itself without knowing the deleted character. A command must save what is needed for rollback.

## Trade-offs and alternatives

- **Strategy against `if`/`switch`:** with two stable variants an `if` is simpler; a strategy is justified when variants grow or are swapped by a test.
- **Observer against a direct call:** decoupling costs a non-obvious flow of control: harder to read and debug.
- **Command against a plain function:** if undo, a queue and a log are not needed, a function is enough.
- **State against an `enum` and a table:** state classes help when behaviour differs, tables when transitions differ.
- **Template Method against Strategy:** composition is more flexible, inheritance is simpler for two or three subclasses.

## Interview questions

<details><summary>1. What does the Strategy pattern do?</summary>

It moves interchangeable algorithms into separate objects with a shared interface, and the context receives the needed one from outside.

→ [Basics](basics.en.md#strategy--interchangeable-algorithms)

</details>

<details><summary>2. How does State differ from Strategy?</summary>

The structure is similar. A strategy is chosen by the client and rarely changes; a state changes during the object's life, and transitions between states are part of the model.

→ [Advanced theory](advanced.en.md#strategy-and-state-look-alike-but-differ)

</details>

<details><summary>3. How is Observer implemented in C#?</summary>

Through `event` — an encapsulated multicast delegate: from outside `+=` and `-=` are available, only the owner can invoke the event.

→ [Advanced theory](advanced.en.md#events-in-c-and-python)

</details>

<details><summary>4. Gotcha: what happens if a subscriber unsubscribes during dispatch in Python?</summary>

When traversing a live list the next subscriber is skipped (the index shifts). Dispatch over a copy of the list.

→ [Expert theory](expert.en.md#gotchas)

</details>

<details><summary>5. Why is a forgotten subscription a memory leak?</summary>

The source holds a strong reference to the subscriber, which stays reachable until it unsubscribes.

→ [Advanced theory](advanced.en.md#events-in-c-and-python)

</details>

<details><summary>6. What is the Command pattern for?</summary>

It turns a request into an object: it can be queued, logged, deferred, serialized and undone.

→ [Basics](basics.en.md#command--an-action-as-an-object)

</details>

<details><summary>7. How do you implement undo?</summary>

Commands save data for rollback (the previous value) and are pushed onto a stack; Undo takes the last one and calls its `Undo`. For Redo — a second stack.

→ [Advanced theory](advanced.en.md#command-with-undo-and-a-queue)

</details>

<details><summary>8. Gotcha: why is a Command "inverse action" unreliable?</summary>

Not every action is unambiguously reversible without knowing the previous state (a deleted character). Saving a snapshot is more reliable.

→ [Expert theory](expert.en.md#gotchas)

</details>

<details><summary>9. What is Template Method and the "Hollywood principle"?</summary>

The base class sets the order of steps and calls the subclass code ("don't call us, we'll call you").

→ [Basics](basics.en.md#template-method--the-skeleton-of-an-algorithm)

</details>

<details><summary>10. Template Method or Strategy?</summary>

Template Method is inheritance, chosen when a subclass is created; Strategy is composition, chosen at run time. If variability is needed on the fly, take Strategy.

→ [Advanced theory](advanced.en.md#template-method-against-strategy)

</details>

<details><summary>11. When is an `enum` and a table better than State?</summary>

When states differ mostly by allowed transitions while their behaviour is the same.

→ [Advanced theory](advanced.en.md#strategy-and-state-look-alike-but-differ)

</details>

<details><summary>12. Gotcha: why is the skeleton method of Template Method non-virtual in C#?</summary>

So that a subclass cannot break the order of steps: only the steps and hooks are overridden.

→ [Basics](basics.en.md#template-method--the-skeleton-of-an-algorithm)

</details>

## Cheat sheet

| Pattern | In one phrase |
|---|---|
| Strategy | an algorithm is a dependency |
| Observer | the source does not know its subscribers |
| Command | an action as an object: queue, log, undo |
| State | behaviour lives in state classes |
| Template Method | a skeleton in the base, steps in subclasses |

## Related materials

- Before: [basic](basics.en.md) and [advanced theory](advanced.en.md)
- Next module: [06 · Behavioural GoF patterns, part 2](../06-behavioral-patterns-2/overview.en.md)
- Earlier in the track: [04 · Structural patterns](../04-structural-patterns/expert.en.md)

## Sources

- [Design Patterns (Wikipedia)](https://en.wikipedia.org/wiki/Design_Patterns)
- [Events — C# programming guide](https://learn.microsoft.com/en-us/dotnet/csharp/programming-guide/events/)
- [weakref — Weak references](https://docs.python.org/3/library/weakref.html)
