---
title: "Performance: expert"
lang: en
track: python
kind: module
doc: expert
slug: 18-performance
part: 3
tags: [performance,profiling,benchmarking,tracemalloc,numpy,jit]
versions: "Python 3.15 (sampling profiler, JIT); most of it 3.11+"
status: draft
updated: 2026-12-04
---

# Performance: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md) and [advanced theory](advanced.en.md). The examples were run on Python 3.15.2 (the official Windows build).

## Reference

| Tool | What it measures | Overhead |
|---|---|---|
| `time.perf_counter` | an interval | none |
| `timeit` | a code snippet | none |
| `cProfile` / `profiling.tracing` | function calls, exact counters | high |
| `profiling.sampling` (3.15), py-spy | stacks by sampling, attaching to a process | low |
| `tracemalloc` | memory allocations by line | medium |
| `-X importtime` | import time | none |
| `pyperf`, `pytest-benchmark` | statistically sound benchmarks | — |

| Speedup | When | Cost |
|---|---|---|
| The algorithm, the data structure | always, first | — |
| Built-ins, `itertools`, `collections` | Python loops | almost none |
| Caching | repeated calls | memory, invalidation |
| NumPy / pandas / Polars | arrays of numbers, tables | a dependency |
| Numba | numeric loops | JIT compilation, a subset of Python |
| Cython, mypyc | hot modules | a build step |
| Rust (PyO3, maturin), C | maximum speed | another language |
| Processes, free threading | CPU tasks on all cores | see [15](../15-concurrency/overview.en.md) |

## Internals

### The specializing interpreter

```python
import dis


def add_all(xs: list[int]) -> int:
    total = 0
    for x in xs:
        total = total + x
    return total


for _ in range(100):
    add_all(list(range(100)))          # warm up: the interpreter specializes instructions
ops = {i.opname for i in dis.get_instructions(add_all, adaptive=True)}
print(sorted(op for op in ops if "INT" in op or "LIST" in op or "RANGE" in op))
```

```text
['BINARY_OP_ADD_INT', 'FOR_ITER_LIST', 'LOAD_SMALL_INT']
```

Since Python 3.11 (PEP 659) the interpreter watches types and replaces "warm" instructions with specialized ones: adding two `int`s, iterating over a `list`, loading an attribute from a slot. If the type changes, the instruction falls back to the generic version. That is why uniformly typed data in hot code is faster than mixed data.

### JIT

```python
import sys

print("JIT available:", sys._jit.is_available(), "| enabled:", sys._jit.is_enabled())
```

```text
JIT available: True | enabled: False
```

```console
$ PYTHON_JIT=1 python -c "import sys; print(sys._jit.is_enabled())"
True
```

The experimental JIT (PEP 744, since 3.13) compiles hot chains of specialized instructions into machine code. In the official 3.15 Windows build it is compiled in but off; it is turned on with the `PYTHON_JIT=1` variable. The gain is still small and depends on the workload — measure.

### Why Python is slow and what to do about it

- Every value is a heap object, every operation is a dispatch on the type.
- Dynamic lookup of attributes and names.
- The GIL limits thread parallelism ([15](../15-concurrency/expert.en.md#the-gil-and-the-free-threaded-build)).

The solutions move work to where these overheads do not exist: into the C code of built-ins and libraries, into compiled extensions, into vector operations.

## Gotchas

### Constant folding

```python
import dis
import timeit

dis.dis(compile("x = 60 * 60 * 24", "<demo>", "exec"))
print(timeit.timeit("60 * 60 * 24", number=1_000_000) < 0.1)    # measures a constant load
```

```text
  0           RESUME                   0

  1           LOAD_CONST               1 (86400)
              STORE_NAME               0 (x)
              LOAD_COMMON_CONSTANT     7 (None)
              RETURN_VALUE
True
```

The compiler computes constant expressions in advance: `timeit("60 * 60 * 24")` measures loading a constant. Bring in variables through `setup` or `globals`.

### More

- **Warm-up**: the first call is slower (imports, specialization, caches) — `timeit` and `pyperf` run beforehand.
- **Noise**: other processes, CPU frequency, thermal throttling. Use the minimum or the median of many runs, `pyperf system tune` for serious measurements.
- **The profiler distorts the picture**: with `cProfile`, small frequent functions look more expensive than they are.
- **A micro-benchmark ≠ the program**: a 30% speedup of a snippet can give 0.1% overall (Amdahl's law).
- **An unbounded cache** (`@cache` on a method) keeps references to `self` and grows forever.

## Trade-offs and alternatives

- **Readability or speed**: optimize only proven hot spots and leave a comment with the measurement.
- **Your own C/Rust code or a library**: there is almost always a ready one (NumPy, orjson, polars, regex).
- **PyPy**: a tracing JIT, often several times faster on pure Python, but it lags in versions and C-extension compatibility.
- **Horizontal scaling**: sometimes it is cheaper to add processes or machines than to rewrite code.

## Interview questions

<details><summary>1. Where do you start optimizing?</summary>

With measurement: a profiler shows where time is really spent. Optimizing without a profile is guessing; usually the bottleneck is the algorithm or I/O, not syntax.

→ [basics](basics.en.md#measure-first)

</details>

<details><summary>2. Why is `timeit` better than `time.time()` around code?</summary>

Many runs, `perf_counter`, `gc` disabled during the measurement, `repeat` and the minimum reduce noise. `time.time()` is the imprecise system clock.

→ [basics](basics.en.md#timeit)

</details>

<details><summary>3. How does a deterministic profiler differ from a sampling one?</summary>

`cProfile` intercepts every function call — exact counters but noticeable overhead. A sampling profiler (`profiling.sampling` in 3.15, py-spy) takes stack snapshots periodically — almost no slowdown, and it can attach to a running process.

→ [advanced](advanced.en.md#the-sampling-profiler)

</details>

<details><summary>4. How do you find what takes memory?</summary>

`tracemalloc`: snapshots grouped by code lines, comparing snapshots to find leaks.

→ [advanced](advanced.en.md#memory-and-tracemalloc)

</details>

<details><summary>5. Why is `x in list` slower than `x in set`?</summary>

A list is checked by scanning, O(n); a set is a hash table, O(1) on average.

→ [basics](basics.en.md#data-structures)

</details>

<details><summary>6. Why is `"".join(parts)` better than `+=` in a loop?</summary>

Strings are immutable: `+=` may copy the string at every step (O(n²) in the worst case); `join` computes the size and copies once.

→ [basics](basics.en.md#built-in-functions)

</details>

<details><summary>7. Why is NumPy faster than Python loops?</summary>

The data lives in a contiguous typed array, and the loop runs in compiled C without creating a Python object per element and without the interpreter.

→ [advanced](advanced.en.md#numpy-and-vectorization)

</details>

<details><summary>8. What is the specializing adaptive interpreter?</summary>

Since Python 3.11 (PEP 659) frequently executed instructions are replaced with versions specialized for the types seen (`BINARY_OP_ADD_INT`, `LOAD_ATTR_SLOT`) — faster without code changes.

→ [expert](expert.en.md#the-specializing-interpreter)

</details>

<details><summary>9. Does CPython have a JIT?</summary>

An experimental JIT (PEP 744) exists since 3.13; in the official 3.15 Windows build it is available but off by default and is turned on with `PYTHON_JIT=1`.

→ [expert](expert.en.md#jit)

</details>

<details><summary>10. What are the ways to speed up hot Python code?</summary>

The algorithm and data structures; built-ins and the standard library; caching; NumPy vectorization; compilation (Cython, mypyc, Numba); extensions in Rust (PyO3) or C; parallelism with processes.

→ [expert](expert.en.md#trade-offs-and-alternatives)

</details>

<details><summary>11. What is wrong with measuring `timeit("60 * 60 * 24")`?</summary>

The compiler folded the expression into a constant: the measurement is of loading a constant, not of multiplication.

→ [expert](expert.en.md#gotchas)

</details>

<details><summary>12. How do you find a slow import?</summary>

`python -X importtime` prints the import time of every module.

→ [advanced](advanced.en.md#import-time)

</details>


## Related materials

- [Advanced theory](advanced.en.md)
- [15 · Threads and processes](../15-concurrency/expert.en.md)
- [C#: performance](../../../csharp/modules/19-performance/overview.en.md)

## Sources

- [PEP 659: Specializing Adaptive Interpreter](https://peps.python.org/pep-0659/)
- [PEP 744: JIT Compilation](https://peps.python.org/pep-0744/)
- [Environment variables: PYTHON_JIT](https://docs.python.org/3/using/cmdline.html#envvar-PYTHON_JIT)
- [dis: adaptive](https://docs.python.org/3/library/dis.html#dis.get_instructions)
- [pyperf](https://pyperf.readthedocs.io/en/latest/)
- [Numba](https://numba.readthedocs.io/en/stable/user/5minguide.html)
- [mypyc](https://mypyc.readthedocs.io/en/latest/introduction.html)
- [PyO3](https://pyo3.rs/)
