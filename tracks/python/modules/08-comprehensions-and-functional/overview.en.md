---
title: "Comprehensions and functional style"
lang: en
track: python
kind: module
doc: overview
slug: 08-comprehensions-and-functional
part: 1
levels: [1, 2, 3, 4]
tags: [comprehensions,functional-programming,lambda,functools,higher-order-functions,memoization]
versions: "Python 3.12+ (examples: 3.15)"
status: draft
updated: 2026-12-04
---

# Comprehensions and functional style

🌐 [Русский](overview.ru.md) · **English**

> Building collections compactly with comprehensions and Python's functional techniques: functions as values, `lambda`, `map`/`filter`, `sorted` with a key, `functools` and `operator`.

## In short

A **comprehension** is an expression that builds a list, a dict or a set from an iterable: `[f(x) for x in xs if cond(x)]`. It replaces a loop with `append` and is usually faster. Functions in Python are ordinary values: they are passed to `sorted(key=...)`, `map`, `max` and to your own higher-order functions. `functools` adds `partial`, `reduce`, caching.

## Key ideas

- `[expression for x in it if condition]` is a list; `{k: v for …}` is a dict; `{x for …}` is a set.
- An `if` filter goes after `for`, a conditional expression — before it.
- Several `for`s in a comprehension run left to right, like nested loops.
- `lambda` is a short anonymous function for `key=` and the like.
- `functools.partial`, `cache`, `reduce`; `operator.itemgetter`/`attrgetter`.
- Readability beats brevity: a complex comprehension is better turned into a loop or a function.

## Minimal example

```python
nums = [3, -1, 4, -1, 5, 9]

squares = [n * n for n in nums]
positive = [n for n in nums if n > 0]               # filter
signs = ["+" if n > 0 else "-" for n in nums]       # transform with a condition

print(squares)
print(positive)
print(signs)
```

```text
[9, 1, 16, 1, 25, 81]
[3, 4, 5, 9]
['+', '-', '+', '-', '+', '+']
```

## When to use and when not

| Situation | Approach |
|---|---|
| Transform and/or filter a collection | a comprehension |
| Only aggregate (`sum`, `max`) | a generator expression without a list |
| Sort or max by a field | `key=lambda …` or `itemgetter` |
| Side effects (printing, writing) | a plain loop, not a comprehension |
| More than two `for`s or complex conditions | a loop or a separate function |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | list, dict and set comprehensions, conditions, lambda, map/filter/sorted with key |
| [2. Advanced theory](advanced.en.md) | nested comprehensions, the walrus operator, functools (reduce, partial, cache), operator, higher-order functions |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn python 08-comprehensions-and-functional level 5` |
| 6. Tests | not created yet — `/learn python 08-comprehensions-and-functional level 6` |

## Related materials

- Before: [07 · Iterators and generators](../07-iterators-and-generators/overview.en.md)
- Next: [09 · Type hints](../09-type-hints/overview.en.md), [10 · Decorators and closures](../10-decorators-and-closures/overview.en.md)
- Analogues: [C#: LINQ](../../../csharp/modules/07-linq/overview.en.md), [C#: delegates and lambdas](../../../csharp/modules/09-delegates-events-lambdas/overview.en.md), [JavaScript: closures and functional style](../../../javascript/modules/10-closures-and-functional/overview.en.md)
