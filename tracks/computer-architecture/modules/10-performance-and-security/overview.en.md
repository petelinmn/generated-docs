---
title: "Performance measurement and hardware vulnerabilities"
lang: en
track: computer-architecture
kind: module
doc: overview
slug: 10-performance-and-security
part: 3
levels: [1, 2, 3, 4]
tags: [computer-science, computer-architecture, profiling, benchmarking, spectre, side-channel]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Performance measurement and hardware vulnerabilities

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Performance is measured, not guessed: a profiler shows where time goes, hardware counters show why. The same microarchitectural effects that speed code up create side channels: cache timing can reveal other people's data, as in the Spectre and Meltdown attacks.

## Key ideas

- Measure first, change later.
- Look at the distribution, not just the mean.
- A profile shows where, counters show why.
- The gain is limited by the share you speed up.
- Speculation leaves traces in the cache.
- Secrets must not affect timing or addresses.

## Minimal example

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

## When to use and when not

- ✅ Before and after any optimization.
- ✅ When handling secrets or untrusted code.
- ❌ Do not micro-optimize outside hot spots.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | benchmarks and profiling |
| [2. Advanced](advanced.en.md) | statistics, counters, method |
| [3. Expert](expert.en.md) | side channels, Spectre, Meltdown, gotchas |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn computer-architecture 10-performance-and-security level 5` |
| 6. Tests | not generated yet — `/learn computer-architecture 10-performance-and-security level 6` |

## Related materials

- Prerequisites: [05 · Caches](../05-memory-hierarchy/overview.en.md), [06 · Pipelining](../06-pipelining/overview.en.md)
- Next: [the track roadmap](../../overview.en.md)
- Practice: [Python performance](../../../python/modules/18-performance/overview.en.md), [side channels in cryptography](../../../cryptography/modules/11-attacks-and-pitfalls/overview.en.md)
- OS-level protection: permissions and isolation: [OS protection and security](../../../operating-systems/modules/11-security/overview.en.md)
