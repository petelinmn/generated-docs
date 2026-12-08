---
title: "Performance measurement and hardware vulnerabilities: basics"
lang: en
track: computer-architecture
kind: module
doc: basics
slug: 10-performance-and-security
part: 3
tags: [computer-science, computer-architecture, profiling, benchmarking, spectre, side-channel]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Performance measurement and hardware vulnerabilities: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [CPU and instructions](../03-cpu-and-instructions/basics.en.md) · **Time:** ~1 h

## Why it matters

Intuition about where a program spends time is usually wrong. Measuring is cheap, a wrong optimization is expensive.

## A benchmark

`timeit` repeats code many times. The minimum of several repeats is least affected by noise.

```python
import timeit

setup = "data = list(range(10_000)); as_set = set(data)"
slow = min(timeit.repeat("9_999 in data", setup, number=200, repeat=5))
fast = min(timeit.repeat("9_999 in as_set", setup, number=200, repeat=5))
print(slow > 20 * fast)
```

```text
True
```

## A profiler

It shows which functions take the time and how often they are called.

```python
import cProfile, pstats

def parse(n):
    return [str(i) for i in range(n)]

def validate(items):
    return sum(1 for x in items if x.isdigit())

def main():
    return validate(parse(50_000))

profiler = cProfile.Profile()
profiler.enable()
main()
profiler.disable()
names = {func[2] for func in pstats.Stats(profiler).stats}
print({"parse", "validate", "main"} <= names)
```

```text
True
```

## Memory

```python
import tracemalloc

tracemalloc.start()
data = [bytes(1000) for _ in range(1000)]
current, peak = tracemalloc.get_traced_memory()
tracemalloc.stop()
print(current > 900_000, peak >= current)
```

```text
True True
```

## Beginner mistakes

- ❌ One run as a measurement → ✅ repeats and spread.
- ❌ Comparing across different machines → ✅ identical conditions.
- ❌ Timing under a debugger or tracer → ✅ they distort time.

## Related materials

- Next: [advanced theory](advanced.en.md)
- [Complexity analysis](../../../algorithms/modules/01-complexity-analysis/overview.en.md)

## Sources

- [Python: timeit](https://docs.python.org/3/library/timeit.html)
- [Python: The Python Profilers](https://docs.python.org/3/library/profile.html)
- [Python: tracemalloc](https://docs.python.org/3/library/tracemalloc.html)
