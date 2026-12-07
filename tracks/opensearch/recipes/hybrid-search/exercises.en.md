---
title: "Exercises: Hybrid search"
lang: en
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

# Exercises: Hybrid search

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were verified by running them.

## 1. Your own question

**Task:** find the article for "my phone shows a sync failure" with hybrid search.

**Expected result:** `e1042` first.

<details><summary>Hint</summary>

`top(hybrid(q), search_pipeline="rrf")`.

</details>

<details><summary>Solution</summary>

```python
print(top(hybrid("my phone shows a sync failure"), search_pipeline="rrf")[0])
```

```text
e1042
```

</details>

## 2. Weights

**Task:** create a pipeline with weights 0.9 and 0.1 and look at "get my money back".

**Expected result:** a list of ids.

<details><summary>Hint</summary>

`normalization-processor`.

</details>

<details><summary>Solution</summary>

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

## 3. Similarity

**Task:** compute the cosine similarity of "forgot password" with "reset credentials" and with "invoice".

**Expected result:** the first is larger.

<details><summary>Hint</summary>

the dot product of normalised vectors.

</details>

<details><summary>Solution</summary>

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
