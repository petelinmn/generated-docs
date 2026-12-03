---
title: "Упражнения: эмбеддинги"
lang: ru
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

# Упражнения: эмбеддинги

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. 🟢 Косинус

**Задача:** реализуйте `cosine(a, b)`.

**Ожидаемый результат:** `1.0` для `[1,2]` и `[2,4]`; `0.0` для `[1,0]` и `[0,1]`.

<details><summary>Подсказка</summary>

Скалярное произведение делите на произведение длин.

</details>

<details><summary>Решение</summary>

```python
import math

def cosine(a, b):
    return sum(x * y for x, y in zip(a, b)) / (math.hypot(*a) * math.hypot(*b))

print(round(cosine([1, 2], [2, 4]), 6), round(cosine([1, 0], [0, 1]), 6))   # 1.0 0.0
```

</details>

## 2. 🟢 Нормализация

**Задача:** напишите `normalize(v)`, возвращающую вектор длины 1.

**Ожидаемый результат:** длина результата для `[3, 4]` равна `1.0`.

<details><summary>Подсказка</summary>

Поделите каждую координату на длину.

</details>

<details><summary>Решение</summary>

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

**Задача:** напишите `top_k(query, docs, k)`, возвращающую имена k ближайших документов.

**Ожидаемый результат:** `['a', 'c']` для запроса `[1, 0]`.

<details><summary>Подсказка</summary>

Отсортируйте имена по убыванию косинуса.

</details>

<details><summary>Решение</summary>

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

## 4. 🔴 Чанки по словам

**Задача:** проверьте, что `chunk(words, size, overlap)` покрывает все слова без потерь.

**Ожидаемый результат:** множество слов из чанков равно исходному.

<details><summary>Подсказка</summary>

Соберите слова из чанков в множество.

</details>

<details><summary>Решение</summary>

```python
def chunk(words, size, overlap):
    step = size - overlap
    return [words[i:i + size] for i in range(0, max(len(words) - overlap, 1), step)]

w = "one two three four five six seven eight nine ten".split()
covered = {x for c in chunk(w, 4, 1) for x in c}
print(covered == set(w), len(chunk(w, 4, 1)))   # True 3
```

</details>
