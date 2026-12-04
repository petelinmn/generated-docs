---
title: "Iterators and generators: basics"
lang: en
track: python
kind: module
doc: basics
slug: 07-iterators-and-generators
part: 1
tags: [iterators,generators,yield,lazy-evaluation,itertools,generator-expressions]
versions: "Python 3.12+ (examples: 3.15)"
status: draft
updated: 2026-12-04
---

# Iterators and generators: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on [03 · Control flow and functions](../03-control-flow-and-functions/overview.en.md) and [06 · Exceptions](../06-exceptions-and-context-managers/basics.en.md). The examples were run on Python 3.15.2.

## How for works

```python
nums = [10, 20, 30]
it = iter(nums)                 # what "for" does under the hood
print(next(it), next(it), next(it))
try:
    next(it)
except StopIteration:
    print("exhausted")

for ch in "hi":                 # strings, dicts, files, ranges are iterable too
    print(ch, end=" ")
print()
```

```text
10 20 30
exhausted
h i 
```

`for x in obj` means `it = iter(obj)`, then `next(it)` in a loop until `StopIteration` occurs. That is why `for` works with lists, strings, dicts, files, `range` and any of your own objects that support the protocol.

## An iterable and an iterator

```python
nums = [1, 2, 3]
it = iter(nums)
print(iter(nums) is iter(nums))   # a list makes a new iterator every time
print(iter(it) is it)             # an iterator returns itself
print(list(it), list(it))         # an iterator is used up once
print(list(nums), list(nums))     # a list can be iterated again
```

```text
False
True
[1, 2, 3] []
[1, 2, 3] [1, 2, 3]
```

| | Iterable | Iterator |
|---|---|---|
| Method | `__iter__` | `__iter__` (returns itself) and `__next__` |
| Examples | `list`, `str`, `dict`, `range`, a file* | the result of `iter()`, a generator, `zip`, `map`, `enumerate` |
| Repeated traversal | yes | no — it gets exhausted |

\* A file is itself an iterator over lines.

## Generator functions

A function with `yield` is a generator function: calling it returns a generator, and the body runs in steps.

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

`start` is printed only on the first `next()`, `end` — when the generator is exhausted. Between `yield`s the function "sleeps", keeping its local variables.

## Generator expressions

```python
import sys

squares_list = [x * x for x in range(1_000_000)]
squares_gen = (x * x for x in range(1_000_000))
print(sys.getsizeof(squares_list) > 1_000_000, sys.getsizeof(squares_gen) < 1_000)
print(sum(x * x for x in range(1_000_000)))   # parentheses of the call are enough
```

```text
True True
333332833333500000
```

Round brackets instead of square ones give a lazy generator: it takes little memory however many elements it produces. If a generator expression is the only argument of a function, a second pair of brackets is not needed.

## Laziness

```python
def read_lines():
    for i in range(1, 1_000_000_000):          # "endless" source
        yield f"line {i}"


def first_matching(lines, word):
    for line in lines:
        if word in line:
            return line


print(first_matching(read_lines(), "7"))       # stops early: only 7 lines produced
```

```text
line 7
```

A generator does not compute values in advance: a source of a billion lines produced only seven — exactly as many as were needed.

## Files line by line

```python
from pathlib import Path

Path("log.txt").write_text("INFO start\nERROR disk\nINFO ok\nERROR net\n", encoding="utf-8")

with open("log.txt", encoding="utf-8") as f:   # a file is an iterator over lines
    errors = [line.strip() for line in f if line.startswith("ERROR")]
print(errors)
```

```text
['ERROR disk', 'ERROR net']
```

Iterating over a file reads it line by line without loading it whole — this is how logs of any size are processed.

## Built-in functions for iteration

```python
names = ["ann", "bob", "eve"]
ages = [31, 25, 40]

for i, name in enumerate(names, start=1):
    print(i, name)
print(list(zip(names, ages)))
print(dict(zip(names, ages)))
print(list(reversed(names)), sorted(ages, reverse=True))
print(any(a > 35 for a in ages), all(a > 18 for a in ages))
print(min(zip(ages, names)), max(names, key=len))
```

```text
1 ann
2 bob
3 eve
[('ann', 31), ('bob', 25), ('eve', 40)]
{'ann': 31, 'bob': 25, 'eve': 40}
['eve', 'bob', 'ann'] [40, 31, 25]
True True
(25, 'bob') ann
```

| Function | What it does |
|---|---|
| `enumerate(it, start=0)` | (number, element) pairs |
| `zip(a, b, …)` | tuples of corresponding elements |
| `reversed(seq)`, `sorted(it)` | reverse order, a new sorted list |
| `map(f, it)`, `filter(f, it)` | lazy transformation and filtering |
| `sum`, `min`, `max`, `any`, `all` | aggregates; `any`/`all` stop early |
| `iter`, `next(it, default)` | get an iterator, the next element with a default |

## Common mistakes

- Traversing an iterator or a generator a second time and getting nothing.
- Expecting a generator function to run when called.
- `list(...)` of a big generator "just in case" — all the memory savings are lost.
- Using `len()` or indexing on a generator.

## Related materials

- [Advanced theory](advanced.en.md): custom iterators, pipelines, `itertools`
- [C#: LINQ](../../../csharp/modules/07-linq/basics.en.md)

## Sources

- [Python Tutorial: Iterators](https://docs.python.org/3/tutorial/classes.html#iterators)
- [Python Tutorial: Generators](https://docs.python.org/3/tutorial/classes.html#generators)
- [Glossary: iterable, iterator, generator](https://docs.python.org/3/glossary.html#term-iterator)
- [Built-in Functions](https://docs.python.org/3/library/functions.html)
