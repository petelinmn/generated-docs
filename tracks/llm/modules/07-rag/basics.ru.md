---
title: "RAG: основы"
lang: ru
track: llm
kind: module
doc: basics
slug: 07-rag
part: 2
tags: [llm,rag,retrieval,chunking,reranking,citations,evals]
versions: "Python 3.12+ (checked on 3.15); stdlib only, toy lexical retrieval"
status: draft
updated: 2026-12-03
---

# RAG: основы

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [модуль 06](../06-embeddings/overview.ru.md) и [модуль 02](../02-prompt-engineering/overview.ru.md). Поиск в примерах — игрушечный лексический, модель не вызывается; код запускался на Python 3.15.

## Конвейер

| Шаг | Что происходит |
|---|---|
| 1. Подготовка | документы режутся на чанки, чанки индексируются |
| 2. Поиск | запрос превращается в запрос к индексу, берутся top-k чанков |
| 3. Промпт | чанки вставляются как источники с идентификаторами |
| 4. Генерация | модель отвечает по источникам и цитирует |

```python
import math
import re
from collections import Counter

DOCS = {
    "d1": "Refunds are issued within 14 days of purchase.",
    "d2": "Shipping takes 3 to 5 business days inside the EU.",
    "d3": "To reset your password use the link on the login page.",
}

def tokens(text):
    return re.findall(r"[a-z0-9]+", text.lower())

def score(query, doc):
    # toy lexical score; a real system would use embeddings or BM25
    q, d = Counter(tokens(query)), Counter(tokens(doc))
    return sum(min(q[t], d[t]) for t in q) / math.sqrt(len(tokens(doc)))

def retrieve(query, k=2):
    ranked = sorted(DOCS, key=lambda i: -score(query, DOCS[i]))
    return [i for i in ranked[:k] if score(query, DOCS[i]) > 0]

def build_prompt(query, ids):
    sources = "\n".join(f"[{i}] {DOCS[i]}" for i in ids)
    return ("Answer using only the sources. Cite ids like [d1]. "
            "If they do not contain the answer, say you do not know.\n"
            f"<sources>\n{sources}\n</sources>\nQuestion: {query}")

q = "How many days for refunds?"
ids = retrieve(q)
print(ids)
print(build_prompt(q, ids))
print(retrieve("quantum physics"))
```

```text
['d1', 'd2']
Answer using only the sources. Cite ids like [d1]. If they do not contain the answer, say you do not know.
<sources>
[d1] Refunds are issued within 14 days of purchase.
[d2] Shipping takes 3 to 5 business days inside the EU.
</sources>
Question: How many days for refunds?
[]
```

## Промпт с источниками

- Источники в тегах, у каждого идентификатор.
- Правило: отвечать только по источникам, цитировать идентификаторы.
- Правило на случай отсутствия ответа: «не знаю».

Запрос без совпадений вернул пустой список: в таком случае лучше не вызывать модель или ответить отказом.

## Игрушечный поиск

Здесь поиск считает общие слова. Он находит `d1` по «refunds», но и `d2` попал в top-2 из-за слова `days`: лексический поиск не понимает смысла. Поэтому на практике используют эмбеддинги, BM25 или их сочетание.

## Типичные ошибки новичков

- ❌ Вставлять в промпт всё подряд → ✅ только top-k.
- ❌ Не дать правило «не знаю» → ✅ добавить.
- ❌ Оценивать только финальный ответ → ✅ и поиск отдельно.

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- Раньше: [06 · Эмбеддинги](../06-embeddings/overview.ru.md)

## Источники

- [Retrieval-Augmented Generation for Knowledge-Intensive NLP Tasks (Lewis et al., 2020)](https://arxiv.org/abs/2005.11401)
- [Embeddings — Anthropic docs](https://docs.anthropic.com/en/docs/build-with-claude/embeddings)
