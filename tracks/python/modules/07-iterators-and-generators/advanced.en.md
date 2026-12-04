---
title: "Iterators and generators: advanced"
lang: en
track: python
kind: module
doc: advanced
slug: 07-iterators-and-generators
part: 1
tags: [iterators,generators,yield,lazy-evaluation,itertools,generator-expressions]
versions: "Python 3.12+ (examples: 3.15)"
status: draft
updated: 2026-12-04
---

# Iterators and generators: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basic theory](basics.en.md). The examples were run on Python 3.15.2.

## The iterator protocol in your class

The classic way is a separate iterator class with `__next__`:

```python
class Countdown:
    """An iterable: each for-loop gets a fresh iterator."""

    def __init__(self, start: int) -> None:
        self.start = start

    def __iter__(self):
        return CountdownIterator(self.start)


class CountdownIterator:
    def __init__(self, n: int) -> None:
        self.n = n

    def __iter__(self):
        return self

    def __next__(self) -> int:
        if self.n <= 0:
            raise StopIteration
        self.n -= 1
        return self.n + 1


c = Countdown(3)
print(list(c), list(c))
```

```text
[3, 2, 1] [3, 2, 1]
```

The container returns a **new** iterator from `__iter__`, so it can be traversed many times. If `Countdown` itself were an iterator, the second `list(c)` would return nothing.

Shorter — make `__iter__` a generator:

```python
class Tree:
    def __init__(self, value, *children: "Tree") -> None:
        self.value, self.children = value, children

    def __iter__(self):                 # a generator method is the shortest __iter__
        yield self.value
        for child in self.children:
            yield from child            # delegate to the child's iterator


t = Tree(1, Tree(2, Tree(4)), Tree(3))
print(list(t), sum(t))
```

```text
[1, 2, 4, 3] 10
```

## yield from

```python
def inner():
    yield 1
    yield 2
    return "inner done"         # becomes the value of "yield from"


def outer():
    result = yield from inner()
    print("  got:", result)
    yield 3


print(list(outer()))
```

```text
  got: inner done
[1, 2, 3]
```

`yield from it` produces all values of `it`, passes `send()`/`throw()` into the nested generator and returns the value of its `return`. This is the basis of recursive generators (the tree traversal above).

## Generator pipelines

```python
from pathlib import Path

Path("access.log").write_text(
    "GET /home 200 12\nGET /api 500 340\nPOST /api 201 95\nGET /api 200 80\n",
    encoding="utf-8")


def read(path):
    with open(path, encoding="utf-8") as f:
        yield from f


def parse(lines):
    for line in lines:
        method, url, status, ms = line.split()
        yield {"url": url, "status": int(status), "ms": int(ms)}


def only(records, url):
    return (r for r in records if r["url"] == url)


api = only(parse(read("access.log")), "/api")   # nothing is read yet
print(sum(r["ms"] for r in api))                 # one pass, one line in memory at a time
```

```text
515
```

Each stage is a generator that takes the iterator of the previous one. Data flows one record at a time: memory does not depend on the file size, and the stages are easy to rearrange and test separately.

## itertools

```python
import itertools as it

print(list(it.islice(it.count(10, 5), 4)))                  # 10, 15, 20, 25
print(list(it.chain([1, 2], (3,), "ab")))
print(list(it.batched(range(7), 3)))                          # 3.12+
print(list(it.pairwise("abcd")))
print(list(it.accumulate([1, 2, 3, 4])))
print(list(it.takewhile(lambda x: x < 3, [1, 2, 5, 1])))
print(list(it.product("ab", repeat=2)))
print(list(it.combinations("abc", 2)))
print([(k, len(list(g))) for k, g in it.groupby("aaabbc")])
```

```text
[10, 15, 20, 25]
[1, 2, 3, 'a', 'b']
[(0, 1, 2), (3, 4, 5), (6,)]
[('a', 'b'), ('b', 'c'), ('c', 'd')]
[1, 3, 6, 10]
[1, 2]
[('a', 'a'), ('a', 'b'), ('b', 'a'), ('b', 'b')]
[('a', 'b'), ('a', 'c'), ('b', 'c')]
[('a', 3), ('b', 2), ('c', 1)]
```

| Function | Purpose |
|---|---|
| `count`, `cycle`, `repeat` | endless sequences |
| `islice(it, start, stop, step)` | a slice of an iterator |
| `chain(*its)`, `chain.from_iterable` | join iterators |
| `batched(it, n)` | batches of `n` (3.12+) |
| `pairwise(it)` | adjacent pairs (3.10+) |
| `accumulate(it, func)` | running totals |
| `takewhile`, `dropwhile`, `filterfalse`, `compress` | filtering |
| `groupby(it, key)` | groups of **adjacent** elements |
| `product`, `permutations`, `combinations` | combinatorics |
| `tee(it, n)` | several independent copies of an iterator |
| `zip_longest` | `zip` up to the longest |

```python
import itertools as it

source = iter(range(5))
a, b = it.tee(source, 2)        # two independent iterators over one source
print(list(a), list(b))
```

```text
[0, 1, 2, 3, 4] [0, 1, 2, 3, 4]
```

`tee` buffers the elements that one copy has already read and another has not. Do not use the source iterator after `tee`.

## send and close

A generator is not only a source: values can be passed into it with `send()`.

```python
def running_average():
    total = count = 0
    average = None
    while True:
        value = yield average   # receives what send() passes
        total += value
        count += 1
        average = total / count


avg = running_average()
next(avg)                       # "prime" the generator: run to the first yield
for v in (10, 20, 60):
    print(avg.send(v))
avg.close()
```

```text
10.0
15.0
30.0
```

`yield` is an expression: its value is what came through `send`. The first call is `next(gen)` (or `send(None)`) to reach the first `yield`.

`close()` raises `GeneratorExit` at the pause point, and `finally` and `with` inside the generator run:

```python
def numbers():
    try:
        for i in range(10):
            yield i
    finally:
        print("  cleanup")      # runs on close() or garbage collection


gen = numbers()
print(next(gen), next(gen))
gen.close()                     # raises GeneratorExit at the paused yield
print("closed")
```

```text
0 1
  cleanup
closed
```

For generators that hold resources, use `contextlib.closing(gen)` or full exhaustion — otherwise cleanup happens only on garbage collection.

## Best practices

- Return generators from functions when there is a lot of data or it is a stream.
- Build processing as a pipeline of small generators.
- Make containers iterable through `__iter__` with `yield`.
- Use `itertools` instead of manual loops with indexes.
- Resources inside a generator go in `with`, and the generator itself is exhausted or closed.

## Related materials

- [Basic theory](basics.en.md) · [Expert theory](expert.en.md)
- [08 · Comprehensions and functional style](../08-comprehensions-and-functional/overview.en.md)
- [14 · Asyncio](../14-asyncio/overview.en.md) — asynchronous generators

## Sources

- [itertools](https://docs.python.org/3/library/itertools.html)
- [Yield expressions](https://docs.python.org/3/reference/expressions.html#yield-expressions)
- [PEP 380: Syntax for Delegating to a Subgenerator](https://peps.python.org/pep-0380/)
- [PEP 342: Coroutines via Enhanced Generators](https://peps.python.org/pep-0342/)
- [Functional Programming HOWTO: Generators](https://docs.python.org/3/howto/functional.html#generators)
