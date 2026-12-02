---
title: "Patterns and language idioms: expert"
lang: en
track: software-design
kind: module
doc: expert
slug: 13-patterns-and-language-idioms
part: 3
tags: [design-patterns,idioms,first-class-functions,closure,decorator,iterator,generator,pattern-matching,strategy]
versions: "C# 15 (.NET 11); Python 3.12+ (checked on 3.15)"
status: verified
updated: 2026-12-02
---

# Patterns and language idioms: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced](advanced.en.md) theory.

## Reference

### GoF catalog and idioms

| GoF pattern | C# idiom | Python idiom | When a class is still needed |
|---|---|---|---|
| Strategy | a delegate | a function | several methods in the strategy |
| Command | a delegate, `Action` | a closure | undo and history ([Command](../05-behavioral-patterns-1/overview.en.md)) |
| Decorator | a higher-order function | `@decorator` | a wrapper over an object with an interface |
| Iterator | `yield return` | `yield` | complex traversal state |
| Visitor | `switch` | `match` | an open set of types |
| Observer | `event` | a list of callables | unsubscribing and lifecycle |
| Template Method | a method with a delegate | a function with a function | many steps with shared state |
| Singleton | a DI container | a module | a managed lifecycle |

### What the language does for you

| Capability | C# | Python |
|---|---|---|
| First-class functions | delegates, `Func`, lambdas | functions are objects |
| Generators | `yield return` | `yield` |
| Pattern matching | `switch` expressions, patterns | `match`/`case` |
| Structural typing | interfaces (nominal), none | `Protocol` |
| Decorators | no syntax | `@` |

## Internals

- **A generator is a state machine:** the C# compiler turns a method with `yield return` into an iterator class, Python keeps the function frame between `yield`s (behavior verified: `producing` is printed one element at a time).
- **A lambda as a strategy** is a delegate object (C#) or a function (Python); both are called like an ordinary function (verified).
- **`functools.wraps` copies metadata** (`__name__`, `__doc__`) from the original function to the wrapper (verified: `square.__name__ == "square"`).
- **`match` tries patterns top to bottom** and takes the first that fits; the order of patterns matters.
- **A lambda captures a variable, not a value:** the closure sees the last value of the loop variable.

## Gotchas

### 1. A closure in a loop

```python
fs = [lambda: i for i in range(3)]
print([f() for f in fs])
```

Result: `[2, 2, 2]`, not `[0, 1, 2]`: all lambdas captured one variable `i`. The fix is a default parameter `lambda i=i: i`. In C# `foreach` creates a new variable per iteration, and `for` creates one.

### 2. A generator is single-use

Iterating an exhausted generator again yields nothing. If you need a second pass, create the generator again or materialize the result into a list.

### 3. A forgotten `functools.wraps`

Without it the decorated function loses its name (`wrapper`) and docs; this breaks debugging and name-based tools.

### 4. Pattern order in `match`

A catch-all pattern `case _:` at the start overshadows the rest. Put specific patterns above general ones.

### 5. A function instead of a class is not always simpler

A strategy with settings, state and several methods as a set of closures reads worse than a class.

## Trade-offs and alternatives

- **A function against a class:** a function is shorter, a class expresses state and an interface better.
- **Matching against Visitor:** matching is simpler for a closed set, Visitor and polymorphism — for an extensible one.
- **An idiom against recognizability:** idiomatic code is shorter, but a pattern name eases communication.
- **A module as a Singleton against DI:** a module is simpler but global and harder to test ([14](../14-designing-for-testability/overview.en.md)).

## Interview questions

<details><summary>1. Why do many GoF patterns "disappear" in modern languages?</summary>

Their solutions are built into the language: first-class functions, generators, pattern matching. The idea of the pattern remains.

→ [Basics](basics.en.md#a-pattern-and-its-form)

</details>

<details><summary>2. How do you implement Strategy without classes?</summary>

Pass a function or a delegate; a set of strategies is a dictionary of name → function.

→ [Basics](basics.en.md#strategy-as-a-function)

</details>

<details><summary>3. What is a decorator in Python?</summary>

A higher-order function that takes a function and returns a wrapper; the `@` syntax.

→ [Basics](basics.en.md#decorator-as-a-higher-order-function)

</details>

<details><summary>4. What is `functools.wraps` for?</summary>

It copies the name and docs of the original function onto the wrapper.

→ [Basics](basics.en.md#decorator-as-a-higher-order-function)

</details>

<details><summary>5. What does it mean that a generator is lazy?</summary>

The body does not run on creation and advances one element at a time on demand.

→ [Basics](basics.en.md#iterator-as-a-generator)

</details>

<details><summary>6. How does pattern matching replace Visitor?</summary>

It handles the types of a closed set in one `switch`/`match`, without `Accept`.

→ [Advanced theory](advanced.en.md#visitor-and-pattern-matching)

</details>

<details><summary>7. What is the expression problem?</summary>

It is hard to extend both types and operations easily: matching eases adding operations, polymorphism eases adding types.

→ [Advanced theory](advanced.en.md#visitor-and-pattern-matching)

</details>

<details><summary>8. Gotcha: what does `[f() for f in [lambda: i for i in range(3)]]` print?</summary>

`[2, 2, 2]`: lambdas capture a variable, not a value.

→ [Expert theory](expert.en.md#gotchas)

</details>

<details><summary>9. Gotcha: what happens when a generator is iterated again?</summary>

Nothing: it is exhausted. Create a new one or materialize into a list.

→ [Expert theory](expert.en.md#gotchas)

</details>

<details><summary>10. When is a class better than a function?</summary>

When there is state, several operations, invariants or a lifecycle.

→ [Advanced theory](advanced.en.md#when-a-class-is-better-than-a-function)

</details>

<details><summary>11. Why is a module in Python called a Singleton?</summary>

Its code runs once on first import, and everyone gets one object.

→ [Advanced theory](advanced.en.md#the-pattern-to-construct-mapping)

</details>

<details><summary>12. Why know a pattern if the language replaced it?</summary>

For a shared vocabulary in the team, reading other people's code and choosing a form for the task.

→ [Basics](basics.en.md#a-pattern-and-its-form)

</details>

## Cheat sheet

| Pattern | Idiom |
|---|---|
| Strategy, Command | a function, a closure |
| Decorator | `@`, a higher-order function |
| Iterator | `yield` |
| Visitor | `match`/`switch` |
| Singleton | a module, DI |

## Related materials

- Before: [basic](basics.en.md) and [advanced theory](advanced.en.md)
- Next module: [14 · Designing for testability](../14-designing-for-testability/overview.en.md)

## Sources

- [Lambda expressions — C# reference](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/operators/lambda-expressions)
- [Pattern matching — C# reference](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/operators/patterns)
- [functools — Python docs](https://docs.python.org/3/library/functools.html)
