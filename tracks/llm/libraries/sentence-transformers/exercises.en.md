---
title: "Exercises: sentence-transformers"
lang: en
track: llm
kind: library
doc: exercises
slug: sentence-transformers
part: 1
tags: [embeddings, sentence-transformers, semantic-search, reranking]
versions: "sentence-transformers 6.3.0, torch 2.15.0, all-MiniLM-L6-v2"
status: draft
updated: 2026-12-07
---

# Exercises: sentence-transformers

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were verified by running them.

## 1. Cosine by hand

**Task:** compute the cosine of `[1, 0]` and `[3, 4]`.

**Expected result:** `0.6`.

<details><summary>Hint</summary>

dot product over norms.

</details>

<details><summary>Solution</summary>

```python
import math

a, b = [1, 0], [3, 4]
print(sum(x * y for x, y in zip(a, b)) / (math.hypot(*a) * math.hypot(*b)))
```

```text
0.6
```

</details>

## 2. Overlapping chunks

**Task:** split 10 words into windows of 4 with an overlap of 1.

**Expected result:** three windows.

<details><summary>Hint</summary>

step 3.

</details>

<details><summary>Solution</summary>

```python
words = [f"w{i}" for i in range(10)]
print([words[i:i + 4] for i in range(0, len(words) - 1, 3)])
```

```text
[['w0', 'w1', 'w2', 'w3'], ['w3', 'w4', 'w5', 'w6'], ['w6', 'w7', 'w8', 'w9']]
```

</details>

## 3. Index memory

**Task:** how many megabytes do a million 384-value float32 vectors take?

**Expected result:** `1536.0`.

<details><summary>Hint</summary>

4 bytes per value.

</details>

<details><summary>Solution</summary>

```python
print(1_000_000 * 384 * 4 / 1e6)
```

```text
1536.0
```

</details>
