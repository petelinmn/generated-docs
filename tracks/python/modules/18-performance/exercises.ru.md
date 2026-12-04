---
title: "Упражнения: Производительность"
lang: ru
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

# Упражнения: Производительность

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском на Python 3.15.

## 1. 🟢 Поиск дубликатов

**Задача:** функция `has_duplicates(items)` сейчас сравнивает все пары (O(n²)); перепишите за O(n) и покажите `timeit`, что новая версия быстрее на 5 000 элементах.

**Ожидаемый результат:** `False False` и `fast wins: True`.

<details><summary>Подсказка</summary>

`len(set(items)) != len(items)` или множество `seen` с ранним выходом.

</details>

<details><summary>Решение</summary>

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

## 2. 🟡 Профиль и исправление

**Задача:** профилируйте `word_stats(text)` через `cProfile`, найдите функцию с наибольшим `tottime` и уберите узкое место (подсказка: повторный подсчёт). Выведите имя самой дорогой функции и проверьте, что результаты совпадают.

**Ожидаемый результат:** `hottest: count_word` и `same: True`.

<details><summary>Подсказка</summary>

`pstats.Stats(pr).sort_stats("tottime").get_stats_profile()` или просто глазами по отчёту; исправление — `collections.Counter`.

</details>

<details><summary>Решение</summary>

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

## 3. 🟡 Утечка памяти

**Задача:** функция `handle(request_id)` складывает данные в глобальный список и «течёт». С помощью двух снимков `tracemalloc` найдите строку, где растёт память, и выведите её номер и признак роста.

**Ожидаемый результат:** `leak at line 7: True`.

<details><summary>Подсказка</summary>

`after.compare_to(before, "lineno")[0]` — самая большая разница.

</details>

<details><summary>Решение</summary>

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

## 4. 🔴 Векторизация

**Задача:** вычислите для миллиона точек долю тех, что попали в единичный круг (`x² + y² ≤ 1`), сначала циклом Python, затем NumPy; координаты — детерминированные (`np.random.default_rng(42)`). Сравните результаты и скорость.

**Ожидаемый результат:** одно и то же число около `0.785` и `numpy faster: True`.

<details><summary>Подсказка</summary>

`((xs**2 + ys**2) <= 1).mean()`.

</details>

<details><summary>Решение</summary>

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
