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
updated: 2026-12-24
---

# Performance: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [02 · Types and data structures](../02-types-and-data-structures/basics.en.md), [08 · Comprehensions and the functional style](../08-comprehensions-and-functional/basics.en.md) · **Time:** ~2.5 h

## What this module is about

The shop's revenue report ran instantly on test data but takes minutes on real data. The first urge is to rewrite "slow places" by eye, but intuition about performance often deceives: what is quickly fixed is not what looks bad but what the time goes on. The module teaches two things: measuring (where exactly time and memory are spent) and choosing data structures and techniques that give a manyfold gain for little effort.

By the end of the module the reader can:

- measure code time through `time.perf_counter` and `timeit`;
- find a bottleneck with the `cProfile` profiler;
- choose a data structure by the complexity of operations (list, set, dictionary);
- apply caching and built-in functions without sacrificing readability.

## How to approach optimisation

An analogy: a doctor. They do not treat "by eye" but first make a diagnosis — tests, scans. A program is slow not "everywhere" but in specific places; most often 90 % of the time goes on 10 % of the code. Speeding up the other 90 % of the code will not affect the result.

```mermaid
flowchart LR
    A["Measure: how long it takes now"] --> B["Profile: where time goes"]
    B --> C["Fix the most expensive place"]
    C --> D["Measure again: is it better"]
    D -->|not enough| B
    D -->|enough| E["Stop"]
```

Definitions:

- **Profiling** — measuring time (and calls) by the program's functions.
- **Bottleneck** — the stretch where the main share of time goes.
- **Operation complexity** — how time grows as data grows: `O(1)` — independent of size, `O(n)` — proportional, `O(n²)` — quadratic.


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

## A scenario: a revenue report over 20,000 orders

For each order the price of the product in the catalogue must be found and the sum computed. The first variant looks up the price by walking a catalogue of 500 items:

```python
import cProfile
import io
import pstats
import timeit

orders = [{"id": i, "sku": f"sku-{i % 500}", "qty": i % 7 + 1} for i in range(20_000)]
catalog = [{"sku": f"sku-{i}", "price": float(i % 50 + 1)} for i in range(500)]


def price_of(sku):
    for item in catalog:
        if item["sku"] == sku:
            return item["price"]
    raise KeyError(sku)


def revenue_slow(orders):
    total = 0.0
    for o in orders:
        total += price_of(o["sku"]) * o["qty"]
    return total


def revenue_fast(orders):
    price = {item["sku"]: item["price"] for item in catalog}
    return sum(price[o["sku"]] * o["qty"] for o in orders)


assert revenue_slow(orders) == revenue_fast(orders)
t_slow = min(timeit.repeat(lambda: revenue_slow(orders), number=1, repeat=3))
t_fast = min(timeit.repeat(lambda: revenue_fast(orders), number=1, repeat=3))
print("fast is at least 20x faster:", t_fast * 20 < t_slow)

pr = cProfile.Profile()
pr.enable()
revenue_slow(orders)
pr.disable()
s = io.StringIO()
pstats.Stats(pr, stream=s).sort_stats("cumulative").print_stats(3)
print(s.getvalue())
```

```text
fast is at least 20x faster: True
         20002 function calls in 0.267 seconds

   Ordered by: cumulative time

   ncalls  tottime  percall  cumtime  percall filename:lineno(function)
        1    0.007    0.007    0.267    0.267 a.py:17(revenue_slow)
    20000    0.260    0.000    0.260    0.000 a.py:10(price_of)
```

(The numbers in the profile depend on the machine; paths are shortened.)

### Walkthrough

- `assert` checks that the optimisation **did not change the result**: correctness first, speed second.
- The profile points to `price_of`: of 0.267 s, 0.260 s go on it (about 97 %), although the calling function looks innocent. This is why one profiles rather than guesses: fixing `revenue_slow` is useless.
- The cause is a search in a list: for each of 20,000 orders on average a quarter of the catalogue is scanned, that is on the order of `20,000 × 250` comparisons. Complexity `O(n × m)`.
- The dictionary `price` is built once in `O(m)`, and a lookup by key takes `O(1)`: overall complexity `O(n + m)`. The gain on this data is manyfold (on the author's machine almost a hundred times; the test above checks "at least 20").
- Readability did not suffer: the dictionary version is shorter and clearer.

## Strings: `+=` and `join`

Another classic case is building a large string in a loop:

```python
def concat(n):
    s = ""
    for i in range(n):
        s += str(i)
    return s


def joined(n):
    return "".join(str(i) for i in range(n))


assert concat(1000) == joined(1000)
print(timeit.timeit(lambda: joined(20000), number=20) < timeit.timeit(lambda: concat(20000), number=20) * 3)
```

```text
True
```

Strings are immutable: `s += ...` in the general case creates a new string and copies the old one, so time grows faster than the length. `"".join(parts)` assembles the result in one pass. CPython sometimes optimises `+=` for a single reference, but this cannot be relied on — the rule "collect parts in a list and call `join`" works everywhere. (The test only makes sure that `join` is not slower than `+=` by more than three times — on a particular build the difference may be small.)

## Choosing a data structure by operations

Choosing a data structure is the cheapest and most effective optimisation. It is enough to ask which operation in the program runs most often and pick a structure where that operation is cheap.

A list (`list`) stores elements in order in a contiguous block of memory. Access by index and appending to the end take `O(1)`, but the check `x in lst` and removal from the start require scanning or shifting all elements, that is `O(n)`. A set (`set`) and a dictionary (`dict`) are built on a hash table: the hash of the key is computed and the right cell is found at once, so the membership check and access by key take `O(1)` on average. The price is the lack of positional access in a set and extra memory.

From this come practical rules. If a loop repeatedly checks membership ("is the article in the allowed list"), the list of allowed values is turned into a set once before the loop. If related data must often be fetched by one key (the price by article), a dictionary is built. If a queue with removal from the start is needed, `collections.deque` is taken, where both operations at the ends are `O(1)`. If elements must always stay sorted, the `bisect` module is used or sorting is done once.

The second rule is not to do extra work inside a loop. Everything that does not depend on the loop variable (building a dictionary, compiling a regular expression, reading configuration) is moved outside. This is exactly the change made in the scenario above: the price dictionary is built once rather than recomputed for each order.

The third rule is to prefer built-in tools. The functions `sum`, `min`, `max`, `sorted`, `any`, `all` and string methods are written in C and work faster than an equivalent Python loop, while being shorter and clearer. Generator expressions do not create an intermediate list, so they save memory where the result is consumed once, as in `sum(... for ...)`.

Finally, optimisation has limits. If the bottleneck is waiting for the network or disk, speeding up computation gives nothing: asynchrony and threads help here ([module 14](../14-asyncio/basics.en.md), [module 15](../15-concurrency/basics.en.md)). If the load is computation over large numeric arrays, the gain comes from the NumPy library, which runs loops in compiled code. The profiler suggests which of these cases the program belongs to.

## When to use what

| Situation | Solution | Why |
|---|---|---|
| a frequent check "is the element there" | `set` or `dict` keys | `O(1)` instead of `O(n)` |
| lookup by key | `dict` | direct access |
| building a string in a loop | `"".join` | one pass |
| repeated computation with the same arguments | `functools.lru_cache` | the result is remembered |
| summing, minimum, maximum | `sum`, `min`, `max` | implemented in C |
| computation on numbers and arrays | NumPy | vectorisation in C |
| the code is slow, the cause is unknown | `cProfile` | finds the bottleneck |
| a speed-up of no more than 10 % at the cost of complexity | do not optimise | readability is more expensive |

Comparison with other languages: interpreted Python is hundreds of times slower than C on "hot" loops, but in typical programs the bottleneck is the algorithm and data structure, not the language; profiling in C# ([C#: performance](../../../csharp/modules/19-performance/overview.en.md)) solves the same task by the same method: measure, find, fix.

## Try it yourself

1. Replace `price_of` with a search through `next((i["price"] for i in catalog if i["sku"] == sku), None)` and compare the time with the dictionary. What changes?
2. What will the profile show for `revenue_fast`?
3. How to speed up `revenue_slow` without changing `price_of` but applying `functools.lru_cache`?
4. Why is the minimum of several runs taken for measurements rather than the average?

<details>
<summary>Answers</summary>

1. The time hardly changes: a generator expression also walks the catalogue linearly. The gain comes only from changing the data structure, not the syntax.
2. Time will be spread over other places — building the dictionary and the generator expression; the share of the lookup function disappears. The bottleneck has moved: the check "is it fast enough now" decides whether to go further.
3. Wrap `price_of` in `@functools.lru_cache(maxsize=None)`: for each of the 500 articles the lookup is done once, and the other 19,500 calls return from the cache.
4. Interference (other processes, garbage collection) only increases time; the minimum is closest to the true cost of the code.

</details>

## Common mistakes

- Optimizing without a profile.
- Measuring one run with `time.time()`.
- `x in list` inside a loop — quadratic complexity.
- Building strings with `+=` in a loop instead of `join`.
- Caching a function with side effects or mutable arguments.

## Summary

- Optimisation starts with measuring: `time.perf_counter`, `timeit` (the minimum of series) and `cProfile`.
- The bottleneck is usually in the algorithm and data structure: a list search is replaced with a dictionary or a set.
- A string is built through `"".join`, repeated computations through `lru_cache`, sums and extremes through built-in functions.
- After a change it must be checked that the result is the same, and measured again.
- It is worth optimising while the gain is noticeable; readability is more expensive than a small speed-up.

**Next:** so far programs were scripts and libraries. The [next module](../19-web-fastapi/basics.en.md) shows how to turn them into a web service on FastAPI that accepts requests over the network.

## Related materials

- [Advanced theory](advanced.en.md): memory, sampling, NumPy
- [12 · Testing with pytest](../12-testing-pytest/overview.en.md) — tests first, optimization second

## Sources

- [timeit](https://docs.python.org/3/library/timeit.html)
- [The Python Profilers (cProfile, pstats)](https://docs.python.org/3/library/profile.html)
- [time.perf_counter](https://docs.python.org/3/library/time.html#time.perf_counter)
- [functools.cache](https://docs.python.org/3/library/functools.html#functools.cache)
- [Python Wiki: TimeComplexity](https://wiki.python.org/moin/TimeComplexity)
