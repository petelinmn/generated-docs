---
title: "RAG"
lang: ru
track: llm
kind: module
doc: overview
slug: 07-rag
part: 2
levels: [1, 2, 3, 4]
tags: [llm,rag,retrieval,chunking,reranking,citations,evals]
versions: "Python 3.12+ (checked on 3.15); stdlib only, toy lexical retrieval"
status: draft
updated: 2026-12-28
---

# RAG

🌐 **Русский** · [English](overview.en.md)

> RAG даёт модели нужные фрагменты документов в контексте, чтобы она отвечала по источникам, а не по памяти.

## Коротко

**RAG** (retrieval-augmented generation) — схема: найти релевантные фрагменты в своей базе знаний, вставить их в промпт и попросить модель ответить только по ним, с цитатами. Это снижает галлюцинации и позволяет работать с данными, которых не было при обучении. Качество зависит от поиска не меньше, чем от модели.

## Ключевые идеи

- **Две стадии:** поиск и генерация; ошибки поиска не исправит даже хорошая модель.
- **Индексация заранее:** чанки и их векторы ([модуль 06](../06-embeddings/overview.ru.md)).
- **Промпт с источниками** и правилом «если ответа нет — скажи».
- **Цитаты** позволяют проверить ответ.
- **Reranking** уточняет порядок кандидатов.
- **Оценка раздельно:** качество поиска и качество ответа.
- **Права доступа** проверяются при поиске.

## Минимальный пример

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

Простейший лексический поиск вернул `d1` и `d2`; на запрос без совпадений — пусто, и промпт не получает источников. Подробности — в [базовой теории](basics.ru.md).

## Когда нужно и когда нет

| Ситуация | Что делать |
|---|---|
| Большая или часто меняющаяся база знаний | RAG |
| Всё помещается в окно | можно положить в контекст целиком |
| Нужно изменить стиль или навык модели | [дообучение](../14-fine-tuning/overview.ru.md) |

- ❌ Не считайте RAG гарантией верности: модель может проигнорировать источники.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | конвейер, промпт с источниками |
| [2. Продвинутая теория](advanced.ru.md) | reranking, оценка, типичные сбои |
| [3. Экспертная теория](expert.ru.md) | справочник, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn llm 07-rag level 5` |
| 6. Тесты | пока не созданы — `/learn llm 07-rag level 6` |

## Связанные материалы

- Раньше: [06 · Эмбеддинги](../06-embeddings/overview.ru.md), [01 · Как работают LLM](../01-how-llms-work/overview.ru.md)
- В треке Claude: [Документы и цитаты](../../../claude/modules/06-documents-and-citations/overview.ru.md)
- [sentence-transformers](../../libraries/sentence-transformers/overview.ru.md)
- [Qdrant](../../libraries/qdrant/overview.ru.md)
- [pgvector](../../libraries/pgvector/overview.ru.md)
- [Рецепт: RAG по документации](../../recipes/rag-over-docs/overview.ru.md)
- Дальше: [08a · Agentic RAG](../08a-agentic-rag/overview.ru.md)
- [06 · Ответы по своим данным (RAG) (.NET AI)](../../../dotnet-ai/modules/06-rag/overview.ru.md)
