---
title: "Iterators and generators"
lang: en
track: python
kind: module
doc: overview
slug: 07-iterators-and-generators
part: 1
levels: [1, 2, 3, 4]
tags: [iterators,generators,yield,lazy-evaluation,itertools,generator-expressions]
versions: "Python 3.12+ (examples: 3.15)"
status: draft
updated: 2026-12-04
---

# Iterators and generators

🌐 [Русский](overview.ru.md) · **English**

> How Python traverses sequences: the iterator protocol, generators with `yield`, lazy evaluation and data-processing pipelines, the `itertools` module.

## In short

`for` works with any **iterable**: it calls `iter()` and gets an **iterator**, from which it takes values with `next()` until `StopIteration`. A **generator** is a function with `yield` that hands out values one at a time and pauses between them. This gives **laziness**: data is processed as a stream without loading it into memory as a whole.

## Key ideas

- An iterable is traversed many times, an iterator — once.
- A generator function returns a generator; the body runs as `next()` is called.
- A generator expression `(x for x in …)` is the lazy counterpart of a list comprehension.
- Generators chain into pipelines: read → parse → filter → aggregate.
- `yield from` delegates to a nested iterator; `itertools` provides ready-made building blocks.
- `finally` in a generator runs on exhaustion, `close()` or garbage collection.

## Minimal example

```python
def countdown(n: int):
    print("  start")
    while n > 0:
        yield n                 # pause here and hand out a value
        n -= 1
    print("  end")


gen = countdown(3)
print(type(gen).__name__)       # nothing has run yet
print(next(gen))
print(list(gen))
```

```text
generator
  start
3
  end
[2, 1]
```

## When to use and when not

| Situation | Approach |
|---|---|
| A big file, a stream, an endless sequence | a generator |
| Go over the data once and compute something | a generator expression in `sum`/`any`/`max` |
| Need `len`, indexing, repeated traversal | a list |
| Traversing your own data structure | `__iter__` with `yield` |
| Combinations, windows, grouping | `itertools` |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | iterables and iterators, iter/next, generator functions, yield, generator expressions, laziness |
| [2. Advanced theory](advanced.en.md) | the iterator protocol in your classes, yield from, pipelines, itertools, send/close, generators and cleanup |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn python 07-iterators-and-generators level 5` |
| 6. Tests | not created yet — `/learn python 07-iterators-and-generators level 6` |

## Related materials

- Before: [06 · Exceptions and context managers](../06-exceptions-and-context-managers/overview.en.md)
- Next: [08 · Comprehensions and functional style](../08-comprehensions-and-functional/overview.en.md)
- Analogues: [C#: LINQ](../../../csharp/modules/07-linq/overview.en.md), [JavaScript: iterators and generators](../../../javascript/modules/11-iterators-and-generators/overview.en.md)
- [Go generics and iterators](../../../golang/modules/08-generics-and-iterators/overview.en.md)
- [Rust closures and iterators](../../../rust/modules/10-closures-and-iterators/overview.en.md)
