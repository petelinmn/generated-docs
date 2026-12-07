---
title: "Exercises: RAG over documentation"
lang: en
track: llm
kind: recipe
doc: exercises
slug: rag-over-docs
part: 2
tags: [rag, retrieval, chunking, embeddings, citations]
versions: "sentence-transformers 6.3.0, all-MiniLM-L6-v2"
status: draft
updated: 2026-12-07
---

# Exercises: RAG over documentation

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were verified by running them.

## 1. Splitting that respects code

**Task:** do not split on `## ` inside a code fence.

**Expected result:** two sections.

<details><summary>Hint</summary>

an "inside a fence" flag.

</details>

<details><summary>Solution</summary>

```python
text = "## A\n```\n## not a heading\n```\n## B\nbody"
sections, inside = [], False
for line in text.splitlines():
    if line.startswith("```"):
        inside = not inside
    if line.startswith("## ") and not inside:
        sections.append(line[3:])
print(sections)
```

```text
['A', 'B']
```

</details>

## 2. A language filter

**Task:** keep only `.en.md`.

**Expected result:** `['a.en.md']`.

<details><summary>Hint</summary>

`endswith`.

</details>

<details><summary>Solution</summary>

```python
print([s for s in ["a.en.md", "a.ru.md"] if s.endswith(".en.md")])
```

```text
['a.en.md']
```

</details>

## 3. A heading anchor

**Task:** turn a heading into an anchor.

**Expected result:** `running-tests`.

<details><summary>Hint</summary>

lower case and hyphens.

</details>

<details><summary>Solution</summary>

```python
import re

print(re.sub(r"[^\w\s-]", "", "Running tests!".lower()).strip().replace(" ", "-"))
```

```text
running-tests
```

</details>
