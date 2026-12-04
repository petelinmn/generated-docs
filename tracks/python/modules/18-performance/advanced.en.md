---
title: "Performance: advanced"
lang: en
track: python
kind: module
doc: advanced
slug: 18-performance
part: 3
tags: [performance,profiling,benchmarking,tracemalloc,numpy,jit]
versions: "Python 3.15 (sampling profiler, JIT); most of it 3.11+"
status: draft
updated: 2026-12-04
---

# Performance: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basic theory](basics.en.md). The examples were run on Python 3.15.2, NumPy 2.5.

## Memory and tracemalloc

```python
import tracemalloc


class Point:
    def __init__(self, x, y):
        self.x, self.y = x, y


class SlotPoint:
    __slots__ = ("x", "y")

    def __init__(self, x, y):
        self.x, self.y = x, y


def measure(cls) -> int:
    tracemalloc.start()
    objs = [cls(i, i) for i in range(100_000)]
    current, _peak = tracemalloc.get_traced_memory()
    tracemalloc.stop()
    return current // 1024


plain, slots = measure(Point), measure(SlotPoint)
print("slots use less than 70%:", slots < plain * 0.7)
```

```text
slots use less than 70%: True
```

`tracemalloc` traces memory allocations by the interpreter: `get_traced_memory()` returns the current and the peak amount, and snapshots show where memory was allocated:

```python
import tracemalloc

tracemalloc.start()
cache = {i: str(i) * 10 for i in range(50_000)}
names = [f"user-{i}" for i in range(50_000)]
snapshot = tracemalloc.take_snapshot()
for stat in snapshot.statistics("lineno")[:2]:
    frame = stat.traceback[0]
    print(f"line {frame.lineno}: {stat.size // 1024 // 100 * 100}+ KiB in {stat.count // 1000}k+ blocks")
```

```text
line 4: 8400+ KiB in 98k+ blocks
line 5: 2900+ KiB in 50k+ blocks
```

To find leaks, compare two snapshots: `snapshot2.compare_to(snapshot1, "lineno")`.

Generators save memory when the intermediate list is not needed:

```python
import tracemalloc

tracemalloc.start()
total = sum([x * x for x in range(1_000_000)])      # builds the whole list
_, peak_list = tracemalloc.get_traced_memory()
tracemalloc.reset_peak()
total2 = sum(x * x for x in range(1_000_000))       # one item at a time
_, peak_gen = tracemalloc.get_traced_memory()
print(total == total2, "list peak > 1 MiB:", peak_list > 2**20, "| generator peak < 10 KiB:", peak_gen < 10 * 1024)
```

```text
True list peak > 1 MiB: True | generator peak < 10 KiB: True
```

## The sampling profiler

`cProfile` intercepts every call and slows the program down itself. A **sampling** profiler takes the program's stack from the outside a few thousand times per second and barely affects it. In Python 3.15 it is built in (PEP 799, the `profiling.sampling` module; `cProfile` is also available as `profiling.tracing`):

`work.py`:

```python
def slow(n: int) -> int:
    return sum(i * i for i in range(n))


for _ in range(30):
    slow(200_000)
```

```console
$ python -m profiling.sampling run work.py
Profile Stats:
       nsamples   sample%  tottime (ms)    cumul%  cumtime (ms)  filename:lineno(function)
        122/196      62.2       122.000     100.0       196.000  work.py:2(slow)
          74/74      37.8        74.000      37.8        74.000  work.py:2(slow.<locals>.<genexpr>)
          0/196       0.0         0.000     100.0       196.000  work.py:6(<module>)
…
```

- `attach <pid>` attaches to an already running process — a profile of a "live" service without a restart.
- `--flamegraph`, `--gecko` (Firefox Profiler), `--live` (a `top`-like interface) are output formats.
- For older Python versions external tools do the same: py-spy, Scalene, Austin.

## Import time

```console
$ python -X importtime -c "import json"
import time: self [us] | cumulative | imported package
import time:        61 |         61 |       _json
import time:       473 |        533 |     json.scanner
import time:       546 |       8670 |   json.decoder
import time:       474 |        474 |   json.encoder
import time:       412 |       9556 | json
```

`-X importtime` prints the import time of every module (`self` is its own time, `cumulative` includes dependencies). A slow CLI startup is often cured with lazy imports inside functions.

## NumPy and vectorization

```python
import timeit

import numpy as np

values = list(range(1_000_000))
arr = np.arange(1_000_000, dtype=np.int64)

py_time = min(timeit.repeat(lambda: sum(v * v for v in values), number=3, repeat=3))
np_time = min(timeit.repeat(lambda: int((arr * arr).sum()), number=3, repeat=3))
print(sum(v * v for v in values) == int((arr * arr).sum()))
print("NumPy at least 10x faster:", np_time * 10 < py_time)
```

```text
True
NumPy at least 10x faster: True
```

Vectorization replaces a Python loop with one operation over an array, which runs in C over a contiguous block of memory. More in [21 · Data analysis](../21-data-analysis/overview.en.md).

## Local names and built-ins

```python
import math
import timeit


def global_lookup(n: int) -> float:
    total = 0.0
    for i in range(n):
        total += math.sqrt(i)           # two lookups: global math, attribute sqrt
    return total


def local_lookup(n: int) -> float:
    sqrt = math.sqrt                    # one lookup before the loop
    total = 0.0
    for i in range(n):
        total += sqrt(i)
    return total


def builtin_map(n: int) -> float:
    return sum(map(math.sqrt, range(n)))


times = {f.__name__: min(timeit.repeat(lambda: f(100_000), number=10, repeat=5))
         for f in (global_lookup, local_lookup, builtin_map)}
print(round(global_lookup(10), 6) == round(local_lookup(10), 6) == round(builtin_map(10), 6))
print("fastest:", min(times, key=times.get))
```

```text
True
fastest: builtin_map
```

Looking up a local name is faster than a global one, and an attribute is slower still; in hot loops `sqrt = math.sqrt` is sometimes moved outside. The gain is small and shrinks with every CPython version: the specializing interpreter caches such lookups. The algorithm comes first.

## Best practices

- Profile → hypothesis → change → measure → tests.
- Benchmark on realistic data and with the same Python version as in production.
- Memory — `tracemalloc` and snapshots, not `getsizeof`.
- Hot numeric loops go to NumPy; for the rest — compilation only when needed.
- Lock in the gain with a benchmark in the repository (for example, `pytest-benchmark` or `pyperf`).

## Related materials

- [Basic theory](basics.en.md) · [Expert theory](expert.en.md)
- [17 · Data model: `__slots__`](../17-data-model-internals/advanced.en.md#__slots__)
- [C#: performance](../../../csharp/modules/19-performance/overview.en.md)

## Sources

- [tracemalloc](https://docs.python.org/3/library/tracemalloc.html)
- [PEP 799: A dedicated profiling package](https://peps.python.org/pep-0799/)
- [profiling.sampling](https://docs.python.org/3.15/library/profiling.sampling.html)
- [Command line: -X importtime](https://docs.python.org/3/using/cmdline.html#cmdoption-X)
- [NumPy: Broadcasting and vectorization](https://numpy.org/doc/stable/user/basics.broadcasting.html)
- [py-spy](https://github.com/benfred/py-spy)
