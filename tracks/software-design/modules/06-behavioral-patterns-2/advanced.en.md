---
title: "Behavioural patterns, part 2: advanced"
lang: en
track: software-design
kind: module
doc: advanced
slug: 06-behavioral-patterns-2
part: 2
tags: [gof,behavioral-patterns,iterator,chain-of-responsibility,mediator,memento,visitor,interpreter]
versions: "C# 15 (.NET 11); Python 3.12+ (checked on 3.15)"
status: verified
updated: 2026-12-02
---

# Behavioural patterns, part 2: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basic theory](basics.en.md).

## Modifying a collection during traversal

An iterator depends on the structure it walks. If the structure is changed during traversal, languages behave differently — and every behaviour is dangerous in its own way:
```csharp
public static class Demo
{
    public static void Run()
    {
        var items = new List<int> { 1, 2, 3 };
        try
        {
            foreach (var item in items)
                if (item == 1) items.Remove(item);       // modifying the collection while iterating
        }
        catch (InvalidOperationException e) { Console.WriteLine($"List: {e.Message}"); }
    }
}
```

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
List: Collection was modified; enumeration operation may not execute.
```

Python output:

```text
visited 1
visited 3
visited 4
dict: dictionary changed size during iteration
```

In C# `List<T>` checks the "version" of the collection and throws `InvalidOperationException` on the next step. A Python list **silently skips** element `2`: after the removal the elements shifted. A Python dictionary throws `RuntimeError`. The cure is the same everywhere: iterate a copy (`list(items)`, `items.ToList()`) or collect the changes and apply them after the traversal.

## Chain of Responsibility and middleware

A middleware pipeline in web frameworks is a chain of responsibility: each component either handles the request or calls the next one, and may work **before** and **after** it. It generalizes the simple chain from the [basics](basics.en.md), where a link either answers or passes on.

| Variant | Behaviour |
|---|---|
| the first one that answered stops the chain | as in the example: checks, event handlers |
| each link runs and calls the next | middleware: before/after, a wrapper around the call |
| a mandatory last handler | guarantees an answer (in the example — "approved") |

Chain mistakes: a request nobody handled (a default handler is needed) and a hidden dependency on order. A decorator ([04 · Structural patterns](../04-structural-patterns/overview.en.md)) is built similarly but the goal differs: a decorator adds behaviour to an object, a chain chooses a handler.

## Mediator and events

Mediator and [Observer](../05-behavioral-patterns-1/overview.en.md) both decouple participants, but differently:

| | Mediator | Observer |
|---|---|---|
| Direction | participants → mediator → participants | source → subscribers |
| Knowledge | the mediator knows all participants | the source does not know its subscribers |
| Interaction logic | concentrated in the mediator | spread across subscribers |
| Risk | a "god object" | a non-obvious flow of calls |

A mediator is useful for complex UI forms and chats; but if it has accumulated all the business logic, you have just moved the coupling into one place.

## Memento: what and how to store

- **An immutable snapshot**: it cannot be spoiled after the fact.
- **Size**: a full snapshot is expensive for large objects; then a difference (delta) is stored or structures with shared parts are used.
- **Encapsulation**: the original GoF variant hides the contents of a snapshot from everyone except the creator. In C# and Python it is hard to hide completely (`record` is public), so they rely on convention or a nested private type.
- **Memento and Command**: for Undo a Command with the saved old value is often enough; a snapshot is needed when the state is hard to split into separate changes.

## Visitor against `match`

Visitor and a `switch` over types solve the same task from different sides (the [expression problem](https://en.wikipedia.org/wiki/Expression_problem)):

| What we add | Visitor | `switch`/`match` over types |
|---|---|---|
| A new **operation** | a new visitor class, nothing to change | a new function with a `switch`, nothing to change |
| A new **type** | change all visitors (the compiler points them out) | change all `switch`es (the compiler warns about incompleteness if the set is closed) |

If the set of types is closed and stable, `switch` (C#) or `match` (Python) is simpler and shorter. Visitor is needed when there is no pattern matching or the visitor is an extensible point of a library (walking syntax trees).

## Interpreter and parsers

Interpreter describes a tree and its evaluation. Turning text into a tree is the job of a parser. For small languages (discount rules, filters) hand-written recursive parsing is enough; for large ones parser generators are used. In .NET expression trees (`System.Linq.Expressions`) and in Python the `ast` module are ready implementations of the idea.

## How to choose

| Situation | Pattern |
|---|---|
| Your own type with traversal | Iterator (a generator) |
| Several checks or handlers in order | Chain of Responsibility |
| A complex form, many components affect each other | Mediator |
| Rolling back a state | Memento (or Command) |
| Many operations over a stable tree of types | Visitor |
| Your own rules or filters as expressions | Interpreter |

## Best practices

- For traversal use generators and `yield`, not a hand-written iterator class.
- Do not modify a collection during traversal.
- Make chain links independent and add a default handler.
- A mediator routes; business decisions are made by the components.
- Make snapshots immutable.
- Before Visitor ask yourself: what will grow — types or operations?

## Common mistakes

- ❌ An infinite generator without a limit in `list(...)` → ✅ limit it (`itertools.islice`, `Take`).
- ❌ A chain in which a request is lost → ✅ a default handler.
- ❌ A mediator as a "manager of everything" → ✅ split into several mediators.
- ❌ A snapshot of a mutable graph without copying → ✅ a deep copy or immutable data.

## Related materials

- Before: [basic theory](basics.en.md), [05 · Behavioural patterns, part 1](../05-behavioral-patterns-1/advanced.en.md), [04 · Structural patterns](../04-structural-patterns/advanced.en.md)
- Next: [expert theory](expert.en.md)
- In C#: [Dependency injection](../../../csharp/modules/13-di-config-logging/advanced.en.md)

## Sources

- [Iterators — C# programming guide](https://learn.microsoft.com/en-us/dotnet/csharp/iterators)
- [Pattern matching — C# language reference](https://learn.microsoft.com/en-us/dotnet/csharp/fundamentals/functional/pattern-matching)
- [ast — Abstract Syntax Trees](https://docs.python.org/3/library/ast.html)
- [Expression problem (Wikipedia)](https://en.wikipedia.org/wiki/Expression_problem)
