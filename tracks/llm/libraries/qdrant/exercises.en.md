---
title: "Exercises: Qdrant"
lang: en
track: llm
kind: library
doc: exercises
slug: qdrant
part: 2
tags: [qdrant, vector-database, semantic-search, embeddings, hnsw]
versions: "qdrant-client 1.20.0 (local mode)"
status: draft
updated: 2026-12-07
---

# Exercises: Qdrant

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were verified by running them.

## 1. RRF by hand

**Task:** merge `[1, 2, 3]` and `[2, 3, 1]` with k=60.

**Expected result:** `2` comes first.

<details><summary>Hint</summary>

sum of `1/(k+rank)`.

</details>

<details><summary>Solution</summary>

```python
score = {}
for ranking in ([1, 2, 3], [2, 3, 1]):
    for rank, item in enumerate(ranking, 1):
        score[item] = score.get(item, 0) + 1 / (60 + rank)
print(sorted(score, key=lambda i: -score[i]))
```

```text
[2, 1, 3]
```

</details>

## 2. Batches for loading

**Task:** split 10 points into batches of 4.

**Expected result:** `[4, 4, 2]`.

<details><summary>Hint</summary>

slices.

</details>

<details><summary>Solution</summary>

```python
points = list(range(10))
print([len(points[i:i + 4]) for i in range(0, len(points), 4)])
```

```text
[4, 4, 2]
```

</details>

## 3. Stable ids

**Task:** derive the same UUID for the same document chunk.

**Expected result:** `True False`.

<details><summary>Hint</summary>

`uuid.uuid5`.

</details>

<details><summary>Solution</summary>

```python
import uuid

def point_id(doc, chunk):
    return str(uuid.uuid5(uuid.NAMESPACE_URL, f"{doc}#{chunk}"))

print(point_id("a.md", 1) == point_id("a.md", 1), point_id("a.md", 1) == point_id("a.md", 2))
```

```text
True False
```

</details>
