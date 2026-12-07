---
title: "RAG через Claude: продвинутая теория"
lang: ru
track: claude
kind: recipe
doc: advanced
slug: rag-with-claude
part: 3
tags: [claude-api, rag, retrieval, citations, prompt-caching]
versions: "anthropic Python SDK, claude-sonnet-5-5"
status: draft
updated: 2026-12-07
---

# RAG через Claude: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md).

## Где ломается поиск по словам

```python
from docs import DOCS
from rag import Index, chunk

index = Index([c for key, t in DOCS.items() for c in chunk(key, t)])
print([c["id"] for c in index.search("how much holiday do we have")])
```

```text
[]
```

«Holiday» и «vacation» значат одно, но общих слов нет. Это решают эмбеддинги (поиск по смыслу), синонимы или переформулировка запроса моделью. Без списка стоп-слов бывает и обратное: одного общего служебного слова вроде «get» достаточно для «совпадения», поэтому найденное ещё не значит релевантное.

## Гибридный поиск

Лексический поиск силён на именах и кодах, семантический — на перефразировках. Объединяют их, например, reciprocal rank fusion:

```python
def fuse(*rankings, k=60):
    """Reciprocal rank fusion of several result lists."""
    score = {}
    for ranking in rankings:
        for rank, item in enumerate(ranking, 1):
            score[item] = score.get(item, 0) + 1 / (k + rank)
    return sorted(score, key=lambda i: -score[i])

keyword = ["remote#1", "vacation#2"]
semantic = ["vacation#1", "vacation#2"]
print(fuse(keyword, semantic))
```

```text
['vacation#2', 'remote#1', 'vacation#1']
```

Затем кандидатов можно переупорядочить моделью-reranker'ом.

## Чанкинг

| Решение | Эффект |
|---|---|
| Мелкие фрагменты | точный поиск, мало контекста |
| Крупные фрагменты | больше контекста, шум и стоимость |
| По структуре (заголовки, абзацы) | осмысленные куски |
| Перекрытие | не теряются факты на границе |
| Контекстная приписка к фрагменту | фрагмент понятнее при поиске |

Anthropic не предоставляет свою модель эмбеддингов; используют сторонние.

## Кэш вместо поиска

Если корпус помещается в окно, можно передавать его целиком и кэшировать:

```python
from fake import FakeAPI, message, text

handbook = "All policies... " * 3
api = FakeAPI(message([text("ok")]))
api.client().messages.create(model="claude-sonnet-5-5", max_tokens=100, messages=[{"role": "user", "content": [
    {"type": "document", "source": {"type": "text", "media_type": "text/plain", "data": handbook},
     "cache_control": {"type": "ephemeral"}},
    {"type": "text", "text": "Question that changes every time?"}]}])
print([(b["type"], "cached" if "cache_control" in b else "-") for b in api.requests[0]["messages"][0]["content"]])
```

```text
[('document', 'cached'), ('text', '-')]
```

Стабильный документ идёт первым и помечен `cache_control`, меняющийся вопрос — после.

## Связанные материалы

- [Экспертная теория](expert.ru.md)
- [05 · Prompt caching](../../modules/05-prompt-caching/overview.ru.md)
- [06 · Работа с документами](../../modules/06-documents-and-citations/overview.ru.md)
- [LLM: RAG](../../../llm/modules/07-rag/overview.ru.md)
- [LLM: эмбеддинги](../../../llm/modules/06-embeddings/overview.ru.md)

## Источники

- [Citations](https://platform.claude.com/docs/en/build-with-claude/citations)
- [Search results blocks](https://platform.claude.com/docs/en/build-with-claude/search-results)
- [Embeddings](https://platform.claude.com/docs/en/build-with-claude/embeddings)
- [Prompt caching](https://platform.claude.com/docs/en/build-with-claude/prompt-caching)
- [Contextual Retrieval](https://www.anthropic.com/news/contextual-retrieval)
