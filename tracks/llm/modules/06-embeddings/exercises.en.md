---
title: "Exercises: embeddings"
lang: en
track: llm
kind: module
doc: exercises
slug: 06-embeddings
part: 1
tags: [llm,embeddings,vector-search,cosine-similarity,chunking,semantic-search]
versions: "Python 3.12+ (checked on 3.15); stdlib only, toy vectors"
status: draft
updated: 2026-12-03
---

# Exercises: embeddings

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers.

## 1. 🟢 Cosine

**Task:** implement `cosine(a, b)`.

**Expected result:** `1.0` for `[1,2]` and `[2,4]`; `0.0` for `[1,0]` and `[0,1]`.

<details><summary>Hint</summary>

Divide the dot product by the product of the lengths.

</details>

<details><summary>Solution</summary>

```python
import math

def cosine(a, b):
    return sum(x * y for x, y in zip(a, b)) / (math.hypot(*a) * math.hypot(*b))

print(round(cosine([1, 2], [2, 4]), 6), round(cosine([1, 0], [0, 1]), 6))   # 1.0 0.0
```

</details>

## 2. 🟢 Normalization

**Task:** write `normalize(v)` returning a vector of length 1.

**Expected result:** the length of the result for `[3, 4]` is `1.0`.

<details><summary>Hint</summary>

Divide each coordinate by the length.

</details>

<details><summary>Solution</summary>

```python
import math

def normalize(v):
    n = math.hypot(*v)
    return [x / n for x in v]

v = normalize([3, 4])
print(v, round(math.hypot(*v), 6))   # [0.6, 0.8] 1.0
```

</details>

## 3. 🟡 Top-k

**Task:** write `top_k(query, docs, k)` returning the names of the k nearest documents.

**Expected result:** `['a', 'c']` for the query `[1, 0]`.

<details><summary>Hint</summary>

Sort the names by descending cosine.

</details>

<details><summary>Solution</summary>

```python
import math

def cosine(a, b):
    return sum(x * y for x, y in zip(a, b)) / (math.hypot(*a) * math.hypot(*b))

def top_k(query, docs, k):
    return sorted(docs, key=lambda n: -cosine(query, docs[n]))[:k]

docs = {"a": [1, 0.1], "b": [0, 1], "c": [0.8, 0.5]}
print(top_k([1, 0], docs, 2))   # ['a', 'c']
```

</details>

## 4. 🔴 Chunks by words

**Task:** check that `chunk(words, size, overlap)` covers all the words without loss.

**Expected result:** the set of words from the chunks equals the original.

<details><summary>Hint</summary>

Collect the words from the chunks into a set.

</details>

<details><summary>Solution</summary>

```python
def chunk(words, size, overlap):
    step = size - overlap
    return [words[i:i + size] for i in range(0, max(len(words) - overlap, 1), step)]

w = "one two three four five six seven eight nine ten".split()
covered = {x for c in chunk(w, 4, 1) for x in c}
print(covered == set(w), len(chunk(w, 4, 1)))   # True 3
```

</details>
