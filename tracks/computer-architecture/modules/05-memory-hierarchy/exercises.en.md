---
title: "Exercises: memory hierarchy and caches"
lang: en
track: computer-architecture
kind: module
doc: exercises
slug: 05-memory-hierarchy
part: 2
tags: [computer-science, computer-architecture, cache, memory-hierarchy, locality, false-sharing]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Exercises: memory hierarchy and caches

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 Classify misses

**Task:** label each access of a fully associative LRU cache.

**Expected result:**

```text
['compulsory', 'compulsory', 'compulsory', 'capacity', 'capacity']
```

<details><summary>Hint</summary>

Compulsory means never seen before.

</details>

<details><summary>Solution</summary>

```python
def classify(sequence, capacity):
    seen, cache, result = set(), [], []
    for x in sequence:
        if x in cache:
            cache.remove(x)
            result.append("hit")
        else:
            result.append("capacity" if x in seen else "compulsory")
            if len(cache) == capacity:
                cache.pop(0)
        cache.append(x)
        seen.add(x)
    return result

print(classify("abcab", 2))
```

```text
['compulsory', 'compulsory', 'compulsory', 'capacity', 'capacity']
```

A fully associative cache has no conflict misses.

</details>

## 2. 🟡 Cache geometry

**Task:** from size, ways and line find the set count and address bits.

**Expected result:**

```text
(64, 6, 6)
```

<details><summary>Hint</summary>

Sizes are powers of two.

</details>

<details><summary>Solution</summary>

```python
def geometry(size, ways, line):
    sets = size // (ways * line)
    return sets, line.bit_length() - 1, sets.bit_length() - 1     # sets, offset bits, index bits

print(geometry(32 * 1024, 8, 64))
```

```text
(64, 6, 6)
```

Offset and index take 6 bits each, the rest is tag.

</details>

## 3. 🔴 Two levels

**Task:** compute average access time with L1 and L2.

**Expected result:**

```text
2.2
```

<details><summary>Hint</summary>

The L1 miss penalty is the L2 AMAT.

</details>

<details><summary>Solution</summary>

```python
def two_level(l1_hit, l1_miss, l2_hit, l2_miss, memory):
    return round(l1_hit + l1_miss * (l2_hit + l2_miss * memory), 2)

print(two_level(1, 0.05, 4, 0.2, 100))
```

```text
2.2
```

The formula nests for any number of levels.

</details>
