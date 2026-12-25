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
updated: 2026-12-24
---

# Performance measurement and hardware vulnerabilities: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [CPU and instructions](../03-cpu-and-instructions/basics.en.md) · **Time:** ~1 h

## What this module is about

The previous modules showed what speed is made of: caches ([module 05](../05-memory-hierarchy/basics.en.md)), the pipeline ([module 06](../06-pipelining/basics.en.md)), cores and vectors ([module 08](../08-multicore-and-memory-models/basics.en.md), [module 09](../09-simd-and-gpu/basics.en.md)). This module explains how to check it on a concrete program and shows the flip side of optimisations — dependence of time on a secret. By the end of the module the reader can:

- write a reliable benchmark and read its result;
- find a bottleneck with a profiler and measure memory;
- explain how running time gives away a secret and why processor optimisations create vulnerabilities.

## The model: a doctor, not a fortune teller

**Measurement** is the basis of optimisation: intuition about where a program spends time is usually wrong. A **benchmark** is a repeatable timing of a piece of code; a **profiler** shows which functions the time goes in and how many times they were called. The analogy: a doctor does not treat “by eye” but first runs tests. Noise in measurements comes from other processes, caches and processor frequency, so a measurement is repeated and the minimum or the median is taken. There is also a flip side of speed: if running time depends on secret data, an observer gets a **side channel** — a way to learn a secret from an indirect sign. Processor optimisations (caches, branch prediction, speculative execution — computing ahead before it is known whether the result is needed) create such channels too: through the cache access time one can learn what foreign code touched (the Spectre and Meltdown vulnerability classes).

> ⚠️ Verify: the statement about the Spectre and Meltdown vulnerabilities is given from the Linux kernel documentation and was not reproduced in this material.

```mermaid
flowchart LR
  M["measure<br/>benchmark"] --> P["profile<br/>where is the time?"] --> O["fix<br/>the bottleneck"] --> M
```

## Preparation

Python 3.12 or newer is needed; the example runs with `python app.py` and needs no libraries. Times depend on the machine, so comparisons are made as ratios, not absolute seconds.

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

## A scenario: measure, find the bottleneck and see a timing leak

Four experiments in one script: a benchmark of searching an element in a list and in a set (`timeit`, the minimum of five repeats); a profiler (`cProfile`) on the chain of functions `parse` → `validate`; accounting for allocated memory (`tracemalloc`); comparison of a secret “with exit on the first mismatch” that counts steps. Times in seconds differ from run to run, so the script prints only stable values: comparisons, call counts and the order of functions.

`app.py`:

```python
import cProfile, io, pstats, timeit, tracemalloc

# 1. Benchmark: take the minimum of several repeats, it is the least disturbed run
setup = "data = list(range(10_000)); as_set = set(data)"
slow = min(timeit.repeat("9_999 in data", setup, number=200, repeat=5))
fast = min(timeit.repeat("9_999 in as_set", setup, number=200, repeat=5))
print("list is >20x slower than set:", slow > 20 * fast)

# 2. Profiler: functions sorted by their own time (the order is stable, seconds vary)
def parse(n):
    return [str(i) for i in range(n)]

def validate(items):
    return sum(1 for x in items if x.isdigit())

def main():
    return validate(parse(200_000))

profiler = cProfile.Profile()
profiler.enable()
main()
profiler.disable()
stream = io.StringIO()
stats = pstats.Stats(profiler, stream=stream).sort_stats("tottime")
rows = sorted(stats.stats.items(), key=lambda kv: -kv[1][2])
for (file, line, name), (cc, nc, tt, ct, _) in rows[:3]:
    print(f"{name:<45} calls={nc}")

# 3. Memory: tracemalloc counts allocations made by Python
tracemalloc.start()
data = [bytes(1000) for _ in range(1000)]
current, peak = tracemalloc.get_traced_memory()
tracemalloc.stop()
print("about 1 MB allocated:", 900_000 < current < 1_200_000, "| peak >= current:", peak >= current)

# 4. A timing leak: early-exit comparison reveals how many leading characters match
def leaky_equal(a, b):
    steps = 0
    for x, y in zip(a, b):
        steps += 1
        if x != y:
            return False, steps
    return len(a) == len(b), steps

secret = "s3cr3t-token"
for guess in ("aaaaaaaaaaaa", "s3aaaaaaaaaa", "s3cr3taaaaaa", "s3cr3t-token"):
    print(guess, leaky_equal(secret, guess))
```

```text
list is >20x slower than set: True
<genexpr>                                     calls=200001
<method 'isdigit' of 'str' objects>           calls=200000
parse                                         calls=1
about 1 MB allocated: True | peak >= current: True
aaaaaaaaaaaa (False, 1)
s3aaaaaaaaaa (False, 3)
s3cr3taaaaaa (False, 7)
s3cr3t-token (True, 12)
```

### Walkthrough

- Searching for the last element in a list of 10,000 numbers is more than 20 times slower than in a set: a list is scanned in order, a set looks up by hash ([complexity analysis](../../../algorithms/modules/01-complexity-analysis/overview.en.md)). The minimum of the repeats is taken: the other values are distorted by noise (other processes, caches, interrupts).
- The profiler shows by call count and own time where the program works: the generator inside `validate` (200001 calls) and the `isdigit` method (200000 calls) together take more time than `parse`, called once. What needs optimising is what takes the time, not what seems complex.
- Allocated memory: `current` is about a megabyte for a thousand `bytes` objects of 1000 bytes each: `tracemalloc` counts Python allocations and shows the peak (`peak`).
- A comparison that exits on the first mismatch returns the number of steps taken: 1 for a full mismatch, 3 for two matching characters, 7 for six, 12 for a match. By measuring the response time an outsider learns how many characters are guessed and picks the secret one character at a time. This is an example of a side channel: the secret leaks through time, not through the result.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| comparing two solutions | repeated measurements, the minimum or the median | one run and a conclusion from it |
| finding what is slow | a profiler on real data | guessing from source code |
| a memory leak or growing consumption | `tracemalloc`, snapshots before and after | looking at the process size in a task manager |
| comparing a secret (token, password) | constant-time comparison (`hmac.compare_digest`) | the `==` operator with exit on the first mismatch |
| micro-optimisation | only after measuring the function's share of total time | optimising a piece that takes 1 % of the time |

Comparison with analogues: Measurements in Python (`timeit`, `cProfile`) work at the function level; sampling profilers (`perf` in [Linux](../../../linux/overview.en.md), built into [Go](../../../golang/overview.en.md) and [Rust](../../../rust/overview.en.md)) also show processor counters: cache misses and branch mispredictions from modules 05 and 06. In production the same is done by metrics and tracing ([observability](../../../observability/overview.en.md)). Asymptotic analysis ([complexity](../../../algorithms/modules/01-complexity-analysis/overview.en.md)) says how time grows with data size, a measurement says what the constant is on a given machine; both are needed. Constant-time secret comparison and protection from side channels are covered in detail in [cryptography](../../../cryptography/overview.en.md) and [application security](../../../application-security/overview.en.md).

## Try it yourself

1. Replace `9_999` with `0` in the benchmark (the first element of the list). Does the list stay 20 times slower?
2. Put `bytes(2000)` instead of `bytes(1000)` in the memory part. How does `current` change?
3. Replace `leaky_equal` with `hmac.compare_digest(secret, guess)`. What does the function return and why is it useful?

<details>
<summary>Answers</summary>

1. No: the first element of the list is found at once, the ratio of times is about one (0.84 in a trial run) and the “20 times” condition does not hold. The speed of a list search depends on the position of the element: typical and worst-case data must be measured.
2. About two megabytes: in a trial run `current` was 2041800 bytes, a thousand objects of 2000 bytes plus a small overhead. Memory grows in proportion to the object size.
3. `hmac.compare_digest` returns only `True` or `False`, and the comparison time does not depend on the number of matching characters: the response time does not reveal how close a guess is. The function prints no steps because it has none — that is the protection.

</details>

## Summary

- Optimise by measurements: a benchmark to compare variants, a profiler to find a bottleneck, `tracemalloc` for memory.
- Take the minimum or the median of repeated measurements: a single run is distorted by noise.
- The result depends on the data: different sizes and element positions give different times.
- Running time that depends on a secret is a side channel: secrets are compared in constant time.
- Processor optimisations (caches, speculation) create side channels of their own: speed and security are linked.

**Next:** this completes the track on computer architecture; the next step is [operating systems](../../../operating-systems/overview.en.md) that manage this hardware and [networks](../../../networks/overview.en.md) that connect machines.

## Related materials

- Next: [advanced theory](advanced.en.md)
- [Complexity analysis](../../../algorithms/modules/01-complexity-analysis/overview.en.md)

## Sources

- [Python: timeit](https://docs.python.org/3/library/timeit.html)
- [Python: The Python Profilers](https://docs.python.org/3/library/profile.html)
- [Python: tracemalloc](https://docs.python.org/3/library/tracemalloc.html)
