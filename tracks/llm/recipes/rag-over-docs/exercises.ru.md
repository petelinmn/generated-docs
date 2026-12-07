---
title: "Упражнения: RAG по документации"
lang: ru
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

# Упражнения: RAG по документации

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском.

## 1. Разбиение с учётом кода

**Задача:** не режьте по `## ` внутри блока кода.

**Ожидаемый результат:** два раздела.

<details><summary>Подсказка</summary>

флаг «внутри блока».

</details>

<details><summary>Решение</summary>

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

## 2. Фильтр по языку

**Задача:** оставьте только `.en.md`.

**Ожидаемый результат:** `['a.en.md']`.

<details><summary>Подсказка</summary>

`endswith`.

</details>

<details><summary>Решение</summary>

```python
print([s for s in ["a.en.md", "a.ru.md"] if s.endswith(".en.md")])
```

```text
['a.en.md']
```

</details>

## 3. Якорь заголовка

**Задача:** превратите заголовок в якорь.

**Ожидаемый результат:** `running-tests`.

<details><summary>Подсказка</summary>

нижний регистр и дефисы.

</details>

<details><summary>Решение</summary>

```python
import re

print(re.sub(r"[^\w\s-]", "", "Running tests!".lower()).strip().replace(" ", "-"))
```

```text
running-tests
```

</details>
