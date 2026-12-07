---
title: "Упражнения: sentence-transformers"
lang: ru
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

# Упражнения: sentence-transformers

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском.

## 1. Косинус вручную

**Задача:** посчитайте косинус векторов `[1, 0]` и `[3, 4]`.

**Ожидаемый результат:** `0.6`.

<details><summary>Подсказка</summary>

скалярное произведение на длины.

</details>

<details><summary>Решение</summary>

```python
import math

a, b = [1, 0], [3, 4]
print(sum(x * y for x, y in zip(a, b)) / (math.hypot(*a) * math.hypot(*b)))
```

```text
0.6
```

</details>

## 2. Фрагменты с перекрытием

**Задача:** разбейте 10 слов на окна по 4 с перекрытием 1.

**Ожидаемый результат:** три окна.

<details><summary>Подсказка</summary>

шаг 3.

</details>

<details><summary>Решение</summary>

```python
words = [f"w{i}" for i in range(10)]
print([words[i:i + 4] for i in range(0, len(words) - 1, 3)])
```

```text
[['w0', 'w1', 'w2', 'w3'], ['w3', 'w4', 'w5', 'w6'], ['w6', 'w7', 'w8', 'w9']]
```

</details>

## 3. Память индекса

**Задача:** сколько мегабайт займут миллион векторов по 384 числа float32?

**Ожидаемый результат:** `1536.0`.

<details><summary>Подсказка</summary>

4 байта на число.

</details>

<details><summary>Решение</summary>

```python
print(1_000_000 * 384 * 4 / 1e6)
```

```text
1536.0
```

</details>
