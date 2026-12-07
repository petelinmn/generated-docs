---
title: "Упражнения: RAG через Claude"
lang: ru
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

# Упражнения: RAG через Claude

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском.

## 1. Порог релевантности

**Задача:** оставьте только результаты не слабее половины лучшего.

**Ожидаемый результат:** `['a', 'b']`.

<details><summary>Подсказка</summary>

сравнить с `max`.

</details>

<details><summary>Решение</summary>

```python
scored = [(4.0, "a"), (2.5, "b"), (0.3, "c")]
best = max(s for s, _ in scored)
print([item for s, item in scored if s >= best / 2])
```

```text
['a', 'b']
```

</details>

## 2. Чанки с перекрытием

**Задача:** разбейте список слов на окна по 4 с перекрытием 2.

**Ожидаемый результат:** три окна.

<details><summary>Подсказка</summary>

шаг = размер − перекрытие.

</details>

<details><summary>Решение</summary>

```python
words = "a b c d e f g h".split()
size, overlap = 4, 2
print([words[i:i + size] for i in range(0, len(words) - overlap, size - overlap)])
```

```text
[['a', 'b', 'c', 'd'], ['c', 'd', 'e', 'f'], ['e', 'f', 'g', 'h']]
```

</details>

## 3. Синонимы

**Задача:** расширьте запрос синонимом, чтобы «holiday» нашёл отпуск.

**Ожидаемый результат:** `vacation` в запросе.

<details><summary>Подсказка</summary>

словарь синонимов.

</details>

<details><summary>Решение</summary>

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
