---
title: "Comprehensions and functional style: advanced"
lang: en
track: python
kind: module
doc: advanced
slug: 08-comprehensions-and-functional
part: 1
tags: [comprehensions,functional-programming,lambda,functools,higher-order-functions,memoization]
versions: "Python 3.12+ (examples: 3.15)"
status: draft
updated: 2026-12-04
---

# Comprehensions and functional style: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basic theory](basics.en.md). The examples were run on Python 3.15.2.

## Nested comprehensions

```python
matrix = [[1, 2, 3], [4, 5, 6]]

flat = [x for row in matrix for x in row]               # for clauses go left to right
transposed = [[row[i] for row in matrix] for i in range(3)]
pairs = [(a, b) for a in "ab" for b in (1, 2) if not (a == "b" and b == 1)]

print(flat)
print(transposed, list(zip(*matrix)))
print(pairs)
```

```text
[1, 2, 3, 4, 5, 6]
[[1, 4], [2, 5], [3, 6]] [(1, 4), (2, 5), (3, 6)]
[('a', 1), ('a', 2), ('b', 2)]
```

Several `for`s read as nested loops from top to bottom: `for row in matrix` is the outer one. A comprehension inside a comprehension (`transposed`) builds nested lists. More than two levels is a reason to write a loop.

## The walrus operator

`:=` (Python 3.8+) assigns and returns a value inside an expression:

```python
import re

lines = ["id=17", "noise", "id=42", "id=x"]

ids = [int(m[1]) for line in lines if (m := re.fullmatch(r"id=(\d+)", line))]
print(ids)

data = [5, 12, 7, 20]
if (n := len(data)) > 3:
    print(f"too many items: {n}")
```

```text
[17, 42]
too many items: 4
```

In a comprehension it lets you compute `re.fullmatch` once for both the filter and the result.

## reduce

```python
from functools import reduce
import operator

nums = [1, 2, 3, 4, 5]
print(reduce(operator.mul, nums))               # ((((1*2)*3)*4)*5)
print(reduce(lambda acc, x: acc + [x * 2], nums, []))
print(sum(nums), max(nums))                     # prefer the specialised built-ins
```

```text
120
[2, 4, 6, 8, 10]
15 5
```

`functools.reduce(f, it, initial)` folds a sequence into one value. For sums, maximums and joining strings there are the built-in `sum`, `max`, `str.join` — they are clearer.

## partial

```python
from functools import partial

def power(base: float, exp: float) -> float:
    return base ** exp

square = partial(power, exp=2)
cube = partial(power, exp=3)
print(square(5), cube(2))

parse_hex = partial(int, base=16)
print(parse_hex("ff"), square.func.__name__, square.keywords)
```

```text
25 8
255 power {'exp': 2}
```

`partial` fixes part of the arguments and returns a new callable — handy for callbacks and `key`.

## cache and lru_cache

```python
from functools import cache, lru_cache

calls = 0

@cache
def fib(n: int) -> int:
    global calls
    calls += 1
    return n if n < 2 else fib(n - 1) + fib(n - 2)

print(fib(80), calls)            # 81 calls instead of billions
print(fib.cache_info())

@lru_cache(maxsize=2)
def square(n: int) -> int:
    return n * n

for n in (1, 2, 1, 3, 1):
    square(n)
print(square.cache_info())
```

```text
23416728348467685 81
CacheInfo(hits=78, misses=81, maxsize=None, currsize=81)
CacheInfo(hits=2, misses=3, maxsize=2, currsize=2)
```

Memoization: the result is remembered by the arguments. `cache` has no size limit, `lru_cache(maxsize=n)` keeps the last `n`. `cache_info()` shows the hits and misses.

## operator

```python
from operator import attrgetter, itemgetter, methodcaller
from dataclasses import dataclass

rows = [{"name": "bob", "age": 25}, {"name": "ann", "age": 31}]
print(sorted(rows, key=itemgetter("age"))[0]["name"])
print(list(map(itemgetter("name", "age"), rows)))

@dataclass
class User:
    name: str
    age: int

users = [User("bob", 25), User("ann", 31)]
print([u.name for u in sorted(users, key=attrgetter("name"))])
print(list(map(methodcaller("upper"), ["a", "b"])))
```

```text
bob
[('bob', 25), ('ann', 31)]
['ann', 'bob']
['A', 'B']
```

| Function | Equivalent |
|---|---|
| `itemgetter("k")` | `lambda x: x["k"]` |
| `itemgetter(0, 2)` | `lambda x: (x[0], x[2])` |
| `attrgetter("a.b")` | `lambda x: x.a.b` |
| `methodcaller("m", 1)` | `lambda x: x.m(1)` |
| `operator.add`, `mul`, `neg`, … | operators as functions |

## Higher-order functions

```python
from typing import Callable

def compose(*funcs: Callable) -> Callable:
    def composed(x):
        for f in reversed(funcs):       # compose(f, g)(x) == f(g(x))
            x = f(x)
        return x
    return composed

slugify = compose("-".join, str.split, str.lower, str.strip)
print(slugify("  Hello Big World "))

def make_multiplier(k: int) -> Callable[[int], int]:
    return lambda x: x * k              # a closure keeps k

triple = make_multiplier(3)
print(triple(7))
```

```text
hello-big-world
21
```

Composition and function factories are built on **closures** — a function remembers the variables of the environment where it was created. In detail — in [10 · Decorators and closures](../10-decorators-and-closures/overview.en.md).

## singledispatch

```python
from functools import singledispatch

@singledispatch
def describe(value) -> str:
    return f"something: {value!r}"

@describe.register
def _(value: int) -> str:
    return f"int {value}"

@describe.register
def _(value: list) -> str:
    return f"list of {len(value)}"

print(describe(5), "|", describe([1, 2]), "|", describe(1.5))
```

```text
int 5 | list of 2 | something: 1.5
```

`functools.singledispatch` picks an implementation by the type of the first argument — a functional alternative to an `isinstance` chain.

## Best practices

- A comprehension is for building a collection; a loop is for side effects.
- No more than two `for`s and one condition; otherwise — a loop or a helper function.
- `key=itemgetter(...)` and `attrgetter(...)` instead of `lambda` for simple access.
- `cache` only for pure functions with hashable arguments.
- Built-in aggregates (`sum`, `any`, `max`) instead of `reduce`.

## Related materials

- [Basic theory](basics.en.md) · [Expert theory](expert.en.md)
- [10 · Decorators and closures](../10-decorators-and-closures/overview.en.md)
- [18 · Performance](../18-performance/overview.en.md)

## Sources

- [functools](https://docs.python.org/3/library/functools.html)
- [operator](https://docs.python.org/3/library/operator.html)
- [Assignment expressions (PEP 572)](https://peps.python.org/pep-0572/)
- [Functional Programming HOWTO](https://docs.python.org/3/howto/functional.html)
