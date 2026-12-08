---
title: "Performance measurement and hardware vulnerabilities: advanced"
lang: en
track: computer-architecture
kind: module
doc: advanced
slug: 10-performance-and-security
part: 3
tags: [computer-science, computer-architecture, profiling, benchmarking, spectre, side-channel]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Performance measurement and hardware vulnerabilities: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Distribution instead of mean

The mean hides both the typical case and the tail.

```python
from statistics import mean, median, quantiles

latencies = [10] * 95 + [500] * 5
print(mean(latencies), median(latencies), quantiles(latencies, n=100)[98])
```

```text
34.5 10.0 500.0
```

## Where to optimize

```python
profile = {"parse": 0.15, "query": 0.70, "render": 0.15}

def overall(part, factor):
    return round(1 / (1 - profile[part] + profile[part] / factor), 2)

print(overall("parse", 10), overall("query", 2))
```

```text
1.16 1.54
```

## Hardware counters

On Linux `perf stat` reports cycles, instructions, cache and branch misses. An example of the derived metrics:

```python
cycles, instructions = 8_000_000, 4_000_000
branches, branch_misses = 800_000, 80_000
references, cache_misses = 1_000_000, 200_000

print("IPC", instructions / cycles)
print("branch miss %", 100 * branch_misses / branches)
print("cache miss %", 100 * cache_misses / references)
```

```text
IPC 0.5
branch miss % 10.0
cache miss % 20.0
```

## Constant time

If a secret comparison stops at the first difference, timing reveals how many characters were guessed.

```python
def leaky_equal(a, b):
    steps = 0
    for x, y in zip(a, b):
        steps += 1
        if x != y:
            return False, steps
    return True, steps

print(leaky_equal(b"secret", b"axxxxx"), leaky_equal(b"secret", b"secrex"))

import hmac
print(hmac.compare_digest(b"secret", b"secrex"))
```

```text
(False, 1) (False, 6)
False
```

## Best practices

- State the goal: what must get faster and by how much.
- Change one factor at a time.
- Keep benchmarks next to the code.

## Common mistakes

- ❌ Optimizing a 2% part → ✅ follow the profile.
- ❌ Ignoring warm-up and JIT → ✅ account for phases.

## Comparison with other tracks

For .NET the standard microbenchmark tool is BenchmarkDotNet.

## Related materials

- Next: [expert theory](expert.en.md)
- [Python: performance](../../../python/modules/18-performance/overview.en.md)

## Sources

- [perf wiki: Tutorial](https://perfwiki.github.io/main/tutorial/)
- [Python: statistics](https://docs.python.org/3/library/statistics.html)
- [BenchmarkDotNet: Getting started](https://benchmarkdotnet.org/articles/guides/getting-started.html)
