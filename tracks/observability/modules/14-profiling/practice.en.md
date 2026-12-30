---
title: "Practicum: Continuous profiling"
lang: en
track: observability
kind: module
doc: practice
slug: 14-profiling
part: 3
tags: [observability, profiling, cpu, memory, flame-graph]
versions: "Python 3.15, .NET 11"
status: draft
updated: 2026-12-30
---

# Practicum: Continuous profiling

🌐 [Русский](practice.ru.md) · **English**

A CPU profile shows where the time goes. Theory is in the [basic](basics.en.md), [advanced](advanced.en.md) and [expert](expert.en.md) parts, tasks in the [exercises](exercises.en.md).

> Run the blocks top to bottom in one terminal (Git Bash, Linux or WSL). Lines after `#` are comments. Output is trimmed; identifiers, times and addresses will differ on another computer.

## Part 0. Preparation

Needed: Python 3.13+.

```bash
mkdir obs-practice && cd obs-practice   # a folder for the practicum files
python -m venv .venv                    # Windows: py -m venv .venv
source .venv/Scripts/activate           # Linux, WSL, macOS: source .venv/bin/activate
```

## Part 1. CPU profile

`cpu.py`:

```bash
cat > cpu.py <<'EOF'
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
EOF
```

```bash
python cpu.py
```

```text
find_duplicates_slow: 100 duplicates, normalize called 500,500 times
find_duplicates_fast: 100 duplicates, normalize called 1,000 times
```

**Check:** Both versions find the same duplicates, but the slow one calls `normalize` 500 times more often: the call count from the profile shows it.

## Cleaning up

```bash
deactivate
cd .. && rm -r obs-practice
```

## Related materials

- [Continuous profiling](overview.en.md)
