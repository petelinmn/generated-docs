---
title: "Exercises: probabilistic structures and randomization"
lang: en
track: algorithms
kind: module
doc: exercises
slug: 15-probabilistic-structures
part: 3
tags: [computer-science, bloom-filter, hyperloglog, count-min-sketch, sampling]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Exercises: probabilistic structures and randomization

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 Counting filter

**Task:** replace bits with counters and show safe deletion.

**Expected result:**

```text
(True, False)
```

<details><summary>Hint</summary>

Deletion decrements counters.

</details>

<details><summary>Solution</summary>

```python
def counting_bloom_ops():
    counts = [0] * 8
    positions = {"alice": [1, 4], "bob": [4, 6]}
    for name in positions:
        for p in positions[name]:
            counts[p] += 1
    for p in positions["alice"]:
        counts[p] -= 1
    return all(counts[p] for p in positions["bob"]), all(counts[p] for p in positions["alice"])

print(counting_bloom_ops())
```

```text
(True, False)
```

Only delete what was actually added.

</details>

## 2. 🟡 Frequent items

**Task:** find candidates occurring more than `n/k` times using `k−1` counters.

**Expected result:**

```text
['a', 'b']
```

<details><summary>Hint</summary>

The Misra–Gries algorithm.

</details>

<details><summary>Solution</summary>

```python
def majority(stream, k):
    counters = {}                               # Misra-Gries: at most k-1 candidates
    for x in stream:
        if x in counters:
            counters[x] += 1
        elif len(counters) < k - 1:
            counters[x] = 1
        else:
            counters = {key: c - 1 for key, c in counters.items() if c > 1}
    return sorted(counters)

stream = "a b a c a d a e a b b".split()
print(majority(stream, 3))
```

```text
['a', 'b']
```

These are candidates; a second pass confirms them.

</details>

## 3. 🔴 Merging sketches

**Task:** merge HyperLogLog registers of two days.

**Expected result:**

```text
[3, 4, 5, 1]
```

<details><summary>Hint</summary>

A register holds a maximum.

</details>

<details><summary>Solution</summary>

```python
def merge_registers(a, b):
    return [max(x, y) for x, y in zip(a, b)]      # sketch of the union

monday = [3, 0, 5, 1]
tuesday = [2, 4, 1, 1]
print(merge_registers(monday, tuesday))
```

```text
[3, 4, 5, 1]
```

The result equals the sketch of the combined stream.

</details>
