---
title: "Exercises: Distributed processing"
lang: en
track: data-engineering
kind: module
doc: exercises
slug: 07-distributed-processing
part: 2
tags: [data-engineering, spark, distributed-processing, partitioning, shuffle, data-skew]
versions: "Python 3.13; Apache Spark 4 (from the documentation)"
status: draft
updated: 2026-12-30
---

# Exercises: Distributed processing

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 Distribution

**Task:** print the five most frequent keys.

**Expected result:** `marketplace` first.

<details><summary>Hint</summary>

`Counter.most_common`.

</details>

<details><summary>Solution</summary>

```python
print(Counter(k for k, _ in orders).most_common(5))
```

</details>

## 2. 🟡 Two stages

**Task:** compute sums by key with salt and check the total is the same.

**Expected result:** `True`.

<details><summary>Hint</summary>

`rsplit("#", 1)`.

</details>

<details><summary>Solution</summary>

```python
first = Counter()
for i, (key, amount) in enumerate(orders):
    first[f"{key}#{i % 8}"] += amount
final = Counter()
for salted_key, amount in first.items():
    final[salted_key.rsplit("#", 1)[0]] += amount
direct = Counter()
for key, amount in orders:
    direct[key] += amount
print(final == direct)
```

</details>

## 3. 🔴 The median

**Task:** show that a median of medians is not the median.

**Expected result:** two different numbers.

<details><summary>Hint</summary>

`statistics.median`.

</details>

<details><summary>Solution</summary>

```python
from statistics import median
a, b = [1, 2, 3], [10, 20, 30, 40, 50]
print(median([median(a), median(b)]), median(a + b))  # 16.0 15.0
```

</details>
