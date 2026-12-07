---
title: "Упражнения: Гибридный поиск"
lang: ru
track: opensearch
kind: recipe
doc: exercises
slug: hybrid-search
part: 3
tags: [opensearch, hybrid-search, vector-search, embeddings, rrf]
versions: "OpenSearch 3.10.1; opensearch-py 3.2.0; sentence-transformers 6.3.0; all-MiniLM-L6-v2"
status: draft
updated: 2026-12-07
---

# Упражнения: Гибридный поиск

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском.

## 1. Свой вопрос

**Задача:** найдите гибридным поиском статью для вопроса «my phone shows a sync failure».

**Ожидаемый результат:** первой `e1042`.

<details><summary>Подсказка</summary>

`top(hybrid(q), search_pipeline="rrf")`.

</details>

<details><summary>Решение</summary>

```python
print(top(hybrid("my phone shows a sync failure"), search_pipeline="rrf")[0])
```

```text
e1042
```

</details>

## 2. Веса

**Задача:** создайте pipeline с весами 0.9 и 0.1 и посмотрите выдачу для «get my money back».

**Ожидаемый результат:** список идентификаторов.

<details><summary>Подсказка</summary>

`normalization-processor`.

</details>

<details><summary>Решение</summary>

```python
client.transport.perform_request("PUT", "/_search/pipeline/text-heavy", body={"phase_results_processors": [
    {"normalization-processor": {"normalization": {"technique": "min_max"},
                                 "combination": {"technique": "arithmetic_mean", "parameters": {"weights": [0.9, 0.1]}}}}]})
print(top(hybrid("get my money back"), search_pipeline="text-heavy"))
```

```text
['refund', 'lock', 'reset']
```

</details>

## 3. Близость

**Задача:** посчитайте косинусную близость фраз «forgot password» и «reset credentials», а также «forgot password» и «invoice».

**Ожидаемый результат:** первая больше.

<details><summary>Подсказка</summary>

скалярное произведение нормализованных векторов.

</details>

<details><summary>Решение</summary>

```python
a = embed("forgot password")
for other in ("reset credentials", "invoice"):
    print(other, round(sum(x * y for x, y in zip(a, embed(other))), 2))
```

```text
reset credentials 0.65
invoice 0.08
```

</details>
