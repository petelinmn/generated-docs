---
title: "Exercises: transformer"
lang: en
track: llm
kind: module
doc: exercises
slug: 13-transformer-internals
part: 3
tags: [llm,transformer,attention,self-attention,positional-encoding,kv-cache,causal-mask]
versions: "Python 3.12+ (checked on 3.15); stdlib only, toy sizes"
status: draft
updated: 2026-12-03
---

# Exercises: transformer

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers.

## 1. 🟢 Softmax

**Task:** write a stable `softmax(xs)` and check the sum equals 1.

**Expected result:** `1.0` for `[1, 2, 3]` and for `[1000, 1001]`.

<details><summary>Hint</summary>

Subtract the maximum before `exp`.

</details>

<details><summary>Solution</summary>

```python
import math

def softmax(xs):
    m = max(xs)
    es = [math.exp(x - m) for x in xs]
    s = sum(es)
    return [e / s for e in es]

print(round(sum(softmax([1, 2, 3])), 6), round(sum(softmax([1000, 1001])), 6))   # 1.0 1.0
```

</details>

## 2. 🟢 Mask

**Task:** write `mask_future(row, pos)` setting `-inf` for positions after `pos`.

**Expected result:** `[1, 2, -inf]` for `[1, 2, 3]` and `pos=1`.

<details><summary>Hint</summary>

Compare the index with `pos`.

</details>

<details><summary>Solution</summary>

```python
def mask_future(row, pos):
    return [x if j <= pos else float("-inf") for j, x in enumerate(row)]

print(mask_future([1, 2, 3], 1))   # [1, 2, -inf]
```

</details>

## 3. 🟡 Attention

**Task:** implement `attention(q, keys, values)` and check that with one key the output equals the value.

**Expected result:** `[3.0, 4.0]` for one key and value `[3, 4]`.

<details><summary>Hint</summary>

The weight of a single key is 1.

</details>

<details><summary>Solution</summary>

```python
import math

def attention(q, keys, values):
    sc = [sum(a * b for a, b in zip(q, k)) / math.sqrt(len(q)) for k in keys]
    m = max(sc)
    es = [math.exp(s - m) for s in sc]
    t = sum(es)
    w = [e / t for e in es]
    return [sum(wi * v[i] for wi, v in zip(w, values)) for i in range(len(values[0]))]

print(attention([1.0, 0.0], [[5.0, 5.0]], [[3.0, 4.0]]))   # [3.0, 4.0]
```

</details>

## 4. 🔴 Counting cache work

**Task:** write functions for the number of key/value computations without and with a cache for `n` tokens.

**Expected result:** for `n=6`: 21 and 6.

<details><summary>Hint</summary>

Without a cache, step `t` recomputes `t` tokens.

</details>

<details><summary>Solution</summary>

```python
def no_cache(n):
    return sum(range(1, n + 1))

def with_cache(n):
    return n

print(no_cache(6), with_cache(6))   # 21 6
```

</details>
