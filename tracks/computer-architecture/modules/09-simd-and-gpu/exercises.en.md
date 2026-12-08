---
title: "Exercises: SIMD and GPU"
lang: en
track: computer-architecture
kind: module
doc: exercises
slug: 09-simd-and-gpu
part: 3
tags: [computer-science, computer-architecture, simd, vectorization, gpu, data-parallelism]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Exercises: SIMD and GPU

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 Dot product

**Task:** compute with several lane accumulators.

**Expected result:**

```text
35
```

<details><summary>Hint</summary>

Sum the lanes at the very end.

</details>

<details><summary>Solution</summary>

```python
def dot(a, b, width=4):
    lanes = [0] * width
    for i, (x, y) in enumerate(zip(a, b)):
        lanes[i % width] += x * y
    return sum(lanes)            # horizontal reduction at the end

print(dot([1, 2, 3, 4, 5], [5, 4, 3, 2, 1]))
```

```text
35
```

Horizontal reduction is expensive, so there is only one.

</details>

## 2. 🟡 Counting bytes

**Task:** count occurrences of a byte block by block.

**Expected result:**

```text
5
```

<details><summary>Hint</summary>

A comparison yields a mask.

</details>

<details><summary>Solution</summary>

```python
def count_byte(data, byte, width=8):
    total = 0
    for i in range(0, len(data), width):
        mask = [b == byte for b in data[i:i + width]]
        total += sum(mask)                       # population count of the mask
    return total

print(count_byte(b"abracadabra", ord("a")))
```

```text
5
```

Fast string search implementations work this way.

</details>

## 3. 🔴 Parallel prefix

**Task:** build prefix sums in a logarithmic number of parallel steps.

**Expected result:**

```text
[3, 4, 11, 11, 15, 16]
```

<details><summary>Hint</summary>

Double the step.

</details>

<details><summary>Solution</summary>

```python
def scan(values):
    out, step = values[:], 1
    while step < len(out):
        out = [v + (out[i - step] if i >= step else 0) for i, v in enumerate(out)]    # parallel step
        step *= 2
    return out

print(scan([3, 1, 7, 0, 4, 1]))
```

```text
[3, 4, 11, 11, 15, 16]
```

More operations in total than the sequential version, but fewer steps.

</details>
