---
title: "Behavioural patterns, part 2: expert"
lang: en
track: software-design
kind: module
doc: expert
slug: 06-behavioral-patterns-2
part: 2
tags: [gof,behavioral-patterns,iterator,chain-of-responsibility,mediator,memento,visitor,interpreter]
versions: "C# 15 (.NET 11); Python 3.12+ (checked on 3.15)"
status: verified
updated: 2026-12-02
---

# Behavioural patterns, part 2: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced](advanced.en.md) theory. These six patterns together with the [five from part 1](../05-behavioral-patterns-1/overview.en.md) complete the 11 behavioural GoF patterns. The catalogue has 23 patterns in total.

## Reference

### Patterns of the group

| Pattern | Purpose | Participants | When |
|---|---|---|---|
| **Iterator** | sequential access to elements | `Iterator`, `Aggregate` | traversing your own structure |
| **Chain of Responsibility** | passing a request along a chain | `Handler`, `ConcreteHandler` | several handlers |
| **Mediator** | centralized interaction | `Mediator`, `Colleague` | "everyone with everyone" links |
| **Memento** | saving and restoring a state | `Originator`, `Memento`, `Caretaker` | rollback, transactions |
| **Visitor** | operations over a structure without changing the types | `Visitor`, `Element` | a stable set of types |
| **Interpreter** | evaluating sentences of a language | `Expression`, `Context` | small grammars |

### Similarities and differences

| Pair | What they share | What differs |
|---|---|---|
| Chain and Decorator | a chain of objects with a shared interface | a chain chooses a handler, a decorator adds behaviour |
| Mediator and Observer | decouple participants | a mediator knows all and holds logic, a source does not know subscribers |
| Memento and Command | both serve Undo | a snapshot is state, a command is an action |
| Visitor and Interpreter | both work with a tree | an interpreter evaluates, a visitor is any operation |
| Iterator and Composite | a Composite is often traversed by an iterator | an iterator is traversal, a composite is structure |

### Idioms: C# and Python

| Pattern | C# | Python |
|---|---|---|
| Iterator | `IEnumerable<T>`, `yield return` | `__iter__`, generators |
| Chain of Responsibility | middleware, a chain of handlers | a list of functions, middleware |
| Mediator | a mediator class, mediator libraries | a mediator object, a message bus |
| Memento | a `record` as a snapshot | a `frozen` `dataclass` |
| Visitor | `Accept`, a `switch` over types | `functools.singledispatch`, `ast.NodeVisitor` |
| Interpreter | `System.Linq.Expressions` trees | the `ast` module, your own node classes |

## Internals

- **`yield return` is turned by the compiler into a state machine**: the iterator keeps the local variables and the number of the resume point.
- **Modification of a collection during traversal is detected differently:** `List<T>` checks a version, a Python dictionary — the size, a Python list — nothing (verified).
- **Double dispatch of Visitor:** the first call (`Accept`) is chosen by the element type, the second (`Visit`) by the element type in overload resolution; in Python `singledispatch` replaces it.
- **`singledispatch` chooses by the type of the first argument at run time** and falls back to the base implementation if the type is absent (verified: `str` gave `TypeError` from the base).
- **Interpreter is a Composite with an `Eval` operation:** tree nodes contain child nodes.

## Gotchas

### 1. Modifying a list during traversal

A Python list silently skips an element, while a dictionary and C# `List<T>` throw (verified in the [advanced theory](advanced.en.md#modifying-a-collection-during-traversal)):
```python
items = [1, 2, 3, 4]
for item in items:
    if item == 1:
        items.remove(item)                       # a list silently skips an element
    print("visited", item)

scores = {"a": 1, "b": 2}
try:
    for key in scores:
        scores["c"] = 3                          # a dict raises
except RuntimeError as e:
    print(f"dict: {e}")
```

```text
visited 1
visited 3
visited 4
dict: dictionary changed size during iteration
```

Element `2` was not visited and there is no error: exactly such bugs are hard to notice.

### 2. Visitor breaks when a type is added

A new shape type requires a new `Visit` method in every visitor. In C# the compiler flags each one (the interface changed). In Python `singledispatch` will not tell you: until the function is called for the new type there is no error, and then you get a `TypeError` from the base implementation (verified).

### 3. A mediator turns into a "god object"

If all UI logic has moved into the mediator, it knows all components and changes with every edit. Split mediators by area.

### 4. A snapshot shares mutable nested objects

A `record` snapshot with a list field does not protect the content of the list: changing the list changes the "snapshot" too. Copy nested collections or use immutable ones.

### 5. A chain without a default handler

If no link answered, the result is defined by the end of the chain (in the example — "approved"). Decide consciously: allow or reject by default.

## Trade-offs and alternatives

- **Iterator against a generator:** a separate class is needed only for complex state; `yield` is usually enough.
- **Chain against an `if` sequence:** if links grow and are reordered a chain is better; for two checks an `if`.
- **Mediator against events:** a mediator is easier to trace, events are more flexible but more tangled.
- **Memento against Command with Undo:** a snapshot is simpler, a command is cheaper in memory.
- **Visitor against `switch`:** with a closed set of types a `switch` is shorter.
- **Interpreter against a parser library:** a hand-written interpreter for a small grammar, a library for a real language.

## Interview questions

<details><summary>1. What does Iterator do and how is it implemented in C# and Python?</summary>

It gives sequential access to elements without exposing the structure. In C# — `IEnumerable<T>` and `yield return`, in Python — `__iter__` and generators.

→ [Basics](basics.en.md#iterator--traversal-without-knowing-the-structure)

</details>

<details><summary>2. What happens if you modify a `List<T>` during `foreach` in C#?</summary>

`InvalidOperationException` ("Collection was modified") on the next step of the traversal.

→ [Advanced theory](advanced.en.md#modifying-a-collection-during-traversal)

</details>

<details><summary>3. Gotcha: what does Python do when you remove from a list during `for`?</summary>

It silently skips the next element: the elements shift while the iterator moves by index.

→ [Expert theory](expert.en.md#gotchas)

</details>

<details><summary>4. What is Chain of Responsibility?</summary>

A request is passed along a chain of handlers until one handles it. The sender does not know who will.

→ [Basics](basics.en.md#chain-of-responsibility--a-chain-of-handlers)

</details>

<details><summary>5. How are Chain of Responsibility and middleware related?</summary>

Middleware is a variety of the chain: each component handles the request or calls the next one and may work before and after it.

→ [Advanced theory](advanced.en.md#chain-of-responsibility-and-middleware)

</details>

<details><summary>6. How does Mediator differ from Observer?</summary>

A mediator knows all participants and holds the interaction logic; in Observer the source does not know the subscribers.

→ [Advanced theory](advanced.en.md#mediator-and-events)

</details>

<details><summary>7. What is the main risk of Mediator?</summary>

It becomes a "god object" with all the logic.

→ [Expert theory](expert.en.md#gotchas)

</details>

<details><summary>8. How do you implement Memento correctly?</summary>

An immutable state snapshot; a separate object keeps the history. Nested mutable objects are copied.

→ [Advanced theory](advanced.en.md#memento-what-and-how-to-store)

</details>

<details><summary>9. How does Memento differ from Command with Undo?</summary>

A snapshot stores the full state at a moment, a command stores an action and the data for rollback.

→ [Advanced theory](advanced.en.md#memento-what-and-how-to-store)

</details>

<details><summary>10. What is double dispatch in Visitor?</summary>

Choosing a method by the types of two objects: the element calls `visitor.Visit(this)` and the overload for the concrete element type is chosen.

→ [Basics](basics.en.md#visitor--operations-over-a-set-of-types)

</details>

<details><summary>11. When is Visitor a bad choice?</summary>

When element types are added often: all visitors would have to change. If the set is closed, `switch`/`match` is simpler.

→ [Advanced theory](advanced.en.md#visitor-against-match)

</details>

<details><summary>12. Gotcha: does `functools.singledispatch` replace Visitor in Python?</summary>

Yes in most cases: it chooses a function by the type of the first argument. But when a type is added the error shows up only at the call (in the base implementation).

→ [Expert theory](expert.en.md#gotchas)

</details>

<details><summary>13. What does Interpreter describe and what does it not do?</summary>

It represents sentences of a language as a tree of objects and evaluates them. Turning text into a tree is the job of a parser; the pattern does not solve it.

→ [Basics](basics.en.md#interpreter--sentences-of-a-language-as-a-tree)

</details>

## Cheat sheet

| Pattern | In one phrase |
|---|---|
| Iterator | traversal without knowing the structure (`yield`) |
| Chain of Responsibility | a request goes through the links |
| Mediator | communication through a go-between |
| Memento | an immutable snapshot for rollback |
| Visitor | operations outside the types; `match` is an alternative |
| Interpreter | expressions as a tree of objects |

## Related materials

- Before: [basic](basics.en.md) and [advanced theory](advanced.en.md)
- Previous module: [05 · Behavioural patterns, part 1](../05-behavioral-patterns-1/expert.en.md)
- Roadmap: [the "Software design" track](../../overview.en.md)

## Sources

- [Design Patterns (Wikipedia)](https://en.wikipedia.org/wiki/Design_Patterns)
- [Iterators — C# programming guide](https://learn.microsoft.com/en-us/dotnet/csharp/iterators)
- [functools.singledispatch — Python documentation](https://docs.python.org/3/library/functools.html#functools.singledispatch)
- [Mapping and sequence iteration — Python documentation](https://docs.python.org/3/library/stdtypes.html#dict-views)
