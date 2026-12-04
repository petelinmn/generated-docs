---
title: "Exercises: Iterators and generators"
lang: en
track: python
kind: module
doc: exercises
slug: 07-iterators-and-generators
part: 1
tags: [iterators,generators,yield,lazy-evaluation,itertools,generator-expressions]
versions: "Python 3.12+ (examples: 3.15)"
status: draft
updated: 2026-12-04
---

# Exercises: Iterators and generators

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were run on Python 3.15.

## 1. 🟢 A Fibonacci generator

**Task:** an endless generator `fib()` and printing the first 10 numbers with `itertools.islice`.

**Expected result:** `[0, 1, 1, 2, 3, 5, 8, 13, 21, 34]`.

<details><summary>Hint</summary>

`while True: yield a; a, b = b, a + b`.

</details>

<details><summary>Solution</summary>

```python
import itertools as it


def fib():
    a, b = 0, 1
    while True:
        yield a
        a, b = b, a + b


print(list(it.islice(fib(), 10)))
```

```text
[0, 1, 1, 2, 3, 5, 8, 13, 21, 34]
```

</details>

## 2. 🟡 A sliding window

**Task:** a generator `window(iterable, n)` yields tuples of `n` consecutive elements of any iterable (a generator included) without loading it into memory; compute a moving average over 3.

**Expected result:** `[(1, 2, 3), (2, 3, 4), (3, 4, 5)]` and `[2.0, 3.0, 4.0]`.

<details><summary>Hint</summary>

`collections.deque(maxlen=n)`.

</details>

<details><summary>Solution</summary>

```python
from collections import deque


def window(iterable, n: int):
    buf = deque(maxlen=n)
    for item in iterable:
        buf.append(item)
        if len(buf) == n:
            yield tuple(buf)


print(list(window(range(1, 6), 3)))
print([sum(w) / len(w) for w in window((x for x in range(1, 6)), 3)])
```

```text
[(1, 2, 3), (2, 3, 4), (3, 4, 5)]
[2.0, 3.0, 4.0]
```

</details>

## 3. 🟡 An iterable collection

**Task:** a class `Playlist` with a method `add(title, seconds)`; iteration yields titles, `reversed()` works, and the collection can be traversed twice.

**Expected result:** `['intro', 'song', 'outro']`, `['outro', 'song', 'intro']`, `3`.

<details><summary>Hint</summary>

`__iter__` and `__reversed__` as generators.

</details>

<details><summary>Solution</summary>

```python
class Playlist:
    def __init__(self) -> None:
        self._items: list[tuple[str, int]] = []

    def add(self, title: str, seconds: int) -> None:
        self._items.append((title, seconds))

    def __iter__(self):
        for title, _ in self._items:
            yield title

    def __reversed__(self):
        for title, _ in reversed(self._items):
            yield title


p = Playlist()
for t, s in (("intro", 30), ("song", 200), ("outro", 40)):
    p.add(t, s)
print(list(p))
print(list(reversed(p)))
print(sum(1 for _ in p))
```

```text
['intro', 'song', 'outro']
['outro', 'song', 'intro']
3
```

</details>

## 4. 🔴 A log pipeline

**Task:** a generator pipeline: read lines → parse `LEVEL message` → filter by level → batches of 2 with `itertools.batched`; empty lines are skipped.

**Expected result:** `[('disk full', 'net down'), ('oom',)]`.

<details><summary>Hint</summary>

Each stage takes an iterator and returns a generator.

</details>

<details><summary>Solution</summary>

```python
import itertools as it

LOG = """
INFO started
ERROR disk full

ERROR net down
INFO ok
ERROR oom
"""


def lines(text):
    for line in text.splitlines():
        if line.strip():
            yield line


def parse(lines):
    for line in lines:
        level, message = line.split(" ", 1)
        yield level, message


def at_level(records, level):
    return (msg for lvl, msg in records if lvl == level)


print(list(it.batched(at_level(parse(lines(LOG)), "ERROR"), 2)))
```

```text
[('disk full', 'net down'), ('oom',)]
```

</details>
