---
title: "Exercises: RAG with Claude"
lang: en
track: claude
kind: recipe
doc: exercises
slug: rag-with-claude
part: 3
tags: [claude-api, rag, retrieval, citations, prompt-caching]
versions: "anthropic Python SDK, claude-sonnet-5-5"
status: draft
updated: 2026-12-07
---

# Exercises: RAG with Claude

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were verified by running them.

## 1. A relevance threshold

**Task:** keep only results at least half as strong as the best.

**Expected result:** `['a', 'b']`.

<details><summary>Hint</summary>

compare with `max`.

</details>

<details><summary>Solution</summary>

```python
scored = [(4.0, "a"), (2.5, "b"), (0.3, "c")]
best = max(s for s, _ in scored)
print([item for s, item in scored if s >= best / 2])
```

```text
['a', 'b']
```

</details>

## 2. Overlapping chunks

**Task:** split a word list into windows of 4 with an overlap of 2.

**Expected result:** three windows.

<details><summary>Hint</summary>

step = size − overlap.

</details>

<details><summary>Solution</summary>

```python
words = "a b c d e f g h".split()
size, overlap = 4, 2
print([words[i:i + size] for i in range(0, len(words) - overlap, size - overlap)])
```

```text
[['a', 'b', 'c', 'd'], ['c', 'd', 'e', 'f'], ['e', 'f', 'g', 'h']]
```

</details>

## 3. Synonyms

**Task:** expand the query with a synonym so "holiday" finds the vacation policy.

**Expected result:** `vacation` in the query.

<details><summary>Hint</summary>

a synonym dictionary.

</details>

<details><summary>Solution</summary>

```python
SYNONYMS = {"holiday": "vacation"}

def expand(query):
    words = query.split()
    return " ".join(words + [SYNONYMS[w] for w in words if w in SYNONYMS])

print(expand("how much holiday do we have"))
```

```text
how much holiday do we have vacation
```

</details>
