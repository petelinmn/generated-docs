---
title: "Упражнения: Qdrant"
lang: ru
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

# Упражнения: Qdrant

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском.

## 1. RRF вручную

**Задача:** объедините списки `[1, 2, 3]` и `[2, 3, 1]` с k=60.

**Ожидаемый результат:** первым идёт `2`.

<details><summary>Подсказка</summary>

сумма `1/(k+rank)`.

</details>

<details><summary>Решение</summary>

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

## 2. Батчи для загрузки

**Задача:** разбейте 10 точек на порции по 4.

**Ожидаемый результат:** `[4, 4, 2]`.

<details><summary>Подсказка</summary>

срезы.

</details>

<details><summary>Решение</summary>

```python
points = list(range(10))
print([len(points[i:i + 4]) for i in range(0, len(points), 4)])
```

```text
[4, 4, 2]
```

</details>

## 3. Стабильные id

**Задача:** получите один и тот же UUID для одного фрагмента документа.

**Ожидаемый результат:** `True False`.

<details><summary>Подсказка</summary>

`uuid.uuid5`.

</details>

<details><summary>Решение</summary>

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
