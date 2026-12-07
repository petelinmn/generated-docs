---
title: "Упражнения: pgvector"
lang: ru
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

# Упражнения: pgvector

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском.

## 1. Косинусное расстояние

**Задача:** проверьте вручную расстояние между `[1,0]` и `[0,1]`.

**Ожидаемый результат:** `1.0`.

<details><summary>Подсказка</summary>

1 − косинус.

</details>

<details><summary>Решение</summary>

```python
a, b = (1, 0), (0, 1)
dot = sum(x * y for x, y in zip(a, b))
print(1 - dot / ((sum(x * x for x in a) ** 0.5) * (sum(y * y for y in b) ** 0.5)))
```

```text
1.0
```

</details>

## 2. Текст вектора

**Задача:** сформируйте литерал pgvector из списка чисел.

**Ожидаемый результат:** `[0.5,1.0]`.

<details><summary>Подсказка</summary>

`join`.

</details>

<details><summary>Решение</summary>

```python
print("[" + ",".join(str(float(x)) for x in [0.5, 1]) + "]")
```

```text
[0.5,1.0]
```

</details>

## 3. Размер колонки

**Задача:** оцените объём миллиона векторов по 1536 float32 без накладных расходов.

**Ожидаемый результат:** `6.144` ГБ.

<details><summary>Подсказка</summary>

4 байта на число.

</details>

<details><summary>Решение</summary>

```python
print(1_000_000 * 1536 * 4 / 1e9, "GB")
```

```text
6.144 GB
```

</details>
