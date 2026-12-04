---
title: "Performance: basics"
lang: en
track: python
kind: module
doc: basics
slug: 18-performance
part: 3
tags: [performance,profiling,benchmarking,tracemalloc,numpy,jit]
versions: "Python 3.15 (sampling profiler, JIT); most of it 3.11+"
status: draft
updated: 2026-12-04
---

# Performance: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on [02 · Types and data structures](../02-types-and-data-structures/basics.en.md). The examples were run on Python 3.15.2. Timings depend on the machine, so the examples print comparisons rather than numbers; the profiles are real, but their numbers vary from run to run.

## Measure first

```python
import time

start = time.perf_counter()                  # monotonic, high resolution
total = sum(i * i for i in range(1_000_000))
elapsed = time.perf_counter() - start
print(total, "took under a second:", elapsed < 1)
```

```text
333332833333500000 took under a second: True
```

`time.perf_counter()` is a monotonic high-resolution clock for measurements. `time.time()` is not suitable for this: the system clock can shift.

## timeit

```python
import timeit

data = list(range(10_000))
as_set = set(data)
t_list = min(timeit.repeat("9_999 in data", globals=globals(), number=1_000, repeat=5))
t_set = min(timeit.repeat("9_999 in as_set", globals=globals(), number=1_000, repeat=5))
print("set lookup faster than list:", t_set * 50 < t_list)
```

```text
set lookup faster than list: True
```

`timeit` runs the code many times, disables the garbage collector during the measurement, and `repeat` repeats the series; you take the **minimum** — it is the least distorted by noise. From the command line:

```console
$ python -m timeit "sum(range(1000))"
100000 loops, best of 5: 3.36 usec per loop
```

## cProfile

A profiler shows which functions were called how many times and how long they took.

`report.py`:

```python
def parse(line: str) -> list[int]:
    return [int(x) for x in line.split(",")]


def is_valid(row: list[int], seen: list[tuple]) -> bool:
    return tuple(row) not in seen              # O(n) on a list


def build(lines: list[str]) -> int:
    seen: list[tuple] = []
    for line in lines:
        row = parse(line)
        if is_valid(row, seen):
            seen.append(tuple(row))
    return len(seen)


LINES = [f"{i % 700},{i % 3},{i % 5}" for i in range(4_000)]
```

```python
import cProfile
import pstats

from report import LINES, build

with cProfile.Profile() as pr:
    build(LINES)
stats = pstats.Stats(pr).sort_stats("cumulative")
stats.print_stats(5)
```

```text
         14104 function calls in 0.046 seconds
…
   ncalls  tottime  percall  cumtime  percall filename:lineno(function)
        1    0.002    0.002    0.046    0.046 report.py:9(build)
     4000    0.042    0.000    0.042    0.000 report.py:5(is_valid)
     4000    0.002    0.000    0.003    0.000 report.py:1(parse)
     4000    0.001    0.000    0.001    0.000 {method 'split' of 'str' objects}
     2100    0.000    0.000    0.000    0.000 {method 'append' of 'list' objects}
```

| Column | Meaning |
|---|---|
| `ncalls` | the number of calls |
| `tottime` | time in the function itself without nested calls |
| `cumtime` | time including nested calls |
| `percall` | the average per call |

Almost all the time goes to `is_valid` — an `in` check against a list. The fix is a different data structure:

```python
import timeit

from report import LINES, parse


def build_fast(lines: list[str]) -> int:
    seen: set[tuple] = set()                    # O(1) membership
    for line in lines:
        seen.add(tuple(parse(line)))
    return len(seen)


from report import build

assert build(LINES) == build_fast(LINES)
slow = min(timeit.repeat(lambda: build(LINES), number=3, repeat=3))
fast = min(timeit.repeat(lambda: build_fast(LINES), number=3, repeat=3))
print("same result:", build(LINES), "| at least 5x faster:", fast * 5 < slow)
```

```text
same result: 2100 | at least 5x faster: True
```

```console
$ python -m cProfile -s cumulative report_main.py   # the whole script
$ python -m cProfile -o out.prof report_main.py     # save for pstats / snakeviz
```

## Data structures

```python
import timeit
from collections import deque

items = list(range(50_000))
dq = deque(items)
t_list = timeit.timeit("items.insert(0, 1); items.pop(0)", globals=globals(), number=2_000)
t_deque = timeit.timeit("dq.appendleft(1); dq.popleft()", globals=globals(), number=2_000)
print("deque faster at the left end:", t_deque * 10 < t_list)
```

```text
deque faster at the left end: True
```

| Operation | `list` | `deque` | `set`/`dict` |
|---|---|---|---|
| `x in c` | O(n) | O(n) | O(1) |
| append at the end | O(1) | O(1) | O(1) |
| add/remove at the start | O(n) | O(1) | — |
| index access | O(1) | O(n) | — |
| sorting | O(n log n) | — | — |

Choosing the data structure is usually the main performance lever.

## Built-in functions

```python
import timeit

words = [f"w{i}" for i in range(10_000)]


def concat() -> str:
    s = ""
    for w in words:
        s += w + ","
    return s


def loop_sum() -> int:
    total = 0
    for i in range(10_000):
        total += i
    return total


join = min(timeit.repeat(lambda: ",".join(words) + ",", number=200, repeat=5))
plus = min(timeit.repeat(concat, number=200, repeat=5))
builtin = min(timeit.repeat(lambda: sum(range(10_000)), number=200, repeat=5))
manual = min(timeit.repeat(loop_sum, number=200, repeat=5))
print("join faster than +=:", join < plus)
print("sum() faster than a loop:", builtin < manual)
```

```text
join faster than +=: True
sum() faster than a loop: True
```

`sum`, `min`, `max`, `sorted`, `any`, `map`, `str.join` and the methods of built-in types run in C. A Python loop does the same, but with the interpreter at every step.

## Caching

```python
from functools import cache


calls = 0


@cache
def fib(n: int) -> int:
    global calls
    calls += 1
    return n if n < 2 else fib(n - 1) + fib(n - 2)


print(fib(90), "calls:", calls, fib.cache_info())
```

```text
2880067194370816120 calls: 91 CacheInfo(hits=88, misses=91, maxsize=None, currsize=91)
```

`functools.cache` (unbounded) and `lru_cache(maxsize=…)` remember the results of pure functions. The arguments must be hashable.

## Common mistakes

- Optimizing without a profile.
- Measuring one run with `time.time()`.
- `x in list` inside a loop — quadratic complexity.
- Building strings with `+=` in a loop instead of `join`.
- Caching a function with side effects or mutable arguments.

## Related materials

- [Advanced theory](advanced.en.md): memory, sampling, NumPy
- [12 · Testing with pytest](../12-testing-pytest/overview.en.md) — tests first, optimization second

## Sources

- [timeit](https://docs.python.org/3/library/timeit.html)
- [The Python Profilers (cProfile, pstats)](https://docs.python.org/3/library/profile.html)
- [time.perf_counter](https://docs.python.org/3/library/time.html#time.perf_counter)
- [functools.cache](https://docs.python.org/3/library/functools.html#functools.cache)
- [Python Wiki: TimeComplexity](https://wiki.python.org/moin/TimeComplexity)
