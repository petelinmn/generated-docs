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
updated: 2026-12-28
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

The program's time: parsing 15%, the query 70%, rendering 15%. By Amdahl's law the overall speedup is 1 / (1 − p + p / k), where p is the share of a part and k is how many times it is accelerated:

| What is accelerated | Calculation | The program is faster by |
|---|---|---|
| parsing 10 times | 1 / (0.85 + 0.015) | 1.16× |
| the query 2 times | 1 / (0.30 + 0.35) | 1.54× |

## Hardware counters

On Linux `perf stat` reports cycles, instructions, cache and branch misses. An example of the derived metrics:

| Counters | Metric | Value |
|---|---|---|
| 4,000,000 instructions in 8,000,000 cycles | IPC, instructions per cycle | 0.5 |
| 80,000 mispredictions out of 800,000 branches | branch misprediction rate | 10% |
| 200,000 misses out of 1,000,000 cache references | miss rate | 20% |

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
