---
title: "Continuous profiling"
lang: en
track: observability
kind: module
doc: overview
slug: 14-profiling
part: 3
levels: [1, 2, 3, 4]
tags: [observability, profiling, cpu, memory, flame-graph]
versions: "Python 3.15, .NET 11"
status: draft
updated: 2026-12-30
---

# Continuous profiling

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

A **profile** shows which code spends CPU and memory. **Continuous profiling** collects profiles in production with low overhead and lets them be compared over time.

## Key ideas

- Measure before optimizing
- Call counts give the algorithm away
- Memory is compared by snapshots
- In production, sampling
- Waiting is not visible in a CPU profile

## Minimal example

```python
import cProfile
import pstats


def normalize(name):
    return name.strip().lower()


def find_duplicates_slow(names):
    result = []
    for i, name in enumerate(names):
        if normalize(name) in [normalize(n) for n in names[:i]]:     # rebuilt on every step
            result.append(name)
    return result


def find_duplicates_fast(names):
    seen, result = set(), []
    for name in names:
        key = normalize(name)
        if key in seen:
            result.append(name)
        seen.add(key)
    return result


names = [f" User{i % 900} " for i in range(1000)]
for function in (find_duplicates_slow, find_duplicates_fast):
    profile = cProfile.Profile()
    found = len(profile.runcall(function, names))
    calls = sum(v[1] for k, v in pstats.Stats(profile).stats.items() if k[2] == "normalize")
    print(f"{function.__name__}: {found} duplicates, normalize called {calls:,} times")
```

```text
find_duplicates_slow: 100 duplicates, normalize called 500,500 times
find_duplicates_fast: 100 duplicates, normalize called 1,000 times
```

## When you need this

- **Needed:** high CPU, memory growth, expensive infrastructure.
- **Not the first step:** with external delays start with traces.

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | a CPU profile by example |
| [2. Advanced](advanced.en.md) | memory and tools |
| [3. Expert](expert.en.md) | sampling, flame graphs, off-CPU |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| [Practicum](practice.en.md) | all commands of the module in order: from an empty terminal to cleanup |

## Related materials

- [Next module: incident response](../15-incident-response/overview.en.md)
- [Scaling and cost](../13-scaling-and-cost/overview.en.md)
- [Python](../../../python/overview.en.md)
- [C#](../../../csharp/overview.en.md)
- [Linux](../../../linux/overview.en.md)
- [Computer architecture](../../../computer-architecture/overview.en.md)
- [Track glossary](../../glossary.en.md)
