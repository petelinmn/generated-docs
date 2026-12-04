---
title: "Exercises: Performance"
lang: en
track: python
kind: module
doc: exercises
slug: 18-performance
part: 3
tags: [performance,profiling,benchmarking,tracemalloc,numpy,jit]
versions: "Python 3.15 (sampling profiler, JIT); most of it 3.11+"
status: draft
updated: 2026-12-04
---

# Exercises: Performance

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were run on Python 3.15.

## 1. 🟢 Finding duplicates

**Task:** the function `has_duplicates(items)` now compares all pairs (O(n²)); rewrite it in O(n) and show with `timeit` that the new version is faster on 5,000 elements.

**Expected result:** `False False` and `fast wins: True`.

<details><summary>Hint</summary>

`len(set(items)) != len(items)` or a `seen` set with an early exit.

</details>

<details><summary>Solution</summary>

```python
import timeit


def has_duplicates_slow(items: list) -> bool:
    return any(items[i] == items[j] for i in range(len(items)) for j in range(i + 1, len(items)))


def has_duplicates(items: list) -> bool:
    seen = set()
    for x in items:
        if x in seen:
            return True
        seen.add(x)
    return False


data = list(range(5_000))
print(has_duplicates_slow(data[:500]), has_duplicates(data))
slow = timeit.timeit(lambda: has_duplicates_slow(data[:500]), number=3)
fast = timeit.timeit(lambda: has_duplicates(data), number=3)
print("fast wins:", fast < slow)
```

```text
False False
fast wins: True
```

</details>

## 2. 🟡 Profile and fix

**Task:** profile `word_stats(text)` with `cProfile`, find the function with the largest `tottime` and remove the bottleneck (hint: repeated counting). Print the name of the most expensive function and check that the results match.

**Expected result:** `hottest: count_word` and `same: True`.

<details><summary>Hint</summary>

`pstats.Stats(pr).sort_stats("tottime").get_stats_profile()` or just read the report; the fix is `collections.Counter`.

</details>

<details><summary>Solution</summary>

```python
import cProfile
import pstats
from collections import Counter


def count_word(words: list[str], w: str) -> int:
    n = 0
    for x in words:                     # a full scan for every distinct word
        if x == w:
            n += 1
    return n


def word_stats(text: str) -> dict[str, int]:
    words = text.split()
    return {w: count_word(words, w) for w in set(words)}


def word_stats_fast(text: str) -> dict[str, int]:
    return dict(Counter(text.split()))


TEXT = " ".join(f"w{i % 300}" for i in range(20_000))
with cProfile.Profile() as pr:
    slow = word_stats(TEXT)
profile = pstats.Stats(pr).get_stats_profile()
hottest = max(profile.func_profiles.items(), key=lambda kv: kv[1].tottime)[0]
print("hottest:", hottest)
print("same:", slow == word_stats_fast(TEXT))
```

```text
hottest: count_word
same: True
```

</details>

## 3. 🟡 A memory leak

**Task:** the function `handle(request_id)` appends data to a global list and "leaks". Using two `tracemalloc` snapshots, find the line where memory grows and print its line number and a growth flag.

**Expected result:** `leak at line 7: True`.

<details><summary>Hint</summary>

`after.compare_to(before, "lineno")[0]` — the largest difference.

</details>

<details><summary>Solution</summary>

```python
import tracemalloc

_history: list[bytes] = []


def handle(request_id: int) -> None:
    _history.append(bytes(1000))         # a new object each call, kept forever


tracemalloc.start()
before = tracemalloc.take_snapshot()
for i in range(2_000):
    handle(i)
after = tracemalloc.take_snapshot()
top = after.compare_to(before, "lineno")[0]
print(f"leak at line {top.traceback[0].lineno}:", top.size_diff > 1_000_000)
```

```text
leak at line 7: True
```

</details>

## 4. 🔴 Vectorization

**Task:** for a million points compute the share of those inside the unit circle (`x² + y² ≤ 1`), first with a Python loop, then with NumPy; the coordinates are deterministic (`np.random.default_rng(42)`). Compare the results and the speed.

**Expected result:** the same number around `0.785` and `numpy faster: True`.

<details><summary>Hint</summary>

`((xs**2 + ys**2) <= 1).mean()`.

</details>

<details><summary>Solution</summary>

```python
import timeit

import numpy as np

rng = np.random.default_rng(42)
xs, ys = rng.random(1_000_000), rng.random(1_000_000)
xl, yl = xs.tolist(), ys.tolist()


def share_python() -> float:
    return sum(1 for x, y in zip(xl, yl) if x * x + y * y <= 1) / len(xl)


def share_numpy() -> float:
    return float(((xs ** 2 + ys ** 2) <= 1).mean())


print(round(share_python(), 4), round(share_numpy(), 4))
print("numpy faster:", timeit.timeit(share_numpy, number=3) < timeit.timeit(share_python, number=3))
```

```text
0.7856 0.7856
numpy faster: True
```

</details>
