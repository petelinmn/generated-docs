---
title: "Continuous profiling: basics"
lang: en
track: observability
kind: module
doc: basics
slug: 14-profiling
part: 3
tags: [observability, profiling, cpu, memory, flame-graph]
versions: "Python 3.15, .NET 11"
status: draft
updated: 2026-12-16
---

# Continuous profiling: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [Observability fundamentals](../01-fundamentals/overview.en.md) · **Time:** ~2 h

The module is about finding hot code and memory allocations. The output is copied from a run on Python 3.15 and .NET SDK 11; memory volumes may differ on another version.

## Where CPU goes

`cpu.py` counts calls with `cProfile`:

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

Both functions give one result, but the first performs normalization 500 times more: the list is rebuilt on every step.

## What to remember

- Measure before optimizing
- Call counts give the algorithm away
- Memory is compared by snapshots
- In production, sampling
- Waiting is not visible in a CPU profile

## Related materials

- [Advanced](advanced.en.md)
- [Expert](expert.en.md)

## Sources

- [Python: The Python profilers](https://docs.python.org/3/library/profile.html)
- [Python: tracemalloc](https://docs.python.org/3/library/tracemalloc.html)
- [.NET: diagnostics tools](https://learn.microsoft.com/en-us/dotnet/core/diagnostics/tools-overview)
- [Grafana Pyroscope](https://grafana.com/docs/pyroscope/latest/)
- [OpenTelemetry: Profiles](https://opentelemetry.io/docs/concepts/signals/profiles/)
