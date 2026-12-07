---
title: "Exercises: pgvector"
lang: en
track: llm
kind: library
doc: exercises
slug: pgvector
part: 2
tags: [pgvector, postgresql, vector-database, semantic-search, hnsw]
versions: "pgvector 0.8, PostgreSQL 17, psycopg 3.3.9"
status: draft
updated: 2026-12-07
---

# Exercises: pgvector

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were verified by running them.

## 1. Cosine distance

**Task:** check by hand the distance between `[1,0]` and `[0,1]`.

**Expected result:** `1.0`.

<details><summary>Hint</summary>

1 − cosine.

</details>

<details><summary>Solution</summary>

```python
a, b = (1, 0), (0, 1)
dot = sum(x * y for x, y in zip(a, b))
print(1 - dot / ((sum(x * x for x in a) ** 0.5) * (sum(y * y for y in b) ** 0.5)))
```

```text
1.0
```

</details>

## 2. A vector literal

**Task:** build a pgvector literal from a list of numbers.

**Expected result:** `[0.5,1.0]`.

<details><summary>Hint</summary>

`join`.

</details>

<details><summary>Solution</summary>

```python
print("[" + ",".join(str(float(x)) for x in [0.5, 1]) + "]")
```

```text
[0.5,1.0]
```

</details>

## 3. Column size

**Task:** estimate a million 1536-float32 vectors without overhead.

**Expected result:** `6.144` GB.

<details><summary>Hint</summary>

4 bytes per value.

</details>

<details><summary>Solution</summary>

```python
print(1_000_000 * 1536 * 4 / 1e9, "GB")
```

```text
6.144 GB
```

</details>
