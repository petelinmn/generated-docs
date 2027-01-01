---
title: "Performance"
lang: en
track: python
kind: module
doc: overview
slug: 18-performance
part: 3
levels: [1, 2, 3, 4, 5, 6]
tags: [performance,profiling,benchmarking,tracemalloc,numpy,jit]
versions: "Python 3.15 (sampling profiler, JIT); most of it 3.11+"
status: draft
updated: 2026-12-09
---

# Performance

🌐 [Русский](overview.ru.md) · **English**

> How to find and remove bottlenecks in Python code: measurements, time and memory profilers, data structures, vectorization and how CPython's speedups work.

## In short

Optimization starts with **measurement**: `timeit` for small snippets, `cProfile` and the sampling profiler for programs, `tracemalloc` for memory. The biggest wins come from the algorithm and the right data structure, then from built-ins, caching and moving hot loops into NumPy or compiled code. CPython itself gets faster with every version: the specializing interpreter, the experimental JIT.

## Key ideas

- Profile first, optimize second.
- The algorithm and the data structure matter more than micro-optimizations.
- Built-ins and the standard library are written in C.
- `functools.cache` — for repeated pure computations.
- Numeric arrays belong in NumPy.
- Memory is measured with `tracemalloc`, not `sys.getsizeof`.

## Minimal example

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

## When to use and when not

| Situation | What to do |
|---|---|
| "Slow", but unclear where | a profiler |
| A hot loop over numbers | NumPy, then Numba/Cython |
| Repeated expensive calls with the same arguments | caching |
| Waiting for the network and disk | asyncio or threads ([14](../14-asyncio/overview.en.md), [15](../15-concurrency/overview.en.md)), not code optimization |
| The code is fast enough | nothing: readability matters more |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | measure first: `timeit`, `perf_counter`, `cProfile`; data structures, built-ins, caching |
| [2. Advanced theory](advanced.en.md) | memory and `tracemalloc`, the sampling profiler, import time, NumPy and vectorization, typical speedups |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| [5. Runnable examples](code/examples/) | examples and [exercise solutions](code/solutions/) |
| [6. Tests](code/tests/) | `uv run pytest` checks |

## Related materials

- Before: [15 · Threads and processes](../15-concurrency/overview.en.md), [17 · Data model and internals](../17-data-model-internals/overview.en.md)
- Next: [21 · Data analysis](../21-data-analysis/overview.en.md)
- Analogues: [C#: performance](../../../csharp/modules/19-performance/overview.en.md)
- JavaScript analogue: [Performance and memory](../../../javascript/modules/19-performance-and-memory/overview.en.md)
- [Go performance and profiling](../../../golang/modules/17-performance-and-profiling/overview.en.md)
- [Rust performance and memory](../../../rust/modules/19-performance-and-memory/overview.en.md)
- Estimating before measuring: [complexity analysis](../../../algorithms/modules/01-complexity-analysis/overview.en.md)
- hardware counters and measurement method: [Performance measurement and hardware vulnerabilities](../../../computer-architecture/modules/10-performance-and-security/overview.en.md)
- Theory: [JIT compilation](../../../compilers/modules/10-jit/overview.en.md) — CPython's specializing interpreter and JIT
- [10 · Performance and memory (pandas)](../../../pandas/modules/10-performance-and-memory/overview.en.md)
- [11 · Performance (NumPy)](../../../numpy/modules/11-performance/overview.en.md)
